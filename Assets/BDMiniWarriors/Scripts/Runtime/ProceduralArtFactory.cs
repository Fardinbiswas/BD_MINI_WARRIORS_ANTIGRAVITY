using System.Collections.Generic;
using UnityEngine;
using BDMiniWarriors.Core;
using BDMiniWarriors.Domain.Characters;
using BDMiniWarriors.Domain.Maps;

namespace BDMiniWarriors.Runtime
{
    /// <summary>
    /// Creates original stylized 2D textures & sprites at runtime when bundled PNGs are absent.
    /// Ensures every character, weapon, tile, landmark, and map skyline has a distinct silhouette
    /// and hand-inked outline while never referencing Assets/BDMiniWarriors/Art/ReferenceOnly/.
    /// </summary>
    public static class ProceduralArtFactory
    {
        private static readonly Dictionary<string, Sprite> _cache = new Dictionary<string, Sprite>();

        public static Color ParseHex(string hex, Color fallback)
        {
            Color c;
            if (!string.IsNullOrEmpty(hex) && ColorUtility.TryParseHtmlString(hex, out c)) return c;
            return fallback;
        }

        public static Sprite GetSolidSprite(string key, Color color)
        {
            Sprite s;
            if (_cache.TryGetValue(key, out s) && s != null) return s;

            Texture2D tex = new Texture2D(16, 16, TextureFormat.RGBA32, false);
            tex.filterMode = FilterMode.Bilinear;
            tex.wrapMode = TextureWrapMode.Clamp;
            Color[] px = new Color[16 * 16];
            for (int i = 0; i < px.Length; i++) px[i] = color;
            tex.SetPixels(px);
            tex.Apply();

            s = Sprite.Create(tex, new Rect(0, 0, 16, 16), new Vector2(0.5f, 0.5f), 16f);
            _cache[key] = s;
            return s;
        }

        public static Sprite GetCircleSprite(string key, Color fill, Color outline, int size)
        {
            Sprite s;
            if (_cache.TryGetValue(key, out s) && s != null) return s;

            Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            tex.filterMode = FilterMode.Bilinear;
            float half = size * 0.5f;
            float rOuter = half - 1f;
            float rInner = half - Mathf.Max(2f, size * 0.08f);
            Color clear = new Color(0, 0, 0, 0);

            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float dx = x + 0.5f - half;
                    float dy = y + 0.5f - half;
                    float d = Mathf.Sqrt(dx * dx + dy * dy);
                    if (d <= rInner) tex.SetPixel(x, y, fill);
                    else if (d <= rOuter) tex.SetPixel(x, y, outline);
                    else tex.SetPixel(x, y, clear);
                }
            }
            tex.Apply();
            s = Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), size);
            _cache[key] = s;
            return s;
        }

        public static Sprite GetCharacterPortrait(CharacterSpec spec)
        {
            string key = "portrait_" + spec.Id;
            Sprite cached;
            if (_cache.TryGetValue(key, out cached) && cached != null) return cached;

            Sprite bundled = Resources.Load<Sprite>(spec.PortraitResourceKey);
            if (bundled != null)
            {
                _cache[key] = bundled;
                return bundled;
            }

            int w = 96;
            int h = 96;
            Texture2D tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
            tex.filterMode = FilterMode.Bilinear;

            Color primary = ParseHex(spec.PrimaryColorHex, Color.red);
            Color secondary = ParseHex(spec.SecondaryColorHex, Color.gray);
            Color accent = ParseHex(spec.AccentColorHex, Color.yellow);
            Color skin = ParseHex(spec.SkinToneHex, new Color(0.8f, 0.6f, 0.45f));
            Color hair = ParseHex(spec.HairColorHex, Color.black);
            Color ink = new Color(0.08f, 0.09f, 0.14f, 1f);
            Color bgTop = Color.Lerp(secondary, new Color(0.08f, 0.12f, 0.25f), 0.5f);
            Color bgBot = Color.Lerp(primary, new Color(0.15f, 0.1f, 0.2f), 0.65f);

            for (int y = 0; y < h; y++)
            {
                Color bg = Color.Lerp(bgBot, bgTop, y / (float)h);
                for (int x = 0; x < w; x++) tex.SetPixel(x, y, bg);
            }

            // Shoulders / jacket / tunic silhouette.
            FillRect(tex, 18, 0, 60, 32, primary, ink, 2);
            FillRect(tex, 42, 0, 12, 30, accent, ink, 1);

            // Head & face.
            FillEllipse(tex, 48, 55, 20, 23, skin, ink, 2);

            // Hair style differentiation.
            if (spec.IsFemale)
            {
                FillEllipse(tex, 48, 69, 24, 15, hair, ink, 2);
                if (spec.HairStyleId == "HighPonytail")
                {
                    FillEllipse(tex, 72, 60, 10, 18, hair, ink, 2);
                }
                else
                {
                    FillRect(tex, 22, 26, 12, 38, hair, ink, 1);
                    FillRect(tex, 62, 26, 12, 38, hair, ink, 1);
                }
            }
            else
            {
                FillEllipse(tex, 48, 72, 23, 13, hair, ink, 2);
                if (spec.HairStyleId == "ShortSpiked")
                {
                    FillRect(tex, 32, 78, 8, 10, hair, ink, 1);
                    FillRect(tex, 44, 80, 9, 11, hair, ink, 1);
                    FillRect(tex, 56, 77, 8, 9, hair, ink, 1);
                }
            }

            // Eyes & glasses/shades accessories.
            if (spec.AccessoryId == "DarkShades")
            {
                FillRect(tex, 33, 52, 13, 8, new Color(0.05f, 0.08f, 0.14f), accent, 1);
                FillRect(tex, 50, 52, 13, 8, new Color(0.05f, 0.08f, 0.14f), accent, 1);
                FillRect(tex, 46, 55, 4, 2, ink, ink, 0);
            }
            else if (spec.AccessoryId == "RoundGlasses")
            {
                FillEllipse(tex, 40, 55, 7, 7, new Color(0.8f, 0.95f, 1f, 0.85f), ink, 2);
                FillEllipse(tex, 56, 55, 7, 7, new Color(0.8f, 0.95f, 1f, 0.85f), ink, 2);
                FillRect(tex, 39, 54, 3, 3, ink, ink, 0);
                FillRect(tex, 55, 54, 3, 3, ink, ink, 0);
            }
            else if (spec.AccessoryId == "TacticalGoggles")
            {
                FillRect(tex, 31, 68, 34, 8, accent, ink, 1);
                FillRect(tex, 39, 54, 4, 4, ink, ink, 0);
                FillRect(tex, 54, 54, 4, 4, ink, ink, 0);
            }
            else
            {
                FillRect(tex, 39, 54, 4, 4, ink, ink, 0);
                FillRect(tex, 54, 54, 4, 4, ink, ink, 0);
            }

            // Subtle smile / resolve mouth.
            FillRect(tex, 43, 42, 10, 2, ink, ink, 0);

            tex.Apply();
            Sprite sp = Sprite.Create(tex, new Rect(0, 0, w, h), new Vector2(0.5f, 0.5f), w);
            _cache[key] = sp;
            return sp;
        }

        public static Sprite GetWeaponSprite(WeaponId id)
        {
            string key = "wpn_" + id;
            Sprite cached;
            if (_cache.TryGetValue(key, out cached) && cached != null) return cached;

            Sprite bundled = Resources.Load<Sprite>("Weapons/WPN_" + id);
            if (bundled != null)
            {
                _cache[key] = bundled;
                return bundled;
            }

            int w = 64;
            int h = 28;
            Texture2D tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
            ClearTex(tex);
            Color metal = new Color(0.24f, 0.28f, 0.34f);
            Color dark = new Color(0.11f, 0.13f, 0.18f);
            Color wood = new Color(0.55f, 0.33f, 0.16f);
            Color accent = new Color(0.88f, 0.65f, 0.22f);

            switch (id)
            {
                case WeaponId.Pistol:
                    FillRect(tex, 18, 12, 24, 9, metal, dark, 1);
                    FillRect(tex, 18, 4, 8, 11, dark, dark, 1);
                    break;
                case WeaponId.AssaultRifle:
                    FillRect(tex, 6, 12, 14, 7, dark, dark, 1);
                    FillRect(tex, 18, 11, 28, 9, metal, dark, 1);
                    FillRect(tex, 46, 14, 15, 4, metal, dark, 1);
                    FillRect(tex, 28, 4, 7, 9, accent, dark, 1);
                    break;
                case WeaponId.Shotgun:
                    FillRect(tex, 4, 10, 18, 8, wood, dark, 1);
                    FillRect(tex, 20, 12, 36, 7, metal, dark, 1);
                    FillRect(tex, 32, 8, 14, 4, wood, dark, 1);
                    break;
                case WeaponId.SniperRifle:
                    FillRect(tex, 4, 10, 16, 7, wood, dark, 1);
                    FillRect(tex, 18, 11, 44, 5, metal, dark, 1);
                    FillRect(tex, 24, 17, 16, 5, dark, accent, 1);
                    break;
                case WeaponId.MachineGun:
                    FillRect(tex, 4, 10, 14, 10, dark, dark, 1);
                    FillRect(tex, 16, 9, 32, 11, metal, dark, 1);
                    FillRect(tex, 48, 13, 14, 5, dark, dark, 1);
                    FillRect(tex, 26, 2, 12, 8, accent, dark, 1);
                    break;
                case WeaponId.Grenade:
                    FillEllipse(tex, 32, 13, 10, 11, new Color(0.28f, 0.45f, 0.22f), dark, 2);
                    FillRect(tex, 28, 22, 8, 5, metal, dark, 1);
                    break;
            }

            tex.Apply();
            Sprite sp = Sprite.Create(tex, new Rect(0, 0, w, h), new Vector2(0.32f, 0.5f), 42f);
            _cache[key] = sp;
            return sp;
        }

        public static Sprite GetMapSkySprite(MapSpec map)
        {
            string key = "sky_" + map.Id;
            Sprite cached;
            if (_cache.TryGetValue(key, out cached) && cached != null) return cached;

            int w = 512;
            int h = 256;
            Texture2D tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
            tex.filterMode = FilterMode.Bilinear;
            tex.wrapMode = TextureWrapMode.Clamp;

            Color top = ParseHex(map.Atmosphere.SkyTopHex, new Color(0.15f, 0.2f, 0.45f));
            Color mid = ParseHex(map.Atmosphere.SkyMidHex, new Color(0.45f, 0.55f, 0.78f));
            Color bot = ParseHex(map.Atmosphere.SkyHorizonHex, new Color(0.95f, 0.7f, 0.45f));

            for (int y = 0; y < h; y++)
            {
                float t = y / (float)(h - 1);
                Color c = t < 0.5f ? Color.Lerp(bot, mid, t * 2f) : Color.Lerp(mid, top, (t - 0.5f) * 2f);
                for (int x = 0; x < w; x++) tex.SetPixel(x, y, c);
            }

            // Distinct skyline silhouette per Bangladesh map.
            Color farSil = Color.Lerp(mid, new Color(0.08f, 0.12f, 0.2f), 0.55f);
            Color sun = new Color(1f, 0.94f, 0.74f, 0.85f);
            FillEllipse(tex, 380, 145, 28, 28, sun, sun, 0);

            switch (map.Id)
            {
                case MapId.Dhaka:
                    for (int bx = 0; bx < w; bx += 22)
                    {
                        int bh = 38 + ((bx * 37) % 72);
                        FillRect(tex, bx, 0, 18, bh, farSil, farSil, 0);
                    }
                    break;
                case MapId.Rangamati:
                    for (int x = 0; x < w; x++)
                    {
                        int hh = (int)(56 + Mathf.Sin(x * 0.025f) * 28 + Mathf.Sin(x * 0.06f) * 14);
                        for (int y = 0; y < hh; y++) tex.SetPixel(x, y, farSil);
                    }
                    break;
                case MapId.Chittagong:
                    for (int bx = 0; bx < w; bx += 64)
                    {
                        FillRect(tex, bx + 12, 0, 8, 92, farSil, farSil, 0);
                        FillRect(tex, bx, 82, 42, 6, farSil, farSil, 0);
                    }
                    break;
                case MapId.Gazipur:
                    for (int bx = 0; bx < w; bx += 55)
                    {
                        FillRect(tex, bx, 0, 38, 46, farSil, farSil, 0);
                        FillRect(tex, bx + 28, 46, 6, 48, farSil, farSil, 0);
                    }
                    break;
                default:
                    // Rivers, chars, plains, coastal horizon undulations.
                    for (int x = 0; x < w; x++)
                    {
                        int hh = (int)(26 + Mathf.Sin(x * 0.03f + (int)map.Id) * 10);
                        for (int y = 0; y < hh; y++) tex.SetPixel(x, y, farSil);
                    }
                    FillRect(tex, 0, 0, w, 18, Color.Lerp(top, new Color(0.05f, 0.35f, 0.52f), 0.55f), farSil, 0);
                    break;
            }

            tex.Apply();
            Sprite sp = Sprite.Create(tex, new Rect(0, 0, w, h), new Vector2(0.5f, 0.5f), 16f);
            _cache[key] = sp;
            return sp;
        }

        public static Sprite GetSurfaceTileSprite(string surfaceTag)
        {
            string key = "tile_" + surfaceTag;
            Sprite cached;
            if (_cache.TryGetValue(key, out cached) && cached != null) return cached;

            int s = 32;
            Texture2D tex = new Texture2D(s, s, TextureFormat.RGBA32, false);
            Color baseC = new Color(0.38f, 0.40f, 0.44f);
            Color topC = new Color(0.55f, 0.57f, 0.62f);
            Color ink = new Color(0.11f, 0.13f, 0.18f);

            switch (surfaceTag)
            {
                case "Earth":
                    baseC = new Color(0.45f, 0.31f, 0.20f);
                    topC = new Color(0.28f, 0.58f, 0.22f);
                    break;
                case "Wood":
                    baseC = new Color(0.52f, 0.33f, 0.17f);
                    topC = new Color(0.68f, 0.46f, 0.25f);
                    break;
                case "Steel":
                    baseC = new Color(0.26f, 0.32f, 0.38f);
                    topC = new Color(0.46f, 0.56f, 0.66f);
                    break;
                case "Container":
                    baseC = new Color(0.72f, 0.23f, 0.18f);
                    topC = new Color(0.86f, 0.35f, 0.26f);
                    break;
                case "Boat":
                    baseC = new Color(0.40f, 0.26f, 0.16f);
                    topC = new Color(0.22f, 0.55f, 0.65f);
                    break;
                case "TinRoof":
                    baseC = new Color(0.35f, 0.44f, 0.50f);
                    topC = new Color(0.62f, 0.72f, 0.78f);
                    break;
                default: // Concrete
                    baseC = new Color(0.48f, 0.44f, 0.40f);
                    topC = new Color(0.68f, 0.63f, 0.58f);
                    break;
            }

            for (int y = 0; y < s; y++)
            {
                for (int x = 0; x < s; x++)
                {
                    Color c = y >= s - 6 ? topC : baseC;
                    if (y == s - 1 || y == 0 || x == 0 || x == s - 1) c = ink;
                    else if ((x % 8 == 0 && y < s - 6) || (y == 14)) c = Color.Lerp(c, ink, 0.25f);
                    tex.SetPixel(x, y, c);
                }
            }
            tex.Apply();
            tex.wrapMode = TextureWrapMode.Repeat;
            Sprite sp = Sprite.Create(tex, new Rect(0, 0, s, s), new Vector2(0.5f, 0.5f), 32f);
            _cache[key] = sp;
            return sp;
        }

        private static void ClearTex(Texture2D tex)
        {
            Color clear = new Color(0, 0, 0, 0);
            for (int y = 0; y < tex.height; y++)
                for (int x = 0; x < tex.width; x++)
                    tex.SetPixel(x, y, clear);
        }

        private static void FillRect(Texture2D tex, int x0, int y0, int w, int h, Color fill, Color outline, int border)
        {
            for (int y = y0; y < y0 + h; y++)
            {
                if (y < 0 || y >= tex.height) continue;
                for (int x = x0; x < x0 + w; x++)
                {
                    if (x < 0 || x >= tex.width) continue;
                    bool isBorder = border > 0 && (x < x0 + border || x >= x0 + w - border || y < y0 + border || y >= y0 + h - border);
                    tex.SetPixel(x, y, isBorder ? outline : fill);
                }
            }
        }

        private static void FillEllipse(Texture2D tex, int cx, int cy, int rx, int ry, Color fill, Color outline, int border)
        {
            for (int y = cy - ry - 1; y <= cy + ry + 1; y++)
            {
                if (y < 0 || y >= tex.height) continue;
                for (int x = cx - rx - 1; x <= cx + rx + 1; x++)
                {
                    if (x < 0 || x >= tex.width) continue;
                    float nx = (x - cx) / (float)rx;
                    float ny = (y - cy) / (float)ry;
                    float d = nx * nx + ny * ny;
                    if (d <= 1.0f)
                    {
                        float inner = (1f - border / (float)Mathf.Max(rx, 4));
                        tex.SetPixel(x, y, (border > 0 && d >= inner * inner) ? outline : fill);
                    }
                }
            }
        }
    }
}
