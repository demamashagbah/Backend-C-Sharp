// List & LINQ Basics
List<int> numbers = new List<int> { 10, 20, 55, 20, 100, 40, 60 };

// Task 1: Even Filter
List<int> evens = numbers.Where(n => n % 2 == 0).ToList();

// Task 2: Remove Duplicates
List<int> unique = numbers.Distinct().ToList();

// Task 3: Max
int maxNum = numbers.Max();

// Task 4: Reverse
numbers.Reverse();

// Task 5: Count > 50
int count = numbers.Count(n => n > 50);



// Section 2: Dictionary
Dictionary<string, int> scores = new Dictionary<string, int> {
    { "Alice", 95 }, { "Bob", 45 }, { "Charlie", 85 }
};

// Task 6: Filter > 80
var highAchievers = scores.Where(s => s.Value > 80);

// Task 7: Search
string name = "Alice";
if (scores.ContainsKey(name)) Console.WriteLine(scores[name]);
else Console.WriteLine("Not found");

// Task 8 & 10: Sum & Highest
int total = scores.Values.Sum();
var topStudent = scores.OrderByDescending(s => s.Value).First();

// Section 3: LinkedList
LinkedList<string> nav = new LinkedList<string>();
nav.AddFirst("Home");
nav.AddLast("Settings");

// Task 13: Add Before/After
var node = nav.Find("Home");
nav.AddAfter(node, "Profile");

// Task 15: First and Last
Console.WriteLine($"Start: {nav.First.Value}, End: {nav.Last.Value}");

// Section 6: Thinking Tasks (Manual Logic)
int max = int.MinValue;
int secondMax = int.MinValue;

foreach (int n in numbers)
{
    if (n > max)
    {
        secondMax = max;
        max = n;
    }
    else if (n > secondMax && n != max)
    {
        secondMax = n;
    }
}

// Task 20 

 int[] ManualRemove(int[] input, int target)
{
    // 1. Count how many times the target appears to define new size
    int count = 0;
    foreach (int n in input)
        if (n == target) count++;

    // 2. Create the new result array
    int[] result = new int[input.Length - count];
    int j = 0; // The pointer for the result array

    // 3. Fill result array with non-target numbers
    for (int i = 0; i < input.Length; i++)
    {
        if (input[i] != target)
        {
            result[j] = input[i];
            j++;
        }
    }
    return result;
}

