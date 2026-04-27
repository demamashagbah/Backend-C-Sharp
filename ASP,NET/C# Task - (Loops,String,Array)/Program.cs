// Loops
// /task 1 
for (int i = 1; i <= 5; i++)
{
    if (i % 2 == 0)
    {
        for (int j = i; j >= 1; j--)
        {
            Console.Write(" " + j);
        }
    }
    else
    {
        for (int j = 1; j <= i; j++)
        {
            Console.Write(" " + j);
        }
    }
   
    Console.WriteLine("");
}   

// Task 2 

for (int i = 1; i <= 5; i++)
{
    for ( int x = 1; x <= i; x++)
    {
        Console.Write("" + x);
    }
    Console.Write("\t" );
    for (int j = i; j >= 1; j--)
    {
        Console.Write("" +j);
    }
    Console.WriteLine("");
}

// Task3
for (int i = 1; i <= 5; i++)
{
    for (int j = 1; j <= i; j++)
    {
        Console.Write("\t " + j);
    }
    Console.WriteLine("");
}
// Task 4 
void skipNumbersPattern (int n)
{
   for (int i=1; i <= n; i++)
   {
    for (int j = 1; j <= (2 * i) - 1; j+= 2)
    {
      Console.Write(" " + j);

     }
    Console.WriteLine("");
    }
}
skipNumbersPattern(4);

// Task 5 
Console.WriteLine("Task 5: Row Sum Pattern");
void rowSumPattern(int n)
{
    int sum = 1;
    for (int i = 1; i <= n; i++)
    {
        for(int j = 1; j <= i; j++)
        {
            Console.Write(" "+ sum);
        }
        Console.WriteLine("");
        sum *= 2;
    }
}
rowSumPattern(4);

//Task 6 
Console.WriteLine("Task 6: Alternating Direction Triangle");
void alternatingDirectionTriangle(int n)
{
    for (int i = 1; i <= n; i++)
    {
        if (i % 2 != 0)
        {
            for (int j = 1; j <= i; j++)
            {
                Console.Write(" " + j);
            }
        }
        else
        {
            for (int j = i; j >= 1; j--)
            {
                Console.Write(" " + j);
            }
        }
        Console.WriteLine("");
    }
}
alternatingDirectionTriangle(5);

//Task 7 : Hollow Pyramid Numbers
Console.WriteLine("Task 7: Hollow Pyramid Numbers \t");
void NumberPyramid(int n)
{
    for (int i = 1; i <= n; i++)
    {
        
        for (int j = 1; j <= n - i; j++)
        {
            Console.Write(" ");
        }

        
        for (int k = 1; k <= (2 * i) - 1; k++)
        {
            // Fix 2: Print '1' instead of 'k'
            if (k == 1 || k == (2 * i) - 1 || i == n)
            {
                Console.Write("1");
            }
            else
            {
                Console.Write(" ");
            }
        }
        Console.WriteLine();
    }
}
NumberPyramid(5);

// Task 8: Diagonal Cross Pattern
Console.WriteLine("Task 8: Diagonal Cross Pattern ");
void diagonalCrossPattern(int n)
{
    for(int i = 1;i <= n; i++)
    {
        for(int j = 1; j <= n ; j++)
        {
           
           if(i == j || j == (n - i + 1))
           {
            Console.Write(i);
           }
           else
           {
            Console.Write(" ");
           }
        }
        Console.WriteLine();
    }
}
diagonalCrossPattern(5);

//Task 9 :Incremental Blocks

void incrementalBlocks(int n)
{
    int number = 0;
    for (int i = 1; i <= n; i++)
    {
        for (int j = 1; j <= i; j++)
        { 
            number++;
            Console.Write(number + " ");
        }
        Console.WriteLine();
    }
}
incrementalBlocks(3);

//Array tasks Task 10 : First Non-Repeating Subarray
 int[] GetFirstUniqueSubarray(int[] nums)
{
    // We need at least 2 elements for a subarray of length >= 2
    for (int i = 0; i <= nums.Length - 2; i++)
    {
        for (int j = i + 1; j < nums.Length; j++)
        {

            // 1. Define the current subarray range
            int length = j - i + 1;
            int[] sub = new int[length];
            Array.Copy(nums, i, sub, 0, length);

            // 2. Check if all elements in 'sub' are unique
            if (AreElementsUnique(sub))
            {
                return sub; // Found the first one! Return immediately.
            }
        }
    }
    return null; // No unique subarray of length >= 2 found
}

 bool AreElementsUnique(int[] arr)
{
    HashSet<int> seen = new HashSet<int>();
    foreach (int x in arr)
    {
        if (!seen.Add(x)) return false; // If Add returns false, it's a duplicate
    }
    return true;
}