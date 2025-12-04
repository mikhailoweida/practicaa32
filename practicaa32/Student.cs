using System;

public class Student : IComparable<Student>, ICloneable
{
    public string Name { get; set; }
    public int Age { get; set; }
    public string Major { get; set; }

    public Student(string name, int age, string major)
    {
        Name = name;
        Age = age;
        Major = major;
    }

    
    public int CompareTo(Student? other)
    {
        if (other == null) return 1;
        return Age.CompareTo(other.Age);
    }

   
    public object Clone()
    {
        return new Student(Name, Age, Major);
    }

    public override string ToString()
    {
        return $"{Name}, {Age} years, {Major}";
    }
}