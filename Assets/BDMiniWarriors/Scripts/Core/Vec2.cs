using System;

namespace BDMiniWarriors.Core
{
    /// <summary>Engine-independent 2D float vector for pure domain simulation and tests.</summary>
    public struct Vec2 : IEquatable<Vec2>
    {
        public float X;
        public float Y;

        public Vec2(float x, float y)
        {
            X = x;
            Y = y;
        }

        public static readonly Vec2 Zero = new Vec2(0f, 0f);
        public static readonly Vec2 Right = new Vec2(1f, 0f);
        public static readonly Vec2 Left = new Vec2(-1f, 0f);
        public static readonly Vec2 Up = new Vec2(0f, 1f);

        public float SqrMagnitude
        {
            get { return X * X + Y * Y; }
        }

        public float Magnitude
        {
            get { return (float)Math.Sqrt(X * X + Y * Y); }
        }

        public bool IsFinite
        {
            get { return !float.IsNaN(X) && !float.IsInfinity(X) && !float.IsNaN(Y) && !float.IsInfinity(Y); }
        }

        public Vec2 Normalized
        {
            get
            {
                float mag = Magnitude;
                if (mag > 0.00001f)
                {
                    return new Vec2(X / mag, Y / mag);
                }
                return Zero;
            }
        }

        public static float Dot(Vec2 a, Vec2 b)
        {
            return a.X * b.X + a.Y * b.Y;
        }

        public static float Distance(Vec2 a, Vec2 b)
        {
            float dx = a.X - b.X;
            float dy = a.Y - b.Y;
            return (float)Math.Sqrt(dx * dx + dy * dy);
        }

        public static float SqrDistance(Vec2 a, Vec2 b)
        {
            float dx = a.X - b.X;
            float dy = a.Y - b.Y;
            return dx * dx + dy * dy;
        }

        public static Vec2 Lerp(Vec2 a, Vec2 b, float t)
        {
            if (t < 0f) t = 0f;
            if (t > 1f) t = 1f;
            return new Vec2(a.X + (b.X - a.X) * t, a.Y + (b.Y - a.Y) * t);
        }

        public static Vec2 operator +(Vec2 a, Vec2 b) { return new Vec2(a.X + b.X, a.Y + b.Y); }
        public static Vec2 operator -(Vec2 a, Vec2 b) { return new Vec2(a.X - b.X, a.Y - b.Y); }
        public static Vec2 operator *(Vec2 a, float s) { return new Vec2(a.X * s, a.Y * s); }
        public static Vec2 operator /(Vec2 a, float s) { return new Vec2(a.X / s, a.Y / s); }

        public bool Equals(Vec2 other)
        {
            return Math.Abs(X - other.X) < 0.0001f && Math.Abs(Y - other.Y) < 0.0001f;
        }

        public override bool Equals(object obj)
        {
            if (obj is Vec2) return Equals((Vec2)obj);
            return false;
        }

        public override int GetHashCode()
        {
            unchecked
            {
                return (X.GetHashCode() * 397) ^ Y.GetHashCode();
            }
        }

        public override string ToString()
        {
            return string.Format("({0:0.##}, {1:0.##})", X, Y);
        }
    }

    /// <summary>Engine-independent axis-aligned bounding rectangle.</summary>
    public struct RectF
    {
        public float X;
        public float Y;
        public float Width;
        public float Height;

        public RectF(float x, float y, float width, float height)
        {
            X = x;
            Y = y;
            Width = width;
            Height = height;
        }

        public float Left { get { return X; } }
        public float Right { get { return X + Width; } }
        public float Bottom { get { return Y; } }
        public float Top { get { return Y + Height; } }
        public float CenterX { get { return X + Width * 0.5f; } }
        public float CenterY { get { return Y + Height * 0.5f; } }

        public bool Contains(Vec2 p)
        {
            return p.X >= Left && p.X <= Right && p.Y >= Bottom && p.Y <= Top;
        }

        public bool Overlaps(RectF other)
        {
            return Left < other.Right && Right > other.Left && Bottom < other.Top && Top > other.Bottom;
        }

        /// <summary>Slab-method segment vs AABB intersection. Returns true if segment [p0, p1] hits this rect.</summary>
        public bool IntersectsSegment(Vec2 p0, Vec2 p1, out float hitT)
        {
            hitT = 0f;
            float dx = p1.X - p0.X;
            float dy = p1.Y - p0.Y;
            float tMin = 0f;
            float tMax = 1f;

            if (Math.Abs(dx) < 0.000001f)
            {
                if (p0.X < Left || p0.X > Right) return false;
            }
            else
            {
                float invD = 1f / dx;
                float t1 = (Left - p0.X) * invD;
                float t2 = (Right - p0.X) * invD;
                if (t1 > t2) { float tmp = t1; t1 = t2; t2 = tmp; }
                if (t1 > tMin) tMin = t1;
                if (t2 < tMax) tMax = t2;
                if (tMin > tMax) return false;
            }

            if (Math.Abs(dy) < 0.000001f)
            {
                if (p0.Y < Bottom || p0.Y > Top) return false;
            }
            else
            {
                float invD = 1f / dy;
                float t1 = (Bottom - p0.Y) * invD;
                float t2 = (Top - p0.Y) * invD;
                if (t1 > t2) { float tmp = t1; t1 = t2; t2 = tmp; }
                if (t1 > tMin) tMin = t1;
                if (t2 < tMax) tMax = t2;
                if (tMin > tMax) return false;
            }

            hitT = tMin;
            return true;
        }
    }
}
