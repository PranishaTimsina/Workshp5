
public class Teacher
{
    public string Name { get; set; }

    public Teacher(string name)
    {
        Name = name;
    }


    public virtual void Teaching()
    {
        Console.WriteLine($"{Name} teaches in English.");
    }

    public void SalaryInfo()
    {
        Console.WriteLine($"{Name}'s salary information is confidential.");
    }
}

public class NepaliTeacher : Teacher
{
    public NepaliTeacher(string name) : base(name) { }

    public override void Teaching()
    {
        Console.WriteLine($"{Name} teaches in Nepali and English.");
    }
}

public class EnglishTeacher : Teacher
{
    public EnglishTeacher(string name) : base(name) { }
}
