using UnityEngine;

namespace AnimeArena.Core
{
    /// <summary>
    /// Özel PNG/WebP asset henüz eklenmediğinde pikselsiz, anti-aliased HD prosedürel
    /// sprite, halka, parlama, elmas ve zemin dokuları üretir.
    /// </summary>
    public static class RuntimeSpriteFactory
    {
        private static Sprite _softCircle;
        private static Sprite _outlinedDisc;
        private static Sprite _ring;
        private static Sprite _diamond;
        private static Sprite _slashArc;
        private static Sprite _square;
        private static Texture2D _defaultGroundTex;

        public static Sprite SoftCircle => _softCircle != null ? _softCircle : (_softCircle = BuildSoftCircle(128));
        public static Sprite OutlinedDisc => _outlinedDisc != null ? _outlinedDisc : (_outlinedDisc = BuildOutlinedDisc(128));
        public static Sprite Ring => _ring != null ? _ring : (_ring = BuildRing(128, 0.78f, 0.94f));
        public static Sprite Diamond => _diamond != null ? _diamond : (_diamond = BuildDiamond(64));
        public static Sprite SlashArc => _slashArc != null ? _slashArc : (_slashArc = BuildSlashArc(128));
        public static Sprite Square => _square != null ? _square : (_square = BuildSquare(16));
        public static Texture2D DefaultGroundTex => _defaultGroundTex != null ? _defaultGroundTex : (_defaultGroundTex = BuildGroundTexture(256));

        public static Font GetDefaultFont()
        {
            Font f = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            if (f == null) f = Resources.GetBuiltinResource<Font>("Arial.ttf");
            if (f == null) f = Font.CreateDynamicFontFromOSFont("Arial", 24);
            return f;
        }

        private static Sprite BuildSoftCircle(int size)
        {
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            tex.filterMode = FilterMode.Bilinear;
            float half = size * 0.5f;
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float d = Vector2.Distance(new Vector2(x + 0.5f, y + 0.5f), new Vector2(half, half)) / half;
                    float a = Mathf.Clamp01(1f - d);
                    a = a * a;
                    tex.SetPixel(x, y, new Color(1f, 1f, 1f, a));
                }
            }
            tex.Apply();
            return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), size);
        }

        private static Sprite BuildOutlinedDisc(int size)
        {
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            tex.filterMode = FilterMode.Bilinear;
            float half = size * 0.5f;
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float nx = (x + 0.5f - half) / half;
                    float ny = (y + 0.5f - half) / half;
                    float d = Mathf.Sqrt(nx * nx + ny * ny);
                    if (d > 0.96f)
                    {
                        tex.SetPixel(x, y, Color.clear);
                    }
                    else if (d > 0.84f)
                    {
                        float aa = Mathf.Clamp01((0.96f - d) / 0.04f);
                        tex.SetPixel(x, y, new Color(0.05f, 0.05f, 0.1f, aa));
                    }
                    else
                    {
                        float highlight = Mathf.Clamp01(1f - Vector2.Distance(new Vector2(nx, ny), new Vector2(-0.25f, 0.25f)) * 0.9f);
                        float shade = Mathf.Lerp(0.72f, 1.0f, highlight);
                        tex.SetPixel(x, y, new Color(shade, shade, shade, 1f));
                    }
                }
            }
            tex.Apply();
            return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), size);
        }

        private static Sprite BuildRing(int size, float innerR, float outerR)
        {
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            tex.filterMode = FilterMode.Bilinear;
            float half = size * 0.5f;
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float d = Vector2.Distance(new Vector2(x + 0.5f, y + 0.5f), new Vector2(half, half)) / half;
                    float a = 0f;
                    if (d >= innerR && d <= outerR)
                    {
                        float edgeIn = Mathf.Clamp01((d - innerR) / 0.04f);
                        float edgeOut = Mathf.Clamp01((outerR - d) / 0.04f);
                        a = Mathf.Min(edgeIn, edgeOut);
                    }
                    tex.SetPixel(x, y, new Color(1f, 1f, 1f, a));
                }
            }
            tex.Apply();
            return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), size);
        }

        private static Sprite BuildDiamond(int size)
        {
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            tex.filterMode = FilterMode.Bilinear;
            float half = size * 0.5f;
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float dx = Mathf.Abs((x + 0.5f - half) / half);
                    float dy = Mathf.Abs((y + 0.5f - half) / half);
                    float md = dx + dy;
                    float a = Mathf.Clamp01((0.92f - md) * 14f);
                    tex.SetPixel(x, y, new Color(1f, 1f, 1f, a));
                }
            }
            tex.Apply();
            return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), size);
        }

        private static Sprite BuildSlashArc(int size)
        {
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            tex.filterMode = FilterMode.Bilinear;
            float half = size * 0.5f;
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float nx = (x + 0.5f - half) / half;
                    float ny = (y + 0.5f - half) / half;
                    float d = Mathf.Sqrt(nx * nx + ny * ny);
                    float ang = Mathf.Atan2(ny, nx); // -PI..PI, sağa bakan hilal
                    float angFactor = Mathf.Clamp01(1f - Mathf.Abs(ang) / 1.15f);
                    float thickness = 0.24f * angFactor;
                    float ringDist = Mathf.Abs(d - 0.72f);
                    float a = angFactor > 0f ? Mathf.Clamp01((thickness - ringDist) * 10f) * angFactor : 0f;
                    tex.SetPixel(x, y, new Color(1f, 1f, 1f, a));
                }
            }
            tex.Apply();
            return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), size);
        }

        private static Sprite BuildSquare(int size)
        {
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            var cols = new Color[size * size];
            for (int i = 0; i < cols.Length; i++) cols[i] = Color.white;
            tex.SetPixels(cols);
            tex.Apply();
            return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), size);
        }

        private static Texture2D BuildGroundTexture(int size)
        {
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            tex.wrapMode = TextureWrapMode.Repeat;
            tex.filterMode = FilterMode.Bilinear;
            Color tileA = new Color(0.063f, 0.075f, 0.145f);
            Color tileB = new Color(0.051f, 0.063f, 0.125f);
            Color border = new Color(0.54f, 0.36f, 0.96f, 0.14f);

            int half = size / 2;
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    bool alt = ((x / half) + (y / half)) % 2 == 0;
                    Color c = alt ? tileA : tileB;
                    int lx = x % half;
                    int ly = y % half;
                    if (lx <= 2 || ly <= 2 || lx >= half - 3 || ly >= half - 3)
                        c = Color.Lerp(c, border, 0.35f);
                    tex.SetPixel(x, y, c);
                }
            }
            tex.Apply();
            return tex;
        }
    }
}
