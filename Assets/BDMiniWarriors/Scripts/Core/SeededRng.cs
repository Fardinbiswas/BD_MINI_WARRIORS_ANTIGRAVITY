namespace BDMiniWarriors.Core
{
    /// <summary>Deterministic xorshift32 PRNG for reproducible simulation, AI spread, and tests.</summary>
    public sealed class SeededRng
    {
        private uint _state;

        public SeededRng(int seed)
        {
            _state = seed == 0 ? 0x6D2B79F5u : (uint)seed;
        }

        public uint NextUInt()
        {
            uint x = _state;
            x ^= x << 13;
            x ^= x >> 17;
            x ^= x << 5;
            _state = x;
            return x;
        }

        public float NextFloat01()
        {
            return (NextUInt() & 0x00FFFFFFu) / 16777216f;
        }

        public float Range(float min, float max)
        {
            return min + (max - min) * NextFloat01();
        }

        public int RangeInt(int minInclusive, int maxExclusive)
        {
            if (maxExclusive <= minInclusive) return minInclusive;
            uint span = (uint)(maxExclusive - minInclusive);
            return minInclusive + (int)(NextUInt() % span);
        }
    }

    public static class MathHelpers
    {
        public static float Clamp(float value, float min, float max)
        {
            if (value < min) return min;
            if (value > max) return max;
            return value;
        }

        public static int ClampInt(int value, int min, int max)
        {
            if (value < min) return min;
            if (value > max) return max;
            return value;
        }

        public static float MoveTowards(float current, float target, float maxDelta)
        {
            float diff = target - current;
            if (diff > maxDelta) return current + maxDelta;
            if (diff < -maxDelta) return current - maxDelta;
            return target;
        }

        public static float Abs(float v)
        {
            return v < 0f ? -v : v;
        }

        public static float Max(float a, float b)
        {
            return a > b ? a : b;
        }

        public static float Min(float a, float b)
        {
            return a < b ? a : b;
        }

        public static bool IsFinite(float v)
        {
            return !float.IsNaN(v) && !float.IsInfinity(v);
        }
    }
}
