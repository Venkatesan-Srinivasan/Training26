// ------------------------------------------------------------------------------------------------
// Training ~ A training program for new joinees at Metamation, Batch - July 2026.
// Copyright (c) Trumpf Metamation India.
// ------------------------------------------------------------------------------------------------
// WordleGame.cs
// A12: Wordle
// Program to  implement the Wordle game
// There is a secret 5 - letter word you have to guess.
// You type in your guess, and different letters in your guess are colored blue, green or gray:
//    - Dark Gray: the given letter is not in the secret word
//    - Blue: the letter is found in the word, but not in this position
//    - Green: The letter is found in the word, and is in the correct position
// Logic:
// Contains the WordleGame class, which handles all the console output for the Wordle game.
//    - Draws the 6 x 5 board: submitted guesses, the guess being typed, and the empty rows
//    - Colors each submitted letter: Green (correct position), Blue (wrong position),
//      Dark Gray (not in the word)
//    - Shows the A-Z keypad, colored with the best result found so far for each letter
//    - Prints centered status messages
// ------------------------------------------------------------------------------------------------

using System.Text;
using System.Reflection;

namespace Wordle;

#region class WordleGame --------------------------------------------------------------------------
/// <summary>The class contains all the method required for displaying the board</summary>
public class WordleGame {
   #region Methods --------------------------------------------------
   // Constructor: tolerate a lowercase forced secret (typed keys are always uppercase)
   public WordleGame (string? secretWord = null) =>
   mSecret = secretWord?.ToUpper () ?? GetSecretWord ();
   public bool GameOver { get; private set; }
   public bool Won { get; private set; }
   public string Message { get; private set; } = "";
   public string Input => TrimmedStrings (mKeys);
   public int GuessCount => mList.Count;

   // Method to display each elements present in the wordle game board
   public void DisplayBoard (string? file = null) {
      if (file != null) { SaveBoard (file); return; }
      int chCount = mKeys.Length / 2;
      for (int i = 0, count = 5; i < 6; i++) {
         string circle = "◌ ", dot = "· ", print = "";
         if (i < mCurrentLine) { Validation (TrimmedStrings (mList[i]), mSecret); continue; }
         print += (i == mCurrentLine && chCount <= 5) ?
            mKeys + ((chCount < 5) ? circle : "") + PrintSymbols (dot, count - chCount - 1)
            : PrintSymbols (dot, count);
         PrintCentered (print);
      }
      DisplayKeypad ();
   }

   // Runs the game loop until the game is over
   public void Run () {
      Console.OutputEncoding = Encoding.UTF8;
      Console.CursorVisible = false;
      Console.Clear ();
      Redraw ();
      while (!GameOver) {
         UpdateGameState (Console.ReadKey (true).Key);
         Redraw ();
      }
      Console.CursorVisible = true;
   }

   // Updates the state of the game
   public void UpdateGameState (ConsoleKey option) {
      if (GameOver) return;
      Message = "";
      switch (option) {
         case >= ConsoleKey.A and <= ConsoleKey.Z:
            mKeys += (char)option + " ";
            if (mKeys.Length > 10) {
               mKeys = mKeys[..^2];
               Message = "Word is greater than 5 letter, enter backspace to continue";
            }
            break;
         case ConsoleKey.Backspace when mKeys.Length != 0:
            mKeys = mKeys[..^2];
            break;
         case ConsoleKey.Enter when mKeys.Length == 10:
            string word = TrimmedStrings (mKeys);
            if (mList.Contains (mKeys)) { Message = "Word already guessed"; break; }
            if (!WordPresence (word)) { Message = $"{word} is not a word"; break; }
            mList.Add (mKeys);
            mCurrentLine++;
            mKeys = "";
            if (word == mSecret) {
               Won = GameOver = true;
               Message = $"You found the word in {mList.Count} tries";
            } else if (mList.Count == 6) {
               GameOver = true;
               Message = $"Sorry. The word was {mSecret}";
            }
            break;
      }
   }
   #endregion

   #region Implementation -------------------------------------------
   // Wraps a letter with markers for its color: {A} green, [A] blue, (A) dark gray, plain for others
   static string Annotate (char ch, ConsoleColor color) => color switch {
      ConsoleColor.Green => $"{{{ch}}}",
      ConsoleColor.Blue => $"[{ch}]",
      ConsoleColor.DarkGray => $"({ch})",
      _ => $" {ch} "
   };

   // Prints the alphabets in the keypad with default color gray
   void DisplayKeypad () {
      PrintCentered ("───────────────────────────");
      for (int i = 0; i < 26; i++) {
         char letter = (char)('A' + i);
         if (i % 7 == 0) {
            if (i > 0) Console.WriteLine ();
            Console.SetCursorPosition ((Console.WindowWidth - 25) / 2, Console.CursorTop);
         }
         Console.ForegroundColor = mKeyPad.GetValueOrDefault (letter, ConsoleColor.Gray);
         Console.Write (letter + "   ");
      }
      Console.ResetColor ();
      Console.WriteLine ();
      PrintCentered ("───────────────────────────");
   }

   // Determines the color to be character between the guess and secret word.
   ConsoleColor[] GetColors (string guess, string secret) {
      var colors = new ConsoleColor[guess.Length];
      var remaining = new Dictionary<char, ConsoleColor> ();
      // Sets colors to green to the index that matches guess to secret, else the colors remains default(black).
      // If not, sets color(values) as dark blue of remaining secret characters(key).
      for (int i = 0; i < guess.Length; i++) {
         if (guess[i] == secret[i]) colors[i] = ConsoleColor.Green;
         else remaining[secret[i]] = remaining.GetValueOrDefault (secret[i]) + 1;
      }
      // If colors contains green: skip, if remaining secret letter(key) in dictionary contains guess letter,
      // sets those guess letter in colors to blue and remove those guess letter(key) from the dictionary,
      // If not sets left-out letter in colors to dark gray.
      for (int i = 0; i < guess.Length; i++) {
         if (colors[i] == ConsoleColor.Green) continue;
         if (remaining.GetValueOrDefault (guess[i]) > 0) {
            colors[i] = ConsoleColor.Blue;
            remaining[guess[i]]--;
         } else colors[i] = ConsoleColor.DarkGray;
      }
      // Sets letter(keys) of keyPad to color(value) in respective index in colors,
      // A check to keyPad if it is already green, it doesn't change to blue.
      for (int i = 0; i < guess.Length; i++)
         if (colors[i] == ConsoleColor.Green || !mKeyPad.TryGetValue (guess[i], out var value)
            || (colors[i] == ConsoleColor.Blue && value != ConsoleColor.Green))
            mKeyPad[guess[i]] = colors[i];
      return colors;
   }

   // Get a random word(secret word) in puzzles.
   string GetSecretWord () {
      string[] words = LoadStrings ("puzzle-5.txt");
      int rd = new Random ().Next (0, words.Length);
      return words[rd];
   }

   // Makes the executable very robust, independent on hard-coded location
   string[] LoadStrings (string file) {
      using var stream = Assembly.GetExecutingAssembly ().GetManifestResourceStream ($"Wordle.Data.{file}") ??
         throw new FileNotFoundException ($"Embedded resource 'Wordle.Data.{file}' not found.");
      using var reader = new StreamReader (stream);
      return reader.ReadToEnd ().Split ('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
   }

   // Print methods to print those words at center width of the console window
   void PrintCentered (string text) {
      int width = Console.WindowWidth - 1;
      int left = Math.Max (0, (Console.WindowWidth - text.Length) / 2);
      Console.SetCursorPosition (0, Console.CursorTop);
      Console.WriteLine ((new string (' ', left) + text).PadRight (width));
   }

   // Returns the number of given symbol as string
   string PrintSymbols (string str, int count) {
      string strOut = "";
      for (int i = 0; i < count; i++) strOut += str;
      return strOut;
   }

   // Draws the board setting cursor position at start
   void Redraw () {
      Console.SetCursorPosition (0, 0);
      DisplayBoard ();
      PrintCentered (Message);
   }

   // Writes the board and keypad as annotated text to the given file, used for testing
   public void SaveBoard (string file) {
      var lines = new List<string> ();
      string typed = TrimmedStrings (mKeys);
      for (int i = 0; i < 6; i++) {
         string line = "";
         if (i < mCurrentLine) {
            string g = TrimmedStrings (mList[i]);
            var colors = GetColors (g, mSecret);
            for (int j = 0; j < 5; j++) line += Annotate (g[j], colors[j]);
         } else {
            bool cursorRow = i == mCurrentLine && !GameOver;
            for (int j = 0; j < 5; j++) {
               char ch = !cursorRow ? '.' : j < typed.Length ? typed[j] : j == typed.Length ? '*' : '.';
               line += Annotate (ch, ConsoleColor.White);
            }
         }
         lines.Add (line.TrimEnd ());
      }
      // Writes the alphabets of the keypad in file
      for (int i = 0; i < 26; i += 7) {
         string line = "";
         for (int j = i; j < Math.Min (i + 7, 26); j++) {
            char letter = (char)('A' + j);
            line += Annotate (letter, mKeyPad.GetValueOrDefault (letter, ConsoleColor.Gray));
         }
         lines.Add (line.TrimEnd ());
      }
      File.WriteAllText (file, string.Join ("\n", lines) + "\n");
   }

   // User typed words is stored with spaces between each letter. Method to remove those spaces.
   string TrimmedStrings (string str) {
      string trimStr = "";
      foreach (var ch in str) if (char.IsLetter (ch)) trimStr += ch;
      return trimStr;
   }

   // Compares each letter in guess and secret and displays in console with appropriate color
   void Validation (string guess, string secret) {
      int left = (Console.WindowWidth - guess.Length * 2) / 2;
      Console.SetCursorPosition (left, Console.CursorTop);
      var colors = GetColors (guess, secret);
      for (int i = 0; i < guess.Length; i++) WriteColored (guess[i], colors[i]);
      Console.WriteLine ();
   }

   // Checks the user typed word is present in the dictionary
   bool WordPresence (string str) =>
      LoadStrings ("dict-5.txt").Any (line => line.Contains (str));

   // Sets the color for each character to display in the console.
   void WriteColored (char ch, ConsoleColor color) {
      Console.ResetColor ();
      Console.ForegroundColor = color;
      Console.Write (ch + " ");
      Console.ResetColor ();
   }
   #endregion

   #region Private --------------------------------------------------
   Dictionary<char, ConsoleColor> mKeyPad = [];
   List<string> mList = [];
   string mKeys = "";
   int mCurrentLine = 0;
   readonly string mSecret;
   #endregion
}
#endregion

#region class Program -----------------------------------------------------------------------------
class Program {
   static void Main () => new WordleGame ().Run ();
}
#endregion