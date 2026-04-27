using System;

public class Student:Person 
{
	public string id { get; set; }
	public void studentinfo()
	{
        Console.WriteLine($"Name: {Name}, Age: {_age}");
    }

	public Student(string n , int a , string i)
	{
		Name = n;
		_age = a;
		id = i;
	}
}
