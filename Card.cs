namespace CardGame
{
    /// <summary>
    /// Represents a single card with a value between 1 and 8.
    /// </summary>
    public class Card
    {
        // ── Instance Variables ──────────────────────────────────────────
        private int _value;

        // ── Constructor ─────────────────────────────────────────────────
        /// <summary>
        /// Creates a card with the given value.
        /// </summary>
        /// <param name="value">An integer between 1 and 8.</param>
        public Card(int value)
        {
            _value = value;
        }

        // ── Getters / Setters ────────────────────────────────────────────
        public int GetValue()
        {
            return _value;
        }

        public void SetValue(int v)
        {
            _value = v;
        }

        /// <summary>
        /// Returns the score contribution of this card's pair: |card1 – card2|.
        /// This method is called on the higher-value card and takes the lower as a parameter.
        /// </summary>
        public int GetScore(Card other)
        {
            // Ensure result is always non-negative
            int high = (_value >= other.GetValue()) ? _value : other.GetValue();
            int low  = (_value < other.GetValue())  ? _value : other.GetValue();
            return high - low;
        }

        public override string ToString()
        {
            return $"[{_value}]";
        }
    }
}
