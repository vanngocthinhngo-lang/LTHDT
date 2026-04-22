using System;
using System.Collections.Generic;

class Student
{
    public string Name;
    public double Score;
}

class Bai18
{
    static void Main()
    {
        List<Student> list = new List<Student>()
        {
            new Student(){ Name = "An", Score = 8.5},
            new Student(){ Name = "Binh", Score = 9.2}
        };

        Student max = list[0];

        foreach (var s in list)
            if (s.Score > max.Score)
                max = s;

        Console.WriteLine("SV cao nhat: " + max.Name + " - " + max.Score);
    }
}