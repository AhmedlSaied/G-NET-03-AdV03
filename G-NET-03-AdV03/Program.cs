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
    }
}