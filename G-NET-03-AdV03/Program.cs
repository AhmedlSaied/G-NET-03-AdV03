using System;
using System.Collections.Generic;
using System.Linq;

namespace CollectionsAssignment

{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Exercise 01 Execution
            Console.WriteLine("================ EXERCISE 1: Student Grade Manager ================");
            RunExercise01();
            #endregion

            #region Exercise 02 Execution
            Console.WriteLine("\n================ EXERCISE 2: Leaderboard ================");
            RunExercise02();
            #endregion

            #region Exercise 03 Execution
            Console.WriteLine("\n================ EXERCISE 3: Phone Book ================");
            RunExercise03();
            #endregion

            #region Exercise 04 Execution
            Console.WriteLine("\n================ EXERCISE 4: Unique Email Validator ================");
            RunExercise04();
            #endregion

            #region Exercise 05 Execution
            Console.WriteLine("\n================ EXERCISE 5: Print Queue Simulator ================");
            RunExercise05();
            #endregion

            #region Exercise 06 Execution
            Console.WriteLine("\n================ EXERCISE 6: Browser History (Undo) ================");
            RunExercise06();
            #endregion
        }

        #region Exercise 01: Student Grade Manager
        private static void RunExercise01()
        {
            List<int> grades = new List<int> { 85, 92, 78, 95, 88, 70, 100, 65 };

            // Print collection, Count, first and last grade
            Console.WriteLine($"Grades: {string.Join(", ", grades)}");
            Console.WriteLine($"Count: {grades.Count}");
            Console.WriteLine($"First Grade: {grades.First()}");
            Console.WriteLine($"Last Grade: {grades.Last()}");

            // Sort grades ascending, then print
            grades.Sort();
            Console.WriteLine($"Sorted Grades (Ascending): {string.Join(", ", grades)}");

            // Get first grade above 90
            int firstAbove90 = grades.First(g => g > 90);
            Console.WriteLine($"First grade above 90: {firstAbove90}");

            // Get all grades below 75 (failing grades)
            List<int> failingGrades = grades.Where(g => g < 75).ToList();
            Console.WriteLine($"Failing grades (below 75): {string.Join(", ", failingGrades)}");

            // Remove all failing grades (below 75)
            grades.RemoveAll(g => g < 75);
            Console.WriteLine($"Grades after removing failing: {string.Join(", ", grades)}");

            // Check if any grade equals 100
            bool hasPerfectScore = grades.Contains(100);
            Console.WriteLine($"Contains a grade of 100: {hasPerfectScore}");

            // Create List<string> where each grade becomes "Grade: X"
            List<string> formattedGrades = grades.Select(g => $"Grade: {g}").ToList();
            Console.WriteLine($"Formatted Grades: {string.Join(", ", formattedGrades)}");
        }
        #endregion
        #region Exercise 02: Leaderboard
        private static void RunExercise02()
        {
            // SortedList automatically sorts keys upon insertion.
            SortedList<int, string> leaderboard = new SortedList<int, string>
            {
                { 500, "Ahmed" },
                { 200, "Sara" },
                { 800, "Ali" },
                { 350, "Mona" }
            };

            // Print all entries (sorted by score automatically)
            Console.WriteLine("Leaderboard entries:");
            foreach (KeyValuePair<int, string> entry in leaderboard)
            {
                Console.WriteLine($"Score: {entry.Key} -> Player: {entry.Value}");
            }

            // Access first key and first value
            int firstKey = leaderboard.Keys[0];
            string firstValue = leaderboard.Values[0];
            Console.WriteLine($"First Key: {firstKey}, First Value: {firstValue}");

            // Check if score 500 exists
            bool contains500 = leaderboard.ContainsKey(500);
            Console.WriteLine($"Score 500 exists: {contains500}");

            // Safely get player with score 999
            if (leaderboard.TryGetValue(999, out string player999))
            {
                Console.WriteLine($"Player with score 999: {player999}");
            }
            else
            {
                Console.WriteLine("Player with score 999 not found.");
            }

            // Remove player with score 200 and print updated list
            leaderboard.Remove(200);
            Console.WriteLine("Updated leaderboard after removing score 200:");
            foreach (KeyValuePair<int, string> entry in leaderboard)
            {
                Console.WriteLine($"Score: {entry.Key} -> Player: {entry.Value}");
            }
        }
        #endregion
        #region Exercise 03: Phone Book
        private static void RunExercise03()
        {
            Dictionary<string, string> phoneBook = new Dictionary<string, string>
            {
                { "Ahmed", "01012345678" },
                { "Sara", "01123456789" },
                { "Ali", "01234567890" },
                { "Mona", "01545678901" }
            };

            // Add or update using [] indexer
            phoneBook["Omar"] = "01000000000";

            // Try adding duplicate using .Add() - catch exception
            try
            {
                phoneBook.Add("Ahmed", "01099999999");
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"[Exception Caught] .Add() failed: {ex.Message}");
            }

            // Try adding duplicate using .TryAdd()
            bool isAdded = phoneBook.TryAdd("Ahmed", "01099999999");
            Console.WriteLine($".TryAdd() result for duplicate 'Ahmed': {isAdded}");

            // Search for contact that doesn't exist
            bool containsKareem = phoneBook.ContainsKey("Kareem");
            Console.WriteLine($"Contact 'Kareem' exists: {containsKareem}");

            // Get contact with fallback of "Not Found"
            string contactNumber = phoneBook.GetValueOrDefault("Kareem", "Not Found");
            Console.WriteLine($"Contact lookup for 'Kareem': {contactNumber}");

            // Print all Keys on one line, then all Values on another
            Console.WriteLine($"Keys: {string.Join(", ", phoneBook.Keys)}");
            Console.WriteLine($"Values: {string.Join(", ", phoneBook.Values)}");
        }
        #endregion
        #region Exercise 04: Unique Email Validator
        private static void RunExercise04()
        {
            // HashSet using case-insensitive string comparer
            HashSet<string> emails = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
            {
                "ahmed@test.com",
                "AHMED@test.com",
                "sara@test.com",
                "Sara@Test.Com"
            };

            // Print Count & Explanation
            Console.WriteLine($"Stored Emails Count: {emails.Count}");
            Console.WriteLine("Explanation: StringComparer.OrdinalIgnoreCase treats string values that differ only by character casing as equal. Duplicate entries like 'AHMED@test.com' and 'Sara@Test.Com' are ignored by the HashSet.");

            // Set Operations
            HashSet<int> setA = new HashSet<int> { 1, 2, 3, 4, 5 };
            HashSet<int> setB = new HashSet<int> { 4, 5, 6, 7, 8 };

            // UnionWith
            HashSet<int> unionSet = new HashSet<int>(setA);
            unionSet.UnionWith(setB);
            Console.WriteLine($"UnionWith: {string.Join(", ", unionSet)}");

            // IntersectWith
            HashSet<int> intersectSet = new HashSet<int>(setA);
            intersectSet.IntersectWith(setB);
            Console.WriteLine($"IntersectWith: {string.Join(", ", intersectSet)}");

            // ExceptWith
            HashSet<int> exceptSet = new HashSet<int>(setA);
            exceptSet.ExceptWith(setB);
            Console.WriteLine($"ExceptWith (Set A - Set B): {string.Join(", ", exceptSet)}");

            // IsSubsetOf check
            HashSet<int> subSet = new HashSet<int> { 1, 2 };
            bool isSubset = subSet.IsSubsetOf(setA);
            Console.WriteLine($"{{1, 2}} is subset of Set A: {isSubset}");
        }
        #endregion
        #region Exercise 05: Print Queue Simulator
        private static void RunExercise05()
        {
            Queue<string> printQueue = new Queue<string>();

            printQueue.Enqueue("Report.pdf");
            printQueue.Enqueue("Invoice.pdf");
            printQueue.Enqueue("Letter.docx");
            printQueue.Enqueue("Resume.pdf");
            printQueue.Enqueue("Photo.jpg");

            // Print queue contents and Count
            Console.WriteLine($"Queue Contents: {string.Join(", ", printQueue)}");
            Console.WriteLine($"Queue Count: {printQueue.Count}");

            // Peek at next item without removing
            string nextDoc = printQueue.Peek();
            Console.WriteLine($"Next document in queue (Peek): {nextDoc}");

            // Process queue using Dequeue
            while (printQueue.Count > 0)
            {
                string document = printQueue.Dequeue();
                Console.WriteLine($"Printing: {document}");
            }

            // TryDequeue on an empty queue
            bool result = printQueue.TryDequeue(out string dequeuedDoc);
            Console.WriteLine($"TryDequeue on empty queue returned: {result}, output: '{dequeuedDoc}'");
            Console.WriteLine("Explanation: TryDequeue prevents throwing an InvalidOperationException on empty collections and safely returns false.");
        }
        #endregion
        #region Exercise 06: Browser History (Undo)
        private static void RunExercise06()
        {
            Stack<string> history = new Stack<string>();

            history.Push("google.com");
            history.Push("github.com");
            history.Push("stackoverflow.com");
            history.Push("youtube.com");
            history.Push("claude.ai");

            // Peek current page
            Console.WriteLine($"Current Page (Peek): {history.Peek()}");

            // Pop 3 times
            for (int i = 0; i < 3; i++)
            {
                string poppedPage = history.Pop();
                Console.WriteLine($"Left page: {poppedPage}");
            }

            // Current page after going back
            Console.WriteLine($"Current Page after going back: {history.Peek()}");

            // Empty the stack to demonstrate TryPop
            history.Clear();

            // TryPop on empty stack
            bool result = history.TryPop(out string poppedResult);
            Console.WriteLine($"TryPop on empty stack returned: {result}, output: '{poppedResult}'");
            Console.WriteLine("Explanation: TryPop prevents throwing an InvalidOperationException when popped against an empty stack and safely returns false.");
        }
        #endregion

    }
}
