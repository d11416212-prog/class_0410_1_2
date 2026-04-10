using class_0410_1;
using System;

public class Student : Person
{
	static string name = "std靜態資料型別預設字";
	public Student() : base()
	{

	}
	public Student(string name) : base(name)
	{

	}
	public string Info()
	{
		//return "學生的info";

		return base.Info();
	}
}
