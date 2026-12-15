// ------------------------------------------------------------------------------------------------
// Training ~ A training program for new joinees at Metamation, Batch - July 2026.
// Copyright (c) Trumpf Metamation India.
// ------------------------------------------------------------------------------------------------
// Program.cs
// A14.1: Anagrams
// Program to Find all the anagrams and sort them based on the anagrams count from the words in the
// word list
// Logic:
// 1. Read the words from the word list file.
// 2. Group the words by their sorted character sequence to find anagrams.
// 3. Allows only Anagram list contains more than 1 element, grouping the anagrams by their count
// and ordering them in descending order.
// 4. Converting the group to dictionary with key as count and value as list of anagrams.
// 5. Printing the anagrams with their count.
// ------------------------------------------------------------------------------------------------

using System.Reflection;

namespace Anagram;

#region class Program -----------------------------------------------------------------------------
class Program {
   static void Main () {
      var anagrams = LoadStrings ("words.txt")
         .GroupBy (w => new string ([.. w.ToLower ().OrderBy (c => c)]))
         .Where (g => g.Count () > 1).GroupBy (g => g.Count ()).OrderByDescending (g => g.Key)
         .ToDictionary (g => g.Key, g => g.Select (x => x.ToList ()).ToList ());
      foreach (var (count, groups) in anagrams)
         foreach (var g in groups)
            Console.WriteLine ($"{count}.  {string.Join (", ", g)}");
   }
   #region Implementation -------------------------------------------
   static string[] LoadStrings (string file) {
      using var stream = Assembly.GetExecutingAssembly ().
         GetManifestResourceStream ($"Anagram.Data.{file}") ??
         throw new FileNotFoundException ($"Embedded resource 'Anagram.Data.{file}' not found.");
      using var reader = new StreamReader (stream);
      return reader.ReadToEnd ()
         .Split ('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
   }
   #endregion
}
#endregion
