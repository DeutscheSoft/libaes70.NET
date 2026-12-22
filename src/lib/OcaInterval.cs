namespace DeusO.AES70
{
    /// <summary>
    /// An interval of values between <see cref="Min" /> and <see cref="Max" />.
    /// </summary>
    public class OcaInterval<T>
    {
        /// <summary>
        /// Lower limit of the interval.
        /// </summary>
        public T Min;

        /// <summary>
        /// Upper limit of the interval.
        /// </summary>
        public T Max;

        /// <summary>
        /// Defines whether the limits exist and if they are part of the interval.
        /// </summary>
        public OcaIntervalBounds Bounds;

        /// <summary>
        /// Default constructor. Leaves all properties uninitialized.
        /// </summary>
        public OcaInterval() { }

        /// <summary>
        /// Initializes all properties to the given value.
        /// </summary>
        public OcaInterval(T Min, T Max, OcaIntervalBounds Bounds)
        {
            this.Min = Min;
            this.Max = Max;
            this.Bounds = Bounds;
        }

        /// <summary>
        /// Returns <c>true</c> if all members are equal.
        /// </summary>
        public override bool Equals(object o)
        {
            var other = o as OcaInterval<T>;

            return other != null &&
                   ContentComparer.AreEqual(Min, other.Min) &&
                   ContentComparer.AreEqual(Max, other.Max) &&
                   ContentComparer.AreEqual(Bounds, other.Bounds);
        }

        /// <summary>
        /// Returns a hash value for this object.
        /// </summary>
        public override int GetHashCode()
        {
            return ContentComparer.HashCode(Min) ^
                   ContentComparer.HashCode(Max) ^
                   ContentComparer.HashCode(Bounds);
        }
    }
}
