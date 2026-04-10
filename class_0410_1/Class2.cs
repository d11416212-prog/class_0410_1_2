using System;

public class Person
{
	public string name;

	public Person()
	{
		name = "Person的名字";
	}
	public Person(string name)
	{
		this.name = name;
	}
	public string Info()
	{
		return "Person的Info";
	}
}
