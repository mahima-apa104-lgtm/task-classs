using System;

class Person
{
    private string name;
    private int age;

    public string Name
    {
        get { return name; }
        set { name = value; }
    }

    public int Age
    {
        get { return age; }
        set { age = value; }
    }

   
    public void DisplayInfo()
    {
        Console.WriteLine($"Ad: {name}, Yaş: {age}");
    }
}

class Student : Person
{
    private string grade;

    public string Grade
    {
        get { return grade; }
        set { grade = value; }
    }

    public void Study()
    {
        Console.WriteLine("Telebe ders oxuyur.");
    }
}

class Teacher : Person
{
    private string subject;

    public string Subject
    {
        get { return subject; }
        set { subject = value; }
    }

    public void Teach()
    {
        Console.WriteLine("Muellim ders deyir.");
    }
}

class Program
{
    static void Main(string[] args)
    {
        Student student = new Student();
        student.Name = "Ali";
        student.Age = 20;
        student.Grade = "A";

        student.DisplayInfo();
        student.Study();

        Teacher teacher = new Teacher();
        teacher.Name = "Leyla";
        teacher.Age = 35;
        teacher.Subject = "Riyaziyyat";

        teacher.DisplayInfo();
        teacher.Teach();
    }
}