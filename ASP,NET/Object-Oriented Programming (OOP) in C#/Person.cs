using System;

public class Person
{
    public string Name { get; set; }
    protected int _age;

    public Person()
	{
	}

	public Person (string name, int age)
    {
        Name = name;
        _age = age;
    }
    public void personInfo()
    {
        Console.WriteLine("The name is : "+Name+"the Age is :"+_age);
    }
    
}
