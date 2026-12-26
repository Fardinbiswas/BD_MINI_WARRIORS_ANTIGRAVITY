using System.Collections.Generic;
using BDMiniWarriors.Core;
using BDMiniWarriors.Domain.Characters;

namespace BDMiniWarriors.Domain.Maps
{
    public sealed class MapValidationReport
    {
        public MapId MapId;
        public bool IsValid;
        public string LayoutFingerprint;
        public List<string> Errors = new List<string>();
    }

    /// <summary>Validates spawn clearance, pickup clearance, landmarks, interactables, and platform reachability.</summary>
    public static class MapReachabilityValidator
    {
        public static MapValidationReport Validate(MapSpec map, CharacterSpec baselineCharacter)
        {
            MapValidationReport report = new MapValidationReport();
            report.MapId = map.Id;
            report.LayoutFingerprint = map.ComputeLayoutFingerprint();

            if (map.Platforms == null || map.Platforms.Length < 4)
            {
                report.Errors.Add("Map has fewer than 4 platforms.");
            }
            if (map.Landmarks == null || map.Landmarks.Length < 3)
            {
                report.Errors.Add("Map requires at least 3 recognizable local landmarks.");
            }
            if (map.Interactables == null || map.Interactables.Length < 1)
            {
                report.Errors.Add("Map requires at least 1 interactive environmental element.");
            }
            if (map.SpawnPoints == null || map.SpawnPoints.Length < GameRules.MaxLanHumanPlayers)
            {
                report.Errors.Add("Map requires at least 6 spawn points for 6-player LAN.");
            }

            // Validate spawn clearance against solid geometry and world bounds.
            if (map.SpawnPoints != null)
            {
                for (int i = 0; i < map.SpawnPoints.Length; i++)
                {
                    MapSpawnPoint sp = map.SpawnPoints[i];
                    RectF box = CharacterMotorSim.GetActorBounds(sp.Position);
                    if (box.Left < map.WorldBounds.Left || box.Right > map.WorldBounds.Right ||
                        box.Bottom < map.WorldBounds.Bottom || box.Top > map.WorldBounds.Top)
                    {
                        report.Errors.Add("Spawn out of world bounds: " + sp.Id);
                    }
                    // Raise slightly to test body overlap without penalizing feet resting on top surface.
                    RectF innerBox = new RectF(box.X + 0.04f, box.Y + 0.08f, box.Width - 0.08f, box.Height - 0.12f);
                    for (int p = 0; p < map.Platforms.Length; p++)
                    {
                        if (map.Platforms[p].Kind == PlatformKind.Solid && innerBox.Overlaps(map.Platforms[p].Bounds))
                        {
                            report.Errors.Add("Spawn overlaps solid platform: " + sp.Id + " <-> " + map.Platforms[p].Id);
                        }
                    }
                }
            }

            // Validate pickups are not embedded inside solid geometry.
            if (map.PickupPoints != null)
            {
                for (int i = 0; i < map.PickupPoints.Length; i++)
                {
                    MapPickupPoint pk = map.PickupPoints[i];
                    if (!map.WorldBounds.Contains(pk.Position))
                    {
                        report.Errors.Add("Pickup out of world bounds: " + pk.Id);
                    }
                    for (int p = 0; p < map.Platforms.Length; p++)
                    {
                        if (map.Platforms[p].Kind == PlatformKind.Solid && map.Platforms[p].Bounds.Contains(pk.Position))
                        {
                            report.Errors.Add("Pickup embedded inside solid geometry: " + pk.Id + " <-> " + map.Platforms[p].Id);
                        }
                    }
                }
            }

            // Reachability BFS across all platforms using jump + jetpack flight envelope.
            if (map.Platforms != null && map.Platforms.Length > 0)
            {
                float maxVertReach = 7.5f;   // Comfortable single-hop climb with jump + partial jetpack
                float maxHorizReach = 12.5f; // Comfortable gap cross with run + jetpack
                if (baselineCharacter != null)
                {
                    maxVertReach = MathHelpers.Max(maxVertReach, baselineCharacter.JetpackFuelSeconds * 3.0f);
                    maxHorizReach = MathHelpers.Max(maxHorizReach, baselineCharacter.MoveSpeed * baselineCharacter.JetpackFuelSeconds * 0.75f);
                }

                bool[] visited = new bool[map.Platforms.Length];
                Queue<int> queue = new Queue<int>();
                visited[0] = true;
                queue.Enqueue(0);

                while (queue.Count > 0)
                {
                    int cur = queue.Dequeue();
                    RectF a = map.Platforms[cur].Bounds;

                    for (int j = 0; j < map.Platforms.Length; j++)
                    {
                        if (visited[j]) continue;
                        RectF b = map.Platforms[j].Bounds;

                        float hGap = HorizontalGap(a, b);
                        float vDiff = b.Top - a.Top;
                        if (hGap <= maxHorizReach && vDiff <= maxVertReach)
                        {
                            visited[j] = true;
                            queue.Enqueue(j);
                        }
                    }
                }

                for (int i = 0; i < visited.Length; i++)
                {
                    if (!visited[i])
                    {
                        report.Errors.Add("Unreachable platform from main floor: " + map.Platforms[i].Id);
                    }
                }
            }

            report.IsValid = report.Errors.Count == 0;
            return report;
        }

        private static float HorizontalGap(RectF a, RectF b)
        {
            if (a.Right < b.Left) return b.Left - a.Right;
            if (b.Right < a.Left) return a.Left - b.Right;
            return 0f;
        }
    }
}
