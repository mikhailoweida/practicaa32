using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;

class Program
{
    static void Main()
    {
        Console.WriteLine("1. ArrayList:");
        ArrayListDemo();

        Console.WriteLine("\n2. Generic Collections (Dictionary → Queue):");
        GenericCollectionsDemo();

        Console.WriteLine("\n3. Custom Type with Interfaces:");
        CustomTypeDemo();

        Console.WriteLine("\n4. Observable Collection:");
        ObservableCollectionDemo();

        Console.ReadKey();
    }

    static void ArrayListDemo()
    {
       
        ArrayList list = new ArrayList();
        Random r = new Random();
        for (int i = 0; i < 5; i++)
            list.Add(r.Next(1, 100));

       
        list.Add("TestString");

        Console.WriteLine($"After adding: Count = {list.Count}");
        foreach (var item in list) Console.Write($"{item} ");

        
        if (list.Count > 2) list.RemoveAt(2);

       
        Console.WriteLine($"\nAfter remove: Count = {list.Count}");
        foreach (var item in list) Console.Write($"{item} ");

       
        Console.WriteLine($"\nContains 42: {list.Contains(42)}");
        Console.WriteLine($"Contains 'TestString': {list.Contains("TestString")}");
    }

    static void GenericCollectionsDemo()
    {
       
        Dictionary<double, string> dict = new Dictionary<double, string>();

       
        dict.Add(1.1, "One");
        dict.Add(2.2, "Two");
        dict.Add(3.3, "Three");
        dict.Add(4.4, "Four");
        dict.Add(5.5, "Five");

        Console.WriteLine("Original Dictionary:");
        foreach (var kvp in dict)
            Console.WriteLine($"Key: {kvp.Key}, Value: {kvp.Value}");

      
        dict.Remove(1.1);
        dict.Remove(2.2);
        Console.WriteLine("\nAfter removing 2 elements:");
        foreach (var kvp in dict) Console.WriteLine($"Key: {kvp.Key}, Value: {kvp.Value}");

      
        dict.Add(6.6, "Six");    
        dict[7.7] = "Seven";      
        dict[8.8] = "Eight";

       
        Queue<string> queue = new Queue<string>();
        foreach (var value in dict.Values)
            queue.Enqueue(value);

        Console.WriteLine("\nQueue from Dictionary values:");
        foreach (var item in queue) Console.Write($"{item} ");

       
        Console.WriteLine($"\nQueue contains 'Three': {queue.Contains("Three")}");
    }

    static void CustomTypeDemo()
    {
       
        Dictionary<int, Student> students = new Dictionary<int, Student>
    {
        {1, new Student("John", 20, "CS")},
        {2, new Student("Alice", 22, "Math")},
        {3, new Student("Bob", 21, "Physics")}
    };

        Console.WriteLine("Students Dictionary:");
        foreach (var kvp in students)
            Console.WriteLine($"{kvp.Key}: {kvp.Value}");

        students.Remove(2);

        Queue<Student> studentQueue = new Queue<Student>();
        foreach (var student in students.Values)
            studentQueue.Enqueue(student);

        Console.WriteLine("\nStudent Queue:");
        foreach (var student in studentQueue)
            Console.WriteLine(student);

        Console.WriteLine("\nInterface Demos:");

        Student s1 = new Student("John", 20, "CS");
        Student s2 = new Student("Mike", 25, "Math");
        Student? s3 = null;

        Console.WriteLine($"Compare ages (John vs Mike): {s1.CompareTo(s2)}");
        Console.WriteLine($"Compare ages (John vs null): {s1.CompareTo(s3)}");

     
        Student clone = (Student)s1.Clone();
        Console.WriteLine($"\nOriginal: {s1}");
        Console.WriteLine($"Clone: {clone}");
        Console.WriteLine($"Same reference: {ReferenceEquals(s1, clone)}");

        List<Student> studentList = new List<Student>
    {
        new Student("Charlie", 23, "Biology"),
        new Student("Alice", 19, "Chemistry"),
        new Student("David", 22, "Art")
    };

        Console.WriteLine("\nBefore sorting:");
        foreach (var student in studentList)
            Console.WriteLine(student);

        studentList.Sort(new StudentComparer());

        Console.WriteLine("\nAfter sorting by name:");
        foreach (var student in studentList)
            Console.WriteLine(student);
    }

    static void ObservableCollectionDemo()
    {
        ObservableCollection<Student> students = new ObservableCollection<Student>();

        
        students.CollectionChanged += (sender, e) =>
        {
            Console.WriteLine($"Collection changed: {e.Action}");
            if (e.NewItems != null)
                foreach (Student s in e.NewItems)
                    Console.WriteLine($"  Added: {s}");
            if (e.OldItems != null)
                foreach (Student s in e.OldItems)
                    Console.WriteLine($"  Removed: {s}");
        };

      
        students.Add(new Student("Tom", 23, "Biology"));
        students.Add(new Student("Sarah", 24, "Chemistry"));

     
        if (students.Count > 0)
            students.RemoveAt(0);

     
        students.Clear();
    }
}