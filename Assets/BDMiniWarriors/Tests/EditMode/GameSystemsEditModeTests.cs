using System.Collections.Generic;
using System.IO;
using NUnit.Framework;
using BDMiniWarriors.Core;
using BDMiniWarriors.Domain.AI;
using BDMiniWarriors.Domain.Characters;
using BDMiniWarriors.Domain.Combat;
using BDMiniWarriors.Domain.Localization;
using BDMiniWarriors.Domain.Maps;
using BDMiniWarriors.Domain.Multiplayer;
using BDMiniWarriors.Domain.Progression;
using BDMiniWarriors.Domain.SaveSystem;
using BDMiniWarriors.Domain.Weapons;

namespace BDMiniWarriors.Tests
{
    public sealed class GameSystemsEditModeTests
    {
        [Test]
        public void ProjectIdentity_MatchesNonNegotiableRules()
        {
            Assert.AreEqual("BD MINI WARRIORS", GameRules.GameTitle);
            Assert.AreEqual("BATTLE OF BANGLADESH", GameRules.GameSubtitle);
            Assert.AreEqual("com.bdmini.warriors", GameRules.AndroidApplicationId);
            Assert.AreEqual(6, GameRules.MaxLanHumanPlayers);
        }

        [Test]
        public void Roster_ContainsExactNineCharactersWithBalancedStats()
        {
            IList<CharacterSpec> all = CharacterRosterData.GetAll();
            Assert.AreEqual(9, all.Count);
            Assert.AreEqual(15, CharacterRosterData.GetRequiredAnimationStates().Count);

            for (int i = 0; i < all.Count; i++)
            {
                float power = all[i].ComputeNormalizedPowerIndex();
                Assert.GreaterOrEqual(power, 0.94f, all[i].Id + " power too low");
                Assert.LessOrEqual(power, 1.07f, all[i].Id + " power too high (no pay-to-win)");
            }
        }

        [Test]
        public void Maps_AllEightUniqueReachableAndValid()
        {
            IList<MapSpec> maps = MapCatalogData.GetAll();
            Assert.AreEqual(8, maps.Count);
            HashSet<string> fingerprints = new HashSet<string>();
            CharacterSpec baseline = CharacterRosterData.GetById(CharacterId.Fardin);

            for (int i = 0; i < maps.Count; i++)
            {
                MapValidationReport r = MapReachabilityValidator.Validate(maps[i], baseline);
                Assert.IsTrue(r.IsValid, maps[i].Id + ": " + string.Join("; ", r.Errors.ToArray()));
                Assert.IsTrue(fingerprints.Add(r.LayoutFingerprint), "Duplicate layout fingerprint on " + maps[i].Id);
            }
        }

        [Test]
        public void Weapons_AllSixCategoriesDefined()
        {
            Assert.AreEqual(6, WeaponCatalogData.Count);
            WeaponLoadoutState loadout = new WeaponLoadoutState();
            loadout.Initialize(WeaponId.AssaultRifle, WeaponId.Pistol);
            WeaponSpec spec; bool empty;
            Assert.IsTrue(loadout.TryConsumeShot(out spec, out empty));
            Assert.AreEqual(29, loadout.ActiveSlot.AmmoInMag);
        }

        [Test]
        public void LanLobby_EnforcesExactSixHumanCapIncludingHost()
        {
            LanLobbyState lobby = new LanLobbyState();
            lobby.OpenHostRoom(0, "HOST", "Fardin", CharacterId.Fardin, "Dhaka Squad", "192.168.43.1", 7777);
            Assert.AreEqual(1, lobby.HumanPlayerCount);

            for (ulong c = 1; c <= 5; c++)
            {
                LanApprovalResult ok = lobby.ValidateAndAddClient(c, new LanConnectionRequest
                {
                    PlayerId = "P" + c,
                    PlayerName = "Player" + c,
                    ProtocolVersion = GameplayConstants.ProtocolVersion,
                    BuildVersion = GameplayConstants.BuildVersion,
                    RequestedCharacter = (CharacterId)c
                }, 0f);
                Assert.IsTrue(ok.Approved, "Expected client " + c + " to be approved");
            }

            Assert.AreEqual(6, lobby.HumanPlayerCount);

            LanApprovalResult seventh = lobby.ValidateAndAddClient(6, new LanConnectionRequest
            {
                PlayerId = "P6",
                PlayerName = "Seventh",
                ProtocolVersion = GameplayConstants.ProtocolVersion,
                BuildVersion = GameplayConstants.BuildVersion,
                RequestedCharacter = CharacterId.Raka
            }, 0f);
            Assert.IsFalse(seventh.Approved);
            Assert.AreEqual(DisconnectReason.RoomFull, seventh.RejectReason);
            Assert.AreEqual(6, lobby.HumanPlayerCount);
        }

        [Test]
        public void LanLobby_AiFillNeverCountsAsHuman()
        {
            LanLobbyState lobby = new LanLobbyState();
            lobby.OpenHostRoom(0, "HOST", "Fardin", CharacterId.Fardin, "Room", "192.168.43.1", 7777);
            lobby.ConfigureAiFill(true, 4, AiDifficulty.Normal);
            Assert.AreEqual(1, lobby.HumanPlayerCount);
            Assert.AreEqual(4, lobby.OptionalAiBots.Count);
        }

        [Test]
        public void SaveStore_RecoversFromBackupWhenPrimaryCorrupted()
        {
            string tempFile = Path.Combine(Path.GetTempPath(), "bdmw_test_" + System.Guid.NewGuid().ToString("N") + ".json");
            try
            {
                AtomicJsonSaveStore store = new AtomicJsonSaveStore(tempFile);
                PlayerProfileData p = PlayerProfileData.CreateDefault("TEST1");
                p.Coins = 777;
                p.Level = 4;
                store.Save(p);
                p.Coins = 999;
                store.Save(p); // Moves 777 version to .bak

                File.WriteAllText(tempFile, "{ CORRUPTED_JSON!!!");
                SaveLoadResult res = store.Load();
                Assert.IsTrue(res.RecoveredFromBackup);
                Assert.AreEqual(777, res.Profile.Coins);
                Assert.AreEqual(4, res.Profile.Level);
            }
            finally
            {
                if (File.Exists(tempFile)) File.Delete(tempFile);
                if (File.Exists(tempFile + ".bak")) File.Delete(tempFile + ".bak");
            }
        }

        [Test]
        public void Localization_AllKeysHaveEnglishAndBangla()
        {
            Assert.Greater(LocalizationCatalog.KeyCount, 80);
            foreach (LocalizedEntry e in LocalizationCatalog.GetAllEntries())
            {
                Assert.IsFalse(string.IsNullOrEmpty(e.English), "Missing English for " + e.Key);
                Assert.IsFalse(string.IsNullOrEmpty(e.Bangla), "Missing Bangla for " + e.Key);
            }
        }
    }
}
