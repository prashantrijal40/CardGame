namespace CardGame
{
    /// <summary>
    /// Controls the overall game flow, rounds, logging, and win determination.
    /// </summary>
    public class Game
    {
        // ── Instance Variables ──────────────────────────────────────────
        private Player _human;
        private Player _computer;
        private int _currentRound;
        private string _logFilePath;
        private Random _rng;

        // ── Constructor ─────────────────────────────────────────────────
        public Game()
        {
            _rng         = new Random();
            _logFilePath = "game_log.txt";
            _currentRound = 1;

            // Ask for player name here (cannot reference Player until name is known)
            string playerName = AskPlayerName();
            _human    = new Player(playerName, isHuman: true);
            _computer = new Player("Computer", isHuman: false);
        }

        // ── Public Entry Point ───────────────────────────────────────────
        /// <summary>
        /// Starts and controls the full game loop across 3 rounds.
        /// </summary>
        public void Run()
        {
            DisplayBanner();
            InitialiseLogFile();
            LogAction($"Game started. Player: {_human.GetName()}");

            DealCards();

            // ── 3 rounds ────────────────────────────────────────────────
            for (_currentRound = 1; _currentRound <= 3; _currentRound++)
            {
                PlayRound(_currentRound);
            }

            DetermineWinner();
            AskToViewLog();
        }

        // ── Private Game Methods ─────────────────────────────────────────

        /// <summary>
        /// Asks the player to enter their name with validation.
        /// </summary>
        private string AskPlayerName()
        {
            string name = "";
            while (string.IsNullOrWhiteSpace(name))
            {
                Console.Write("Enter your name: ");
                name = Console.ReadLine() ?? "";
                if (string.IsNullOrWhiteSpace(name))
                    Console.WriteLine("  Name cannot be empty. Please try again.");
            }
            return name.Trim();
        }

        /// <summary>
        /// Deals two random cards (1–8) to each player.
        /// </summary>
        private void DealCards()
        {
            _human.SetCard(0, DrawCard());
            _human.SetCard(1, DrawCard());
            _computer.SetCard(0, DrawCard());
            _computer.SetCard(1, DrawCard());

            LogAction("Cards dealt to both players.");
            Console.WriteLine("\n--- Cards Dealt ---");
            _human.DisplayCards();
            _computer.DisplayCards(revealAll: false);
        }

        /// <summary>
        /// Creates a new card with a random value between 1 and 8.
        /// </summary>
        private Card DrawCard()
        {
            int value = _rng.Next(1, 9); // 1 inclusive, 9 exclusive → 1–8
            return new Card(value);
        }

        /// <summary>
        /// Plays a single round: human chooses, then computer decides.
        /// </summary>
        private void PlayRound(int round)
        {
            Console.WriteLine($"\n╔══════════════════ ROUND {round} ══════════════════╗");
            Console.WriteLine($"  {_human.GetName()}'s score: {_human.GetScore()}");
            Console.WriteLine($"  Computer's score: [hidden]");

            // Human turn
            _human.DisplayCards();
            int swapIndex = GetPlayerSwapChoice();
            if (swapIndex != -1)
            {
                Card newCard = DrawCard();
                LogAction($"Round {round}: {_human.GetName()} swapped card {swapIndex + 1} " +
                           $"({_human.GetCards()[swapIndex]}) for {newCard}.");
                SwapCard(_human, swapIndex, newCard);
                Console.WriteLine($"  You drew: {newCard}  →  New score: {_human.GetScore()}");
            }
            else
            {
                LogAction($"Round {round}: {_human.GetName()} chose to stick (score: {_human.GetScore()}).");
                Console.WriteLine("  You chose to stick.");
            }

            // Computer turn
            ComputerDecision(round);

            Console.WriteLine("╚═════════════════════════════════════════╝");
        }

        /// <summary>
        /// Handles the computer's decision: keep swapping until score is below 3.
        /// </summary>
        private void ComputerDecision(int round)
        {
            bool swapped = false;
            while (_computer.WantsToSwap())
            {
                // Computer picks the card with the higher value (or card 0 if equal)
                // to maximise score reduction
                int idx = (_computer.GetCards()[0].GetValue() >= _computer.GetCards()[1].GetValue())
                          ? 0 : 1;
                Card newCard = DrawCard();
                LogAction($"Round {round}: Computer swapped card {idx + 1} " +
                           $"({_computer.GetCards()[idx]}) for {newCard} (score was {_computer.GetScore()}).");
                SwapCard(_computer, idx, newCard);
                swapped = true;
            }

            if (!swapped)
                LogAction($"Round {round}: Computer chose to stick (score: {_computer.GetScore()}).");

            Console.WriteLine(swapped ? "  Computer swapped a card." : "  Computer chose to stick.");
        }

        /// <summary>
        /// Asks the human player which card to swap, with full validation.
        /// Returns 0 or 1 (card index), or -1 to stick.
        /// </summary>
        private int GetPlayerSwapChoice()
        {
            Console.WriteLine("\n  Would you like to swap a card?");
            Console.WriteLine("  Enter 1 (swap card 1), 2 (swap card 2), or 0 (stick): ");

            while (true)
            {
                Console.Write("  > ");
                string input = Console.ReadLine() ?? "";
                int choice = ValidateInput(input);

                if (choice == 0)  return -1;       // stick
                if (choice == 1)  return 0;         // swap card index 0
                if (choice == 2)  return 1;         // swap card index 1

                Console.WriteLine("  Invalid input. Please enter 0, 1, or 2.");
            }
        }

        /// <summary>
        /// Validates user input; returns parsed int or -99 on failure.
        /// </summary>
        private int ValidateInput(string s)
        {
            if (int.TryParse(s.Trim(), out int result))
                return result;
            return -99; // sentinel for invalid
        }

        /// <summary>
        /// Swaps the card at the given index with a new card.
        /// </summary>
        private void SwapCard(Player player, int index, Card newCard)
        {
            player.SetCard(index, newCard);
        }

        /// <summary>
        /// Determines and announces the winner after 3 rounds.
        /// </summary>
        private void DetermineWinner()
        {
            Console.WriteLine("\n╔══════════════════ FINAL RESULT ══════════════════╗");
            _human.DisplayCards();
            _computer.DisplayCards(revealAll: true);

            int humanScore    = _human.GetScore();
            int computerScore = _computer.GetScore();

            Console.WriteLine($"\n  {_human.GetName()} final score:  {humanScore}");
            Console.WriteLine($"  Computer final score: {computerScore}");

            string result;
            if (humanScore < computerScore)
            {
                result = $"{_human.GetName()} wins!";
            }
            else if (computerScore < humanScore)
            {
                result = "Computer wins!";
            }
            else
            {
                // Tiebreak: lowest combined card total wins
                int humanTotal    = _human.GetHandTotal();
                int computerTotal = _computer.GetHandTotal();

                Console.WriteLine($"\n  TIE! Tiebreak – combined card totals:");
                Console.WriteLine($"  {_human.GetName()}: {humanTotal}   Computer: {computerTotal}");

                if (humanTotal < computerTotal)
                    result = $"Tiebreak: {_human.GetName()} wins!";
                else if (computerTotal < humanTotal)
                    result = "Tiebreak: Computer wins!";
                else
                    result = "It's a perfect draw!";
            }

            Console.WriteLine($"\n  >>> {result} <<<");
            Console.WriteLine("╚════════════════════════════════════════════════╝");
            LogAction($"Game over. {result}");
        }

        // ── Logging Methods ──────────────────────────────────────────────

        /// <summary>
        /// Initialises the log file with a header.
        /// </summary>
        private void InitialiseLogFile()
        {
            try
            {
                using (StreamWriter writer = new StreamWriter(_logFilePath, append: false))
                {
                    writer.WriteLine("========================================");
                    writer.WriteLine($" GAME LOG – {DateTime.Now:dd/MM/yyyy HH:mm:ss}");
                    writer.WriteLine($" Player: {_human.GetName()}");
                    writer.WriteLine("========================================");
                }
            }
            catch (IOException ex)
            {
                Console.WriteLine($"  Warning: Could not create log file. {ex.Message}");
            }
        }

        /// <summary>
        /// Appends a timestamped action to the game log file.
        /// </summary>
        private void LogAction(string msg)
        {
            try
            {
                using (StreamWriter writer = new StreamWriter(_logFilePath, append: true))
                {
                    writer.WriteLine($"[{DateTime.Now:HH:mm:ss}] {msg}");
                }
            }
            catch (IOException ex)
            {
                Console.WriteLine($"  Warning: Could not write to log file. {ex.Message}");
            }
        }

        /// <summary>
        /// Reads and displays the game log file on request.
        /// </summary>
        private void ReadLogFile()
        {
            try
            {
                Console.WriteLine("\n─── Game Log ───────────────────────────────────");
                string[] lines = File.ReadAllLines(_logFilePath);
                foreach (string line in lines)
                    Console.WriteLine(line);
                Console.WriteLine("────────────────────────────────────────────────");
            }
            catch (IOException ex)
            {
                Console.WriteLine($"  Could not read log file. {ex.Message}");
            }
        }

        /// <summary>
        /// Asks the player if they want to review the game log.
        /// </summary>
        private void AskToViewLog()
        {
            Console.WriteLine($"\nGame log saved to: {_logFilePath}");
            Console.Write("Would you like to view the full game log? (y/n): ");
            string input = (Console.ReadLine() ?? "").Trim().ToLower();
            if (input == "y" || input == "yes")
                ReadLogFile();
        }

        // ── Display ──────────────────────────────────────────────────────

        /// <summary>
        /// Displays the game title banner.
        /// </summary>
        public void DisplayBanner()
        {
            Console.Clear();
            Console.WriteLine("╔════════════════════════════════════════════════╗");
            Console.WriteLine("║         LOWEST CARD NUMBER GAME                ║");
            Console.WriteLine("║  Cards 1–8  |  3 Rounds  |  Lowest score wins  ║");
            Console.WriteLine("╚════════════════════════════════════════════════╝");
            Console.WriteLine();
        }
    }
}
