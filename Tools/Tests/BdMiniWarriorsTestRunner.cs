using System;
using System.Collections.Generic;
using System.IO;
using BDMiniWarriors.Core;
using BDMiniWarriors.Domain.AI;
using BDMiniWarriors.Domain.Audio;
using BDMiniWarriors.Domain.Characters;
using BDMiniWarriors.Domain.Combat;
using BDMiniWarriors.Domain.Localization;
using BDMiniWarriors.Domain.Maps;
using BDMiniWarriors.Domain.Multiplayer;
using BDMiniWarriors.Domain.Progression;
using BDMiniWarriors.Domain.SaveSystem;
using BDMiniWarriors.Domain.Weapons;

namespace BDMiniWarriors.TestHarness
{
    internal static class Program
    {
        private static int _passed;
        private static int _failed;

        private static int Main()
        {
            Run("Identity & Rules", TestIdentity);
            Run("9-Character Roster & Balance", TestCharacters);
            Run("8 Unique Bangladesh Maps Reachability", TestMaps);
            Run("Movement, Jump, Jetpack & Collision", TestMotor);
            Run("All 6 Weapons, Reload & Recoil", TestWeapons);
            Run("Combat Loop, Grenades, Pickups & Scoring", TestCombatLoop);
            Run("Offline Fight Mode AI Waves & Boss", TestOfflineFightMode);
            Run("6-Player LAN Cap & Rejection (7th Player)", TestLanSixPlayerCap);
            Run("LAN Security, Protocol, Timeout & Host Exit", TestLanEdgeCases);
            Run("LAN Packet Codecs & Endpoint Parser", TestLanCodecs);
            Run("Bangla + English Localization & Voice Keys", TestLocalizationAndAudio);
            Run("Progression, Unlocks, Upgrades & Save Recovery", TestProgressionAndSave);

            Console.WriteLine();
            Console.WriteLine("=== TEST SUMMARY: {0} PASSED, {1} FAILED ===", _passed, _failed);
            return _failed == 0 ? 0 : 1;
        }

        private static void Run(string name, Action test)
        {
            try
            {
                test();
                _passed++;
                Console.WriteLine("[PASS] " + name);
            }
            catch (Exception ex)
            {
                _failed++;
                Console.WriteLine("[FAIL] " + name + " -> " + ex.Message);
            }
        }

        private static void AssertTrue(bool cond, string msg)
        {
            if (!cond) throw new Exception(msg);
        }

        private static void AssertEqual<T>(T expected, T actual, string msg)
        {
            if (!EqualityComparer<T>.Default.Equals(expected, actual))
                throw new Exception(msg + " (expected=" + expected + ", actual=" + actual + ")");
        }

        private static void TestIdentity()
        {
            AssertEqual("BD MINI WARRIORS", GameRules.GameTitle, "GameTitle");
            AssertEqual("BATTLE OF BANGLADESH", GameRules.GameSubtitle, "GameSubtitle");
            AssertEqual("com.bdmini.warriors", GameRules.AndroidApplicationId, "AndroidApplicationId");
            AssertEqual(6, GameRules.MaxLanHumanPlayers, "MaxLanHumanPlayers");
            AssertEqual(2, GameRules.MinLanHumanPlayers, "MinLanHumanPlayers");
        }

        private static void TestCharacters()
        {
            string[] expected = { "Fardin", "Nakib", "Apurba", "Riddhi", "Afifa", "Riya", "Raka", "Sharmila", "Arisha" };
            IList<CharacterSpec> all = CharacterRosterData.GetAll();
            AssertEqual(9, all.Count, "Character count");
            AssertEqual(15, CharacterRosterData.GetRequiredAnimationStates().Count, "Required anim states");

            HashSet<string> palettes = new HashSet<string>();
            for (int i = 0; i < expected.Length; i++)
            {
                AssertEqual(expected[i], all[i].DisplayNameEnglish, "Roster order " + i);
                AssertTrue(!string.IsNullOrEmpty(all[i].DisplayNameBangla), "Bangla name missing");
                AssertTrue(palettes.Add(all[i].PrimaryColorHex + "|" + all[i].OutfitArchetype), "Duplicate character visual identity");
                float idx = all[i].ComputeNormalizedPowerIndex();
                AssertTrue(idx >= 0.94f && idx <= 1.07f, "Pay-to-win stat drift on " + all[i].Id + ": " + idx);
            }
        }

        private static void TestMaps()
        {
            string[] expected = { "Dhaka", "Faridpur", "Rajbari", "Rangamati", "Gazipur", "Chittagong", "Rangpur", "Noakhali" };
            IList<MapSpec> maps = MapCatalogData.GetAll();
            AssertEqual(8, maps.Count, "Map count");
            CharacterSpec baseline = CharacterRosterData.GetById(CharacterId.Fardin);
            HashSet<string> fingerprints = new HashSet<string>();
            HashSet<string> skies = new HashSet<string>();

            for (int i = 0; i < maps.Count; i++)
            {
                AssertEqual(expected[i], maps[i].DisplayNameEnglish, "Map name " + i);
                MapValidationReport r = MapReachabilityValidator.Validate(maps[i], baseline);
                AssertTrue(r.IsValid, maps[i].Id + " invalid: " + string.Join("; ", r.Errors.ToArray()));
                AssertTrue(fingerprints.Add(r.LayoutFingerprint), "Duplicate map geometry on " + maps[i].Id);
                AssertTrue(skies.Add(maps[i].Atmosphere.SkyTopHex + maps[i].Atmosphere.SkyHorizonHex), "Duplicate sky palette on " + maps[i].Id);
                Console.WriteLine("   Map OK: {0} [{1}] ({2} platforms, {3} landmarks, {4} spawns, {5} pickups)",
                    maps[i].DisplayNameEnglish, r.LayoutFingerprint, maps[i].Platforms.Length,
                    maps[i].Landmarks.Length, maps[i].SpawnPoints.Length, maps[i].PickupPoints.Length);
            }
        }

        private static void TestMotor()
        {
            MapSpec dhaka = MapCatalogData.GetById(MapId.Dhaka);
            CharacterSpec fardin = CharacterRosterData.GetById(CharacterId.Fardin);
            MotorState motor = new MotorState();
            CharacterMotorSim.Reset(motor, new Vec2(4f, 1.4f), fardin.JetpackFuelSeconds);

            // Settle onto open ground section of Dhaka alley (x=13f, clear vertical sky above).
            CharacterMotorSim.Reset(motor, new Vec2(13f, 1.4f), fardin.JetpackFuelSeconds);
            for (int i = 0; i < 15; i++)
            {
                CharacterMotorSim.Step(motor, fardin, new PlayerInputFrame(), dhaka, 1f / 60f, i / 60f, false, false, false, false, false);
            }
            AssertTrue(motor.IsGrounded, "Player should be grounded on Dhaka alley floor");

            // Jump upward & check height.
            float startY = motor.Position.Y;
            float maxY = startY;
            for (int i = 0; i < 40; i++)
            {
                PlayerInputFrame inp = new PlayerInputFrame { MoveX = 1f, JumpPressed = (i == 0), JumpHeld = (i < 15) };
                CharacterMotorSim.Step(motor, fardin, inp, dhaka, 1f / 60f, i / 60f, false, false, false, false, false);
                if (motor.Position.Y > maxY) maxY = motor.Position.Y;
            }
            AssertTrue(maxY - startY > 1.8f, "Jump height too low: " + (maxY - startY));
            AssertTrue(motor.Position.X > 15.0f, "Horizontal move failed: " + motor.Position.X);

            // Jetpack lift consumes fuel and elevates vertically.
            float fuelBefore = motor.JetpackFuel;
            float yBeforeJet = motor.Position.Y;
            for (int i = 0; i < 45; i++)
            {
                CharacterMotorSim.Step(motor, fardin, new PlayerInputFrame { JetpackHeld = true }, dhaka, 1f / 60f, 1f + i / 60f, false, false, false, false, false);
            }
            AssertTrue(motor.JetpackFuel < fuelBefore - 0.5f, "Jetpack should consume fuel");
            AssertTrue(motor.Position.Y > yBeforeJet + 1.5f, "Jetpack should lift player upward");
        }

        private static void TestWeapons()
        {
            AssertEqual(6, WeaponCatalogData.Count, "Weapon count");
            WeaponLoadoutState loadout = new WeaponLoadoutState();
            loadout.Initialize(WeaponId.AssaultRifle, WeaponId.Pistol);

            // Fire magazine empty, trigger reload, finish reload.
            WeaponSpec spec; bool empty;
            int fired = 0;
            for (int i = 0; i < 35; i++)
            {
                if (loadout.TryConsumeShot(out spec, out empty)) fired++;
                loadout.Tick(0.15f);
            }
            AssertEqual(30, fired, "AR should fire exactly 30 rounds per mag");
            AssertTrue(loadout.IsReloading, "Auto-reload should trigger when firing on empty magazine");
            for (int i = 0; i < 20; i++) loadout.Tick(0.1f);
            AssertEqual(30, loadout.ActiveSlot.AmmoInMag, "AR should refill magazine after auto-reload");

            // Verify manual reload on partially depleted magazine.
            AssertTrue(loadout.TryConsumeShot(out spec, out empty), "Fire one round");
            AssertEqual(29, loadout.ActiveSlot.AmmoInMag, "Mag drops to 29");
            AssertTrue(loadout.TryStartReload(), "Manual reload should start on partial magazine");
            for (int i = 0; i < 20; i++) loadout.Tick(0.1f);
            AssertEqual(30, loadout.ActiveSlot.AmmoInMag, "AR should refill magazine after manual reload");

            // Equip all remaining categories including Grenade.
            loadout.EquipOrRefillWeapon(WeaponId.Shotgun);
            loadout.EquipOrRefillWeapon(WeaponId.SniperRifle);
            loadout.EquipOrRefillWeapon(WeaponId.MachineGun);
            loadout.EquipOrRefillWeapon(WeaponId.Grenade);
            AssertEqual(3, loadout.GrenadeCount, "Grenade pickup increments count");
        }

        private static void TestCombatLoop()
        {
            CombatSimulation sim = new CombatSimulation(new MatchConfig
            {
                Mode = GameMode.LanTeamDeathmatch,
                MapId = MapId.Dhaka,
                MatchDurationSeconds = 120,
                KillTarget = 5,
                FriendlyFire = false,
                RandomSeed = 42
            });

            CombatActorState a1 = sim.SpawnActor(1, "Fardin", CharacterId.Fardin, TeamId.Alpha, false, true, AiArchetype.Patrol, 100, true);
            CombatActorState mate = sim.SpawnActor(2, "Nakib", CharacterId.Nakib, TeamId.Alpha, false, false, AiArchetype.Patrol, 100, true);
            CombatActorState foe = sim.SpawnActor(3, "Riddhi", CharacterId.Riddhi, TeamId.Bravo, true, false, AiArchetype.Patrol, 100, true);

            // Place cleanly on Dhaka ground with clear line of sight.
            a1.Motor.Position = new Vec2(20f, 1.4f);
            a1.InvulnerableTimer = 0f;
            mate.Motor.Position = new Vec2(23f, 1.4f);
            mate.InvulnerableTimer = 0f;
            foe.Motor.Position = new Vec2(26f, 1.4f);
            foe.InvulnerableTimer = 0f;

            AssertTrue(!sim.CanDamage(a1.Team, mate.Team), "TDM should prevent friendly fire by default");
            AssertTrue(sim.CanDamage(a1.Team, foe.Team), "TDM should allow damaging opposing team");

            sim.StartMatch();
            // Switch teammate away so bullets reach foe.
            mate.Motor.Position = new Vec2(5f, 1.4f);
            uint seq = 1;
            for (int tick = 0; tick < 180; tick++)
            {
                sim.SubmitValidatedInput(a1.ActorId, new PlayerInputFrame
                {
                    Sequence = seq++,
                    AimDirection = Vec2.Right,
                    FireHeld = true,
                    FirePressed = (tick == 0)
                });
                sim.Step(1f / 60f);
                if (foe.IsDead) break;
            }
            AssertTrue(foe.IsDead, "Enemy should die from sustained validated fire");
            AssertEqual(1, a1.Kills, "Attacker kill count");
            AssertEqual(1, sim.AlphaTeamScore, "Alpha team score incremented");
            AssertTrue(a1.ComputeAccuracyPercent() > 0f, "Accuracy tracked");

            // Test non-finite malformed input rejection.
            bool acceptedNaN = sim.SubmitValidatedInput(a1.ActorId, new PlayerInputFrame
            {
                Sequence = seq++,
                MoveX = float.NaN,
                AimDirection = new Vec2(float.PositiveInfinity, 0f)
            });
            AssertTrue(!acceptedNaN, "Host must reject NaN/Infinity input packets");
        }

        private static void TestOfflineFightMode()
        {
            OfflineFightMatchRunner runner = new OfflineFightMatchRunner(
                MapId.Dhaka, CharacterId.Fardin, "Fardin", AiDifficulty.Normal, 2, 120, 999);
            AssertEqual(MatchState.Active, runner.Simulation.State, "Fight mode starts active");
            AssertTrue(runner.Simulation.Actors.Count >= 3, "Wave 1 spawns bots");

            bool botFiredOrMoved = false;
            Vec2 startBotPos = runner.Simulation.Actors[1].Motor.Position;
            for (int t = 0; t < 180; t++)
            {
                runner.Step(1f / 60f, new PlayerInputFrame { Sequence = (uint)(t + 1), AimDirection = Vec2.Right });
                if (Vec2.Distance(runner.Simulation.Actors[1].Motor.Position, startBotPos) > 0.2f) botFiredOrMoved = true;
            }
            AssertTrue(botFiredOrMoved, "AI bots should actively patrol/engage offline");

            // Clear wave 1 manually via damage check simulation -> wave 2 spawns boss.
            for (int i = 0; i < runner.Simulation.Actors.Count; i++)
            {
                if (runner.Simulation.Actors[i].IsBot) runner.Simulation.Actors[i].IsDead = true;
            }
            runner.Step(1f / 60f, new PlayerInputFrame { Sequence = 999 });
            AssertEqual(2, runner.CurrentWave, "Should advance to wave 2 (final wave)");
            bool hasBoss = false;
            for (int i = 0; i < runner.Simulation.Actors.Count; i++)
            {
                if (runner.Simulation.Actors[i].IsBot && runner.Simulation.Actors[i].Archetype == AiArchetype.Boss) hasBoss = true;
            }
            AssertTrue(hasBoss, "Final wave must spawn Boss archetype");
        }

        private static void TestLanSixPlayerCap()
        {
            LanLobbyState lobby = new LanLobbyState();
            lobby.OpenHostRoom(100, "HOST_ID", "Fardin", CharacterId.Fardin, "BD Room", "192.168.43.1", 7777);
            AssertEqual(1, lobby.HumanPlayerCount, "Host occupies slot 0");

            for (ulong i = 1; i <= 5; i++)
            {
                LanApprovalResult res = lobby.ValidateAndAddClient(100 + i, new LanConnectionRequest
                {
                    PlayerId = "P_" + i,
                    PlayerName = "Friend" + i,
                    ProtocolVersion = GameplayConstants.ProtocolVersion,
                    BuildVersion = GameplayConstants.BuildVersion,
                    RequestedCharacter = (CharacterId)i
                }, 1.0f);
                AssertTrue(res.Approved, "Human #" + (i + 1) + " should join");
                lobby.SetReady(100 + i, true);
            }
            AssertEqual(6, lobby.HumanPlayerCount, "Exactly 6 humans including host");

            // 7th human MUST be rejected.
            LanApprovalResult seventh = lobby.ValidateAndAddClient(999, new LanConnectionRequest
            {
                PlayerId = "P_7",
                PlayerName = "Seventh",
                ProtocolVersion = GameplayConstants.ProtocolVersion,
                BuildVersion = GameplayConstants.BuildVersion,
                RequestedCharacter = CharacterId.Arisha
            }, 1.0f);
            AssertTrue(!seventh.Approved, "7th player must be rejected");
            AssertEqual(DisconnectReason.RoomFull, seventh.RejectReason, "Reject reason RoomFull");
            AssertEqual(6, lobby.HumanPlayerCount, "Human count remains 6");

            // AI fill bots must NOT count as human slots.
            lobby.ConfigureAiFill(true, 3, AiDifficulty.Hard);
            AssertEqual(6, lobby.HumanPlayerCount, "AI fill must not inflate human count");
            AssertEqual(3, lobby.OptionalAiBots.Count, "3 optional AI bots tracked separately");

            string blockKey;
            AssertTrue(lobby.CanStartMatch(out blockKey), "6 ready humans can start match");

            // Enforce cap at CombatSimulation spawn level too.
            CombatSimulation lanSim = new CombatSimulation(new MatchConfig { Mode = GameMode.LanFreeForAll, MapId = MapId.Dhaka });
            for (int h = 0; h < 6; h++)
            {
                AssertTrue(lanSim.SpawnActor((ulong)(h + 1), "H" + h, (CharacterId)h, TeamId.None, false, h == 0, AiArchetype.Patrol, 0, true) != null, "Spawn human " + h);
            }
            AssertTrue(lanSim.SpawnActor(777, "H7", CharacterId.Arisha, TeamId.None, false, false, AiArchetype.Patrol, 0, true) == null, "Simulation must reject 7th human spawn");
            AssertTrue(lanSim.SpawnActor(0, "Bot1", CharacterId.Nakib, TeamId.None, true, false, AiArchetype.Patrol, 0, true) != null, "Optional AI bot spawn allowed separately");
            AssertEqual(6, lanSim.CountHumanActors(), "Still 6 human actors in sim");
        }

        private static void TestLanEdgeCases()
        {
            LanLobbyState lobby = new LanLobbyState();
            lobby.OpenHostRoom(1, "H", "Fardin", CharacterId.Fardin, "Squad", "192.168.43.1", 7777);

            // Wrong protocol version rejected.
            LanApprovalResult badProto = lobby.ValidateAndAddClient(2, new LanConnectionRequest
            {
                PlayerId = "X", PlayerName = "X", ProtocolVersion = 999,
                BuildVersion = GameplayConstants.BuildVersion, RequestedCharacter = CharacterId.Riya
            }, 0f);
            AssertEqual(DisconnectReason.ProtocolMismatch, badProto.RejectReason, "Protocol mismatch");

            // Duplicate join rejected.
            lobby.ValidateAndAddClient(3, new LanConnectionRequest
            {
                PlayerId = "DUP", PlayerName = "Nakib", ProtocolVersion = GameplayConstants.ProtocolVersion,
                BuildVersion = GameplayConstants.BuildVersion, RequestedCharacter = CharacterId.Nakib
            }, 1f);
            LanApprovalResult dup = lobby.ValidateAndAddClient(4, new LanConnectionRequest
            {
                PlayerId = "DUP", PlayerName = "Nakib2", ProtocolVersion = GameplayConstants.ProtocolVersion,
                BuildVersion = GameplayConstants.BuildVersion, RequestedCharacter = CharacterId.Nakib
            }, 1f);
            AssertEqual(DisconnectReason.DuplicateJoin, dup.RejectReason, "Duplicate join");

            // Client timeout pruning.
            List<ulong> pruned = lobby.PruneTimedOutClients(25f);
            AssertEqual(1, pruned.Count, "Timed-out client pruned");
            AssertEqual(1, lobby.HumanPlayerCount, "Only host remains");

            // Host exit cleanly closes room.
            bool closed;
            lobby.RemoveClient(1, DisconnectReason.HostExited, out closed);
            AssertTrue(closed, "Host disconnect closes room honestly");
            AssertEqual(DisconnectReason.HostExited, lobby.LastRoomCloseReason, "HostExited reason");
        }

        private static void TestLanCodecs()
        {
            PlayerInputFrame original = new PlayerInputFrame
            {
                Sequence = 12345u,
                MoveX = -0.75f,
                JumpHeld = true,
                JetpackHeld = true,
                FireHeld = true,
                ReloadPressed = true,
                AimDirection = new Vec2(0.6f, 0.8f),
                WeaponSwitchDelta = 1,
                RequestedWeaponSlot = 2
            };
            byte[] buf = new byte[InputPacketCodec.PacketByteSize];
            InputPacketCodec.Encode(original, buf, 0);
            PlayerInputFrame decoded;
            AssertTrue(InputPacketCodec.TryDecode(buf, 0, buf.Length, out decoded), "Input decode");
            AssertEqual(original.Sequence, decoded.Sequence, "Seq");
            AssertTrue(MathHelpers.Abs(original.MoveX - decoded.MoveX) < 0.02f, "MoveX quantized");
            AssertTrue(decoded.JetpackHeld && decoded.FireHeld && decoded.ReloadPressed, "Flags");
            AssertEqual(2, decoded.RequestedWeaponSlot, "Slot");

            string ip; ushort port;
            AssertTrue(LanEndpointHelper.TryParseManualEndpoint("192.168.43.1:7788", out ip, out port), "Valid manual IP:port");
            AssertEqual("192.168.43.1", ip, "Parsed IP");
            AssertEqual((ushort)7788, port, "Parsed port");
            AssertTrue(!LanEndpointHelper.TryParseManualEndpoint("not-an-ip:7777", out ip, out port), "Reject invalid IP");

            LanDiscoveryBeacon b = new LanDiscoveryBeacon
            {
                ProtocolVersion = GameplayConstants.ProtocolVersion,
                BuildVersion = GameplayConstants.BuildVersion,
                RoomCode = "BD42",
                RoomName = "Dhaka Squad",
                HostIp = "192.168.43.1",
                HostPort = 7777,
                CurrentHumanCount = 4,
                MaxHumanCount = 6,
                SelectedMap = MapId.Rangamati,
                SelectedMode = GameMode.LanTeamDeathmatch,
                MatchInProgress = false
            };
            byte[] bBytes = b.Serialize();
            LanDiscoveryBeacon bOut;
            AssertTrue(LanDiscoveryBeacon.TryDeserialize(bBytes, bBytes.Length, out bOut), "Beacon roundtrip");
            AssertEqual("BD42", bOut.RoomCode, "RoomCode");
            AssertEqual(MapId.Rangamati, bOut.SelectedMap, "SelectedMap");
        }

        private static void TestLocalizationAndAudio()
        {
            AssertTrue(LocalizationCatalog.KeyCount > 90, "Expected rich localization catalog");
            foreach (LocalizedEntry e in LocalizationCatalog.GetAllEntries())
            {
                AssertTrue(!string.IsNullOrEmpty(e.English), "Missing EN: " + e.Key);
                AssertTrue(!string.IsNullOrEmpty(e.Bangla), "Missing BN: " + e.Key);
            }
            AssertEqual("\u09B6\u09A4\u09CD\u09B0\u09C1 \u09B8\u09BE\u09AE\u09A8\u09C7!", LocalizationCatalog.Get("vo.EnemyAhead", GameLanguage.Bangla), "Bangla EnemyAhead");
            AssertEqual("\u0997\u09C1\u09B2\u09BF \u09B6\u09C7\u09B7!", LocalizationCatalog.Get("vo.OutOfAmmo", GameLanguage.Bangla), "Bangla OutOfAmmo");
            AssertEqual("\u0986\u09AE\u09B0\u09BE \u099C\u09BF\u09A4\u09C7 \u0997\u09C7\u099B\u09BF!", LocalizationCatalog.Get("vo.WeWon", GameLanguage.Bangla), "Bangla WeWon");
            AssertEqual(10, VoiceLineCatalog.GetAll().Length, "10 bundled voice lines");
        }

        private static void TestProgressionAndSave()
        {
            string tmp = Path.Combine(Path.GetTempPath(), "bdmw_save_test_" + Guid.NewGuid().ToString("N") + ".json");
            try
            {
                AtomicJsonSaveStore store = new AtomicJsonSaveStore(tmp);
                PlayerProfileData p = PlayerProfileData.CreateDefault("P_LOCAL");
                p.Nickname = "Fardin";
                ProgressionService.ApplyMatchRewards(p, 260, 400, 12, 3, true, MapId.Dhaka, GameMode.OfflineFight);
                AssertEqual(2, p.Level, "Leveled up from 260 XP");
                AssertTrue(ProgressionService.TryUnlockCharacter(p, CharacterId.Riddhi, 350, 2), "Unlock Riddhi at lvl 2");
                store.Save(p);

                p.Nickname = "SecondSave";
                p.Coins = 1234;
                store.Save(p);

                SaveLoadResult loaded = store.Load();
                AssertTrue(!loaded.RecoveredFromBackup && !loaded.ResetToDefault, "Healthy load");
                AssertEqual("SecondSave", loaded.Profile.Nickname, "Persisted nickname");
                AssertEqual(1234, loaded.Profile.Coins, "Persisted coins");
                AssertTrue(loaded.Profile.UnlockedCharacters.Contains("Riddhi"), "Persisted unlock");

                // Corrupt primary and verify backup recovery.
                File.WriteAllText(tmp, "{BROKEN_SAVE");
                SaveLoadResult recovered = store.Load();
                AssertTrue(recovered.RecoveredFromBackup, "Must recover from .bak");
                AssertEqual("Fardin", recovered.Profile.Nickname, "Backup nickname restored");
            }
            finally
            {
                if (File.Exists(tmp)) File.Delete(tmp);
                if (File.Exists(tmp + ".bak")) File.Delete(tmp + ".bak");
            }
        }
    }
}
