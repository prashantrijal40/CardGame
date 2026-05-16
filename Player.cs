namespace CardGame
{
    /// <summary>
    /// Represents either a human player or the computer opponent.
    /// </summary>
    public class Player
    {
        // ── Instance Variables ──────────────────────────────────────────
        private string _name;
        private Card[] _cards;   // Always holds exactly 2 cards
        private bool _isHuman;

        // ── Constructor ─────────────────────────────────────────────────
        public Player(string name, bool isHuman)
        {
            _name    = name;
            _isHuman = isHuman;
            _cards   = new Card[2];  // Initialise array for 2 cards
        }

        // ── Getters / Setters ────────────────────────────────────────────
        public string GetName()   => _name;
        public Card[] GetCards()  => _cards;
        public bool   IsHuman()   => _isHuman;

        public void SetCard(int index, Card c)
        {
            if (index == 0 || index == 1)
                _cards[index] = c;
        }

        // ── Game Logic ───────────────────────────────────────────────────
        /// <summary>
        /// Returns the current round score: |card[0].value – card[1].value|
        /// </summary>
        public int GetScore()
        {
            int a = _cards[0].GetValue();
            int b = _cards[1].GetValue();
            return (a > b) ? a - b : b - a;
        }

        /// <summary>
        /// Returns the combined total of both card values (used for tiebreak).
        /// </summary>
        public int GetHandTotal()
        {
            return _cards[0].GetValue() + _cards[1].GetValue();
        }

        /// <summary>
        /// For the computer: decides whether to swap based on current score.
        /// Computer swaps if its score is 3 or higher.
        /// </summary>
        public bool WantsToSwap()
        {
            if (_isHuman)
                return false; // Human decision handled separately in Game
            return GetScore() >= 3;
        }

        /// <summary>
        /// Displays the player's cards (shows face-down for the computer
        /// unless revealAll is true).
        /// </summary>
        public void DisplayCards(bool revealAll = true)
        {
            if (!_isHuman && !revealAll)
            {
                Console.WriteLine($"  {_name}'s cards: [?] [?]");
            }
            else
            {
                Console.WriteLine($"  {_name}'s cards: {_cards[0]} {_cards[1]}  (Score: {GetScore()})");
            }
        }

        public override string ToString()
        {
            return $"{_name}: cards {_cards[0]} {_cards[1]}, score {GetScore()}";
        }
    }
}
