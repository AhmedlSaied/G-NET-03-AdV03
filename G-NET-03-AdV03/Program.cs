using System;
using System.Collections.Generic;
using System.Linq;

namespace CollectionsAssignment

{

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
}
