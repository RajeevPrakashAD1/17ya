using System;

namespace SeventeenYA
{
    [Serializable]
    public struct CombinationKey : IEquatable<CombinationKey>
    {
        public ObjectId a;
        public ObjectId b;

        public CombinationKey(ObjectId x, ObjectId y)
        {
            if ((int)x <= (int)y) { a = x; b = y; }
            else { a = y; b = x; }
        }

        public bool Equals(CombinationKey other) => a == other.a && b == other.b;
        public override bool Equals(object obj) => obj is CombinationKey k && Equals(k);
        public override int GetHashCode() => ((int)a * 397) ^ (int)b;
        public override string ToString() => $"{a}+{b}";
    }
}
