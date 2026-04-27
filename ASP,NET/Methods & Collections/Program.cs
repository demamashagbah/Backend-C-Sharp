// Task 1 Method 
using System.Globalization;
using System.Linq;
using System.Reflection.Metadata;
double CalculateAverage(int num1 , int num2 , int num3)
{
    return (num1 + num2 + num3) / 3.0;
}

// task 2 List 

List<string> studentName = new List<string>();
studentName.Add("Hala");
studentName.Add("Dema");
studentName.Add("Osama");
studentName.Add("Yazan");
studentName.Add("Ahmad");

foreach (string name in studentName)
{
    Console.WriteLine(name);
}
studentName.Remove("Osama");

// task 3 Dictionary
 Dictionary<int , string> users = new Dictionary<int, string>();
users.Add(1, "Hala");
users.Add(2, "Dema");
users.Add(3, "Osama");
// option 1
foreach ( KeyValuePair <int , string>  user in users)
{
   Console.WriteLine(user);
}
// option 2 
foreach (var user in users)
{
    Console.WriteLine(user);
}
// option 3 
foreach (var user in users)
{
    Console.WriteLine($"Key: {user.Key} , Value: {user.Value}");
}

// task 4 linq 
int[] numbers = { 5, 10, 15, 20, 25, 30 };
string[] names = { "Ahmad", "Ali", "Sara", "Mona", "Omar" };

// 1. filter numbers greater than 15
int[] numbersGreaterThan15 = numbers.Where(n => n > 15).ToArray();
foreach (int n in numbersGreaterThan15)
{
    Console.WriteLine(n);
}

// 2. even numbers
int [] evenNumbers = numbers.Where(n => n % 2 == 0).ToArray();
foreach(int n in evenNumbers)
{
    Console.WriteLine(n);
}

// 3 Sorting numbers in ascending and descending order
int[] ascendingOrder = numbers.OrderBy(n => n).ToArray();
int[] descendingOrder = numbers.OrderByDescending(n => n).ToArray();

foreach (int n in ascendingOrder)
{
    Console.WriteLine(n);
}
foreach (var item in descendingOrder)
{
    Console.WriteLine(item);
}

// 4. names that start with A
string[] namesStartWithA = names.Where(n => n.StartsWith("A")).ToArray();
foreach (string name in namesStartWithA)
{
    Console.WriteLine(name);
}

// 5. First value 
Console.WriteLine(numbers.FirstOrDefault(n => n > 10));

// Bonus Challenge 
int[] squer = numbers.Select(n => n * n).ToArray();
foreach(var item in squer)
{
    Console.WriteLine(item);
}

// Task 5 Methods
// 1. methode without parameters
void Greet()
{
    Console.WriteLine("Hello, welcome to C# programming!");
}
// 2. method with parameters
void GreetUser(string name)
{
    Console.WriteLine($"Hello, {name}! Welcome to C# programming!");
}

//3. methode with defualt parameters
void UserWithDefault(int age = 20)
{
    Console.WriteLine($"The Age is , {age}");
}

//4. sum of two numbers
int sum(int num1 , int num2)
{
    return num1 + num2;
}

//5.method
string[] Names(string[] names)
{
    return names;
}
string[] nameList = { "hala", "dema", "safa" };
Names(nameList);

foreach (string name in nameList)
{
    Console.WriteLine(name);
}

