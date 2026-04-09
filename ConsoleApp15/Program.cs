using System;
using System.Collections.Generic;
using System.Linq;

class Program
{
    static void Main()
    {
        #region Exercise 1: Student Grade Manager
        List<int> grades = new List<int> { 85, 92, 78, 95, 88, 70, 100, 65 };

        // Print the collection
        Console.WriteLine("Grades: " + string.Join(", ", grades));

        // Count, first and last
        Console.WriteLine($"Count: {grades.Count}, First: {grades.First()}, Last: {grades.Last()}");

        // Sort ascending and print
        grades.Sort();
        Console.WriteLine("Sorted Grades: " + string.Join(", ", grades));

        // First grade above 90
        int firstAbove90 = grades.FirstOrDefault(g => g > 90);
        Console.WriteLine($"First grade above 90: {firstAbove90}");

        // All grades below 75
        var failing = grades.Where(g => g < 75).ToList();
        Console.WriteLine("Failing grades: " + string.Join(", ", failing));

        // Remove failing grades
        grades.RemoveAll(g => g < 75);
        Console.WriteLine("Grades after removing failing: " + string.Join(", ", grades));

        // Check if any grade equals 100
        Console.WriteLine("Any grade equals 100? " + grades.Contains(100));

        // Create List<string> with "Grade: X"
        List<string> gradeStrings = grades.Select(g => $"Grade: {g}").ToList();
        Console.WriteLine("Grade Strings: " + string.Join(", ", gradeStrings));
        #endregion

        #region Exercise 2: Leaderboard
        SortedDictionary<int, string> leaderboard = new SortedDictionary<int, string>();
        leaderboard.Add(500, "Ahmed");
        leaderboard.Add(200, "Sara");
        leaderboard.Add(800, "Ali");
        leaderboard.Add(350, "Mona");

        // Print all entries
        foreach (var kvp in leaderboard)
        {
            Console.WriteLine($"{kvp.Key} = {kvp.Value}");
        }

        // First key and value
        Console.WriteLine($"First Key: {leaderboard.First().Key}, First Value: {leaderboard.First().Value}");

        // Check if score 500 exists
        Console.WriteLine("Contains score 500? " + leaderboard.ContainsKey(500));

        // Safely get player with score 999
        if (leaderboard.TryGetValue(999, out string player))
            Console.WriteLine($"Player with 999: {player}");
        else
            Console.WriteLine("No player with score 999");

        // Remove score 200 and print updated list
        leaderboard.Remove(200);
        Console.WriteLine("Updated leaderboard:");
        foreach (var kvp in leaderboard)
        {
            Console.WriteLine($"{kvp.Key} = {kvp.Value}");
        }
        #endregion

        #region Exercise 3: Phone Book
        Dictionary<string, string> phoneBook = new Dictionary<string, string>()
        {
            {"Ahmed", "01011111111"},
            {"Sara", "01022222222"},
            {"Ali", "01033333333"},
            {"Mona", "01044444444"}
        };

        // Add a new contact
        phoneBook["Khaled"] = "01055555555";

        // Try adding duplicate using Add
        try
        {
            phoneBook.Add("Ahmed", "01099999999");
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }

        // Try adding duplicate using TryAdd
        bool added = phoneBook.TryAdd("Sara", "01088888888");
        Console.WriteLine("TryAdd succeeded? " + added);

        // Search for a contact that doesn't exist
        if (!phoneBook.ContainsKey("Youssef"))
            Console.WriteLine("Youssef not found");

        // Get contact with fallback
        string number = phoneBook.GetValueOrDefault("Youssef", "Not Found");
        Console.WriteLine($"Youssef: {number}");

        // Print all keys and all values
        Console.WriteLine("Keys: " + string.Join(", ", phoneBook.Keys));
        Console.WriteLine("Values: " + string.Join(", ", phoneBook.Values));
        #endregion

        #region Exercise 4: Unique Email Validator
        HashSet<string> emails = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "ahmed@test.com",
            "AHMED@test.com",
            "sara@test.com",
            "Sara@Test.Com"
        };

        // Count and explanation
        Console.WriteLine("Unique email count: " + emails.Count);
        // Explanation: emails are case-insensitive, duplicates ignored

        // Set operations
        HashSet<int> setA = new HashSet<int> { 1, 2, 3, 4, 5 };
        HashSet<int> setB = new HashSet<int> { 4, 5, 6, 7, 8 };

        var union = new HashSet<int>(setA);
        union.UnionWith(setB);
        Console.WriteLine("Union: " + string.Join(", ", union));

        var intersect = new HashSet<int>(setA);
        intersect.IntersectWith(setB);
        Console.WriteLine("Intersection: " + string.Join(", ", intersect));

        var except = new HashSet<int>(setA);
        except.ExceptWith(setB);
        Console.WriteLine("Except: " + string.Join(", ", except));

        Console.WriteLine("{1,2} is subset of A? " + new HashSet<int> { 1, 2 }.IsSubsetOf(setA));
        #endregion

        #region Exercise 5: Print Queue Simulator
        Queue<string> printerQueue = new Queue<string>();
        printerQueue.Enqueue("Report.pdf");
        printerQueue.Enqueue("Invoice.pdf");
        printerQueue.Enqueue("Letter.docx");
        printerQueue.Enqueue("Resume.pdf");
        printerQueue.Enqueue("Photo.jpg");

        // Print queue contents and count
        Console.WriteLine("Queue: " + string.Join(", ", printerQueue));
        Console.WriteLine("Queue Count: " + printerQueue.Count);

        // Peek
        Console.WriteLine("Next document: " + printerQueue.Peek());

        // Process queue
        while (printerQueue.Count > 0)
        {
            string doc = printerQueue.Dequeue();
            Console.WriteLine($"Printing: {doc}");
        }

        // TryDequeue on empty queue
        if (printerQueue.TryDequeue(out string emptyDoc))
            Console.WriteLine("Printing: " + emptyDoc);
        else
            Console.WriteLine("Queue is empty, nothing to dequeue");
        #endregion

        #region Exercise 6: Browser History (Undo)
        Stack<string> history = new Stack<string>();
        history.Push("google.com");
        history.Push("github.com");
        history.Push("stackoverflow.com");
        history.Push("youtube.com");
        history.Push("claude.ai");

        // Peek current page
        Console.WriteLine("Current page: " + history.Peek());

        // Back 3 times
        for (int i = 0; i < 3; i++)
        {
            string leftPage = history.Pop();
            Console.WriteLine("Leaving page: " + leftPage);
        }

        // Current page after going back
        Console.WriteLine("Current page now: " + history.Peek());

        // TryPop on empty stack
        while (history.Count > 0)
        {
            history.Pop();
        }
        if (history.TryPop(out string poppedPage))
            Console.WriteLine("Popped: " + poppedPage);
        else
            Console.WriteLine("Stack is empty, cannot pop");
        #endregion
    }
}
