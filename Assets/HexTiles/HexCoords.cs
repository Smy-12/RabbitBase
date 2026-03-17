using System;
using System.Collections.Generic;
using UnityEngine;

namespace HexTiles
{
    /// <summary>
    /// Coordinates of the hex tile (axial coordinates Q,R)
    /// </summary>
    [Serializable]
    public class HexCoords : System.Object
    {
        public HexCoords(int q, int r)
        {
            Q = q;
            R = r;
        }

        public int Q = 0;
        public int R = 0;

        /*
        ==========================================
        基础运算
        ==========================================
        */

        public static HexCoords operator +(HexCoords a, HexCoords b)
        {
            return new HexCoords(a.Q + b.Q, a.R + b.R);
        }

        public static HexCoords operator -(HexCoords a, HexCoords b)
        {
            return new HexCoords(a.Q - b.Q, a.R - b.R);
        }

        /*
        ==========================================
        距离计算
        ==========================================
        */

        public int Distance(HexCoords other)
        {
            return (Math.Abs(this.Q - other.Q)
                + Math.Abs(this.Q + this.R - other.Q - other.R)
                + Math.Abs(this.R - other.R)) / 2;
        }

        /*
        ==========================================
        判断范围
        ==========================================
        */

        public bool IsWithinBounds(HexCoords a, HexCoords b)
        {
            return Q >= a.Q && Q < b.Q && R >= a.R && R < b.R;
        }

        /*
        ==========================================
        获取范围内所有Hex
        ==========================================
        */

        public HexCoords[] CoordinateRange(int range)
        {
            if (range < 0)
                throw new ArgumentOutOfRangeException("range");

            if (range == 0)
                return new HexCoords[] { this };

            var results = new List<HexCoords>();

            for (int dx = -range; dx <= range; dx++)
            {
                for (int dy = Math.Max(-range, -dx - range); dy <= Math.Min(range, -dx + range); dy++)
                {
                    var dz = -dx - dy;
                    results.Add(this + new HexCoords(dx, dz));
                }
            }

            return results.ToArray();
        }

        /*
        ==========================================
        坐标转换
        ==========================================
        */

        /// <summary>
        /// 转换为 Odd-Q Offset 坐标
        /// </summary>
        public Vector2 ToOffset()
        {
            return new Vector2(Q, R + (Q - (Q & 1)) / 2f);
        }

        /// <summary>
        /// Hex坐标 -> 世界坐标
        /// </summary>
        public Vector3 ToWorldPosition(float diameter)
        {
            float radius = diameter / 2f;

            float x = radius * 3f / 2f * Q;
            float z = radius * Mathf.Sqrt(3f) * (R + Q / 2f);

            return new Vector3(x, 0, z);
        }

        /// <summary>
        /// 世界坐标 -> Hex坐标
        /// </summary>
        public static HexCoords FromPosition(Vector3 position, float diameter)
        {
            float radius = diameter / 2f;

            float q = (2f / 3f * position.x) / radius;
            float r = (-1f / 3f * position.x + Mathf.Sqrt(3f) / 3f * position.z) / radius;

            int rq = Mathf.RoundToInt(q);
            int rr = Mathf.RoundToInt(r);

            return new HexCoords(rq, rr);
        }

        /*
        ==========================================
        获取邻居Hex
        ==========================================
        */

        private static readonly HexCoords[] directions =
        {
            new HexCoords(1,0),
            new HexCoords(1,-1),
            new HexCoords(0,-1),
            new HexCoords(-1,0),
            new HexCoords(-1,1),
            new HexCoords(0,1)
        };

        public HexCoords[] GetNeighbors()
        {
            HexCoords[] results = new HexCoords[6];

            for (int i = 0; i < 6; i++)
            {
                results[i] = this + directions[i];
            }

            return results;
        }

        /*
        ==========================================
        Hash & Equals
        ==========================================
        */

        public override int GetHashCode()
        {
            unchecked
            {
                var hash = 17;
                hash = hash * 23 + Q.GetHashCode();
                hash = hash * 23 + R.GetHashCode();
                return hash;
            }
        }

        public override bool Equals(object obj)
        {
            if (obj == null || GetType() != obj.GetType())
                return false;

            var hexCoords = (HexCoords)obj;
            return hexCoords.Q == Q && hexCoords.R == R;
        }

        public static bool operator ==(HexCoords a, HexCoords b)
        {
            if (System.Object.ReferenceEquals(a, b))
                return true;

            if (((object)a == null) || ((object)b == null))
                return false;

            return a.Q == b.Q && a.R == b.R;
        }

        public static bool operator !=(HexCoords a, HexCoords b)
        {
            return !(a == b);
        }

        public override string ToString()
        {
            return string.Format("({0}, {1})", Q, R);
        }
    }
}