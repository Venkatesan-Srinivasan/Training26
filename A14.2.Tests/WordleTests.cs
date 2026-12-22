// ------------------------------------------------------------------------------------------------
// Training ~ A training program for new joinees at Metamation, Batch - July 2026.
// Copyright (c) Trumpf Metamation India.
// ------------------------------------------------------------------------------------------------
// WordleTests.cs
// A14.2: WordleTests
// Program to write test routines (using MSTest) to test this code
// Correct behavior when various keystrokes are sent
// Correct coloring of the guessed words, the ‘keyboard’ at the bottom etc.
// Correct handling of a correct guess (success) or 6 tries without a correct guess (failure)
// ------------------------------------------------------------------------------------------------

using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

namespace WordleTests;

[TestClass]
public class WordleTests {
   [TestMethod]
   public void WinInOneTry () {
      var wg = Play ("WATER", "REFERENCE-1", "WATER", "BRING");
      Assert.IsTrue (wg.Won);
      Assert.AreEqual ("You found the word in 1 tries", wg.Message);
   }

   [TestMethod]
   public void WinInSixTry () {
      var wg = Play ("MOUSE", "REFERENCE-2",
                     "WATER", "BRING", "CHILD", "PLANT", "HOUSE", "MOUSE");
      Assert.IsTrue (wg.Won);
      Assert.IsTrue (wg.GameOver);
      Assert.AreEqual ("You found the word in 6 tries", wg.Message);

   }

   [TestMethod]
   public void LoseInSixTry () {
      var wg = Play ("FORCE", "REFERENCE-3",
                     "RAINY", "BRAIN", "CREAM", "DIRTY", "FIRST", "FORTH");
      Assert.IsFalse (wg.Won);
      Assert.IsTrue (wg.GameOver);
      Assert.AreEqual ("Sorry. The word was FORCE", wg.Message);
   }

   [TestMethod]
   public void InvalidWord () {
      var wg = Play ("WATER", "REFERENCE-4", "ABCDE");
      Assert.AreEqual ("ABCDE is not a word", wg.Message);
      Assert.AreEqual (0, wg.GuessCount);
   }

   [TestMethod]
   public void KeyStrokes () {
      var wg = Play ("DAIRY", "REFERENCE-6", "<ABCDEF<<");
      Assert.AreEqual ("ABC", wg.Input);
   }

   [TestMethod]
   public void RepeatedGuess () {
      var wg = Play ("MOUSE", "REFERENCE-5", "WATER", "WATER");
      Assert.IsFalse (wg.Won);
      Assert.AreEqual ("Word already guessed", wg.Message);
      Assert.AreEqual (1, wg.GuessCount);
   }

   // Copies the embedded reference file to Temp and returns its path
   static string ExtractReference (string name, [CallerFilePath] string source = "") =>
   Path.Combine (Path.GetDirectoryName (source)!, "Reference", $"{name}.txt");

   static WordleGame Play (string secret, string name, params string[] guesses) {
      string actual = Path.Combine (AppContext.BaseDirectory, $"{name}-OUTPUT.txt");
      string expected = ExtractReference (name);
      var wg = new WordleGame (secret);
      foreach (var guess in guesses) Type (wg, guess);
      wg.SaveBoard (actual);
      File.AppendAllText (actual, "\n" + wg.Message + "\n");
      Assert.IsTrue (CheckTextFilesEqual (expected, actual), name);
      return wg;
   }

   static void Type (WordleGame wg, string keys) {
      foreach (char ch in keys.ToUpper ())
         wg.UpdateGameState (ch == '<' ? ConsoleKey.Backspace : (ConsoleKey)ch);
      wg.UpdateGameState (ConsoleKey.Enter);
   }

   [ExcludeFromCodeCoverage]
   static bool CheckTextFilesEqual (string expected, string actual) {
      if (File.Exists (expected) && File.Exists (actual) && Normalize (expected) == Normalize (actual))
         return true;
      Process.Start ("C:\\Program Files\\WinMerge\\WinMergeU.exe", $"\"{expected}\" \"{actual}\"")?.WaitForExit ();
      return false;
   }

   // Ignore line-ending and trailing-whitespace differences
   static string Normalize (string file) => File.ReadAllText (file).Replace ("\r\n", "\n").TrimEnd ();

   const string WinMerge = @"C:\Program Files\WinMerge\WinMergeU.exe";
}
