namespace ConsoleApp1
{
     public class Program
    {



      


    }
}



//using System;

//class Program
//{
//    static (int max, int min) ArrayMaxMin(int[] arr)
//    {
//        int max = arr[0];
//        int min = arr[0];
//        foreach (int n in arr)
//        {
//            if (n > max) max = n;
//            if (n < min) min = n;
//        }
//        return (max, min);
//    }

//    static void Main()
//    {
//        int[] arr = { 4, -2, 7, 0 };
//        var (max, min) = ArrayMaxMin(arr);
//        Console.WriteLine($"Max = {max}, Min = {min}");
//    }
//}
//using System;

//class Program
//{
//    static void ReverseManual(int[] arr)
//    {
//        int left = 0, right = arr.Length - 1;
//        while (left < right)
//        {
//            int tmp = arr[left];
//            arr[left] = arr[right];
//            arr[right] = tmp;
//            left++; right--;
//        }
//    }

//    static void Main()
//    {
//        int[] arr = { 1, 2, 3 };
//        ReverseManual(arr);
//        Console.WriteLine(string.Join(", ", arr));
//    }
//}
//using System;
//using System.Collections.Generic;

//class Program
//{
//    static List<int> FilterEvens(List<int> list)
//    {
//        List<int> result = new();
//        foreach (var n in list)
//            if (n % 2 == 0)
//                result.Add(n);
//        return result;
//    }

//    static void Main()
//    {
//        List<int> nums = new() { 1, 2, 3, 4, 5, 6 };
//        Console.WriteLine(string.Join(", ", FilterEvens(nums)));
//    }
//}

//using System;

//class Program
//{
//    enum Weekday { Mon, Tue, Wed, Thu, Fri, Sat, Sun }

//    static bool IsWorkday(Weekday day)
//    {
//        switch (day)
//        {
//            case Weekday.Sat:
//            case Weekday.Sun:
//                return false;
//            default:
//                return true;
//        }
//    }

//    static void Main()
//    {
//        Console.WriteLine(IsWorkday(Weekday.Sun)); // false
//        Console.WriteLine(IsWorkday(Weekday.Tue)); // true
//    }
//}

//using System;

//struct Point
//{
//    public int X;
//    public int Y;

//    public Point(int x, int y)
//    {
//        X = x; Y = y;
//    }

//    public double Length()
//    {
//        return Math.Sqrt(X * X + Y * Y);
//    }
//}

//class Program
//{
//    static void Main()
//    {
//        Point p = new(3, 4);
//        Console.WriteLine(p.Length());
//    }
//}

//using System;

//interface IGreeter
//{
//    string Greet(string name);
//}

//class ConsoleGreeter : IGreeter
//{
//    public string Greet(string name)
//    {
//        return $"Hello, {name}!";
//    }
//}

//class Program
//{
//    static void Main()
//    {
//        IGreeter greeter = new ConsoleGreeter();
//        Console.WriteLine(greeter.Greet("Ramzi"));
//    }
//}


//using System;

//class Program
//{
//    static bool ContainsNullOrEmpty(string[] arr)
//    {
//        foreach (var s in arr)
//            if (string.IsNullOrEmpty(s))
//                return true;
//        return false;
//    }

//    static void Main()
//    {
//        string[] data = { "A", "", "B" };
//        Console.WriteLine(ContainsNullOrEmpty(data));
//    }
//}

//using System;
//using System.Collections.Generic;

//class Program
//{
//    static List<int> DistinctManual(List<int> list)
//    {
//        HashSet<int> seen = new();
//        List<int> result = new();
//        foreach (var n in list)
//            if (seen.Add(n))
//                result.Add(n);
//        return result;
//    }

//    static void Main()
//    {
//        List<int> nums = new() { 1, 2, 2, 3, 1 };
//        Console.WriteLine(string.Join(", ", DistinctManual(nums)));
//    }
//}


//using System;
//using System.Collections.Generic;

//class Program
//{
//    static List<int> IndexOfAll(int[] arr, int value)
//    {
//        List<int> indices = new();
//        for (int i = 0; i < arr.Length; i++)
//            if (arr[i] == value)
//                indices.Add(i);
//        return indices;
//    }

//    static void Main()
//    {
//        int[] nums = { 1, 3, 3, 1, 5 };
//        Console.WriteLine(string.Join(", ", IndexOfAll(nums, 1)));
//    }
//}

//using System;

//class Program
//{
//    static string ToTitleCase(string text)
//    {
//        string[] words = text.Split(' ', StringSplitOptions.RemoveEmptyEntries);
//        for (int i = 0; i < words.Length; i++)
//        {
//            string w = words[i].ToLower();
//            words[i] = char.ToUpper(w[0]) + w.Substring(1);
//        }
//        return string.Join(" ", words);
//    }

//    static void Main()
//    {
//        Console.WriteLine(ToTitleCase("sALam DUNYA"));
//    }
//}

//using System;

//enum OrderStatus
//{
//    Created,
//    Paid,
//    Shipped,
//    Delivered,
//    Cancelled
//}

//enum OrderAction
//{
//    Pay,
//    Ship,
//    Deliver,
//    Cancel
//}

//class Program
//{
//    static void Main()
//    {
//        OrderStatus status = OrderStatus.Created;
//        OrderStatus next;

         
//        TestAdvance(status, OrderAction.Pay);
//        TestAdvance(status, OrderAction.Ship);
//        status = OrderStatus.Paid;
//        TestAdvance(status, OrderAction.Ship);
//        status = OrderStatus.Shipped;
//        TestAdvance(status, OrderAction.Deliver);
//        status = OrderStatus.Delivered;
//        TestAdvance(status, OrderAction.Cancel);
//    }

//    static void TestAdvance(OrderStatus current, OrderAction action)
//    {
//        if (Advance(current, action, out OrderStatus nextStatus))
//        {
//            Console.WriteLine($"Transition: {current} + {action} => {nextStatus}");
//        }
//        else
//        {
//            Console.WriteLine($"Transition {current} + {action} imposible");
//        }
//    }

//    static bool Advance(OrderStatus current, OrderAction action, out OrderStatus nextStatus)
//    {
//        nextStatus = current; 

//        switch (current)
//        {
//            case OrderStatus.Created:
//                switch (action)
//                {
//                    case OrderAction.Pay:
//                        nextStatus = OrderStatus.Paid;
//                        return true;
//                    case OrderAction.Cancel:
//                        nextStatus = OrderStatus.Cancelled;
//                        return true;
//                    default:
//                        return false;
//                }

//            case OrderStatus.Paid:
//                switch (action)
//                {
//                    case OrderAction.Ship:
//                        nextStatus = OrderStatus.Shipped;
//                        return true;
//                    case OrderAction.Cancel:
//                        nextStatus = OrderStatus.Cancelled;
//                        return true;
//                    default:
//                        return false;
//                }

//            case OrderStatus.Shipped:
//                if (action == OrderAction.Deliver)
//                {
//                    nextStatus = OrderStatus.Delivered;
//                    return true;
//                }
//                return false;

//            case OrderStatus.Delivered:
//            case OrderStatus.Cancelled:
//                return false;

//            default:
//                return false;
//        }
//    }
//}

//using System;


//readonly struct Point2D
//{
    
//    public int X { get; }
//    public int Y { get; }

    
//    public Point2D(int x, int y)
//    {
//        X = x;
//        Y = y;
//    }

    
//    public Point2D Move(int dx, int dy)
//    {
//        return new Point2D(X + dx, Y + dy);
//    }

    
//    public override string ToString() => $"({X}, {Y})";
//}


//class Program
//{
//    static void Main()
//    {
       
//        Point2D p1 = new Point2D(1, 1);

        
//        Point2D p2 = p1.Move(2, 3);

        
//        Console.WriteLine("Original: " + p1); // (1, 1)
//        Console.WriteLine("New: " + p2);    // (3, 4)
//    }
//}

//using System;
//using System.Collections.Generic;

//interface IShape
//{
//    double Area();
//    double Perimeter();
//}

//class Circle : IShape
//{
//    public double Radius { get; }

//    public Circle(double radius)
//    {
//        Radius = radius;
//    }

//    public double Area() => Math.PI * Radius * Radius;

//    public double Perimeter() => 2 * Math.PI * Radius;

//    public override string ToString() => $"Circle(R={Radius})";
//}

//class Rectangle : IShape
//{
//    public double Width { get; }
//    public double Height { get; }

//    public Rectangle(double width, double height)
//    {
//        Width = width;
//        Height = height;
//    }

//    public double Area() => Width * Height;

//    public double Perimeter() => 2 * (Width + Height);

//    public override string ToString() => $"Rectangle({Width}x{Height})";
//}

//class Program
//{
//    static void Main()
//    {
//        var shapes = new List<IShape>
//        {
//            new Circle(2),   
//            new Circle(3),    
//            new Rectangle(4,5) 
//        };

//        double totalArea = 0;
//        double totalPerimeter = 0;

//        foreach (var shape in shapes)
//        {
//            Console.WriteLine($"{shape} -> Area: {shape.Area():F2}, Perimeter: {shape.Perimeter():F2}");
//            totalArea += shape.Area();
//            totalPerimeter += shape.Perimeter();
//        }

//        Console.WriteLine("\nSum size of Shape: " + totalArea.ToString("F2"));
//        Console.WriteLine("Total perimeter: " + totalPerimeter.ToString("F2"));
//    }
//}

//using System.Linq;



//using System;
//using System.Collections.Generic;
//using System.Linq;

//class Program
//{
//    static void Main()
//    {
//        List<string> items = new List<string>
//        {
//            "apple", "avocado", "ant", "banana", "apricot", "apple", "almond", "a"
//        };

//        var result = items
//            .Distinct()                        
//            .Where(x => x.Length >= 4)         
//            .Where(x => x.StartsWith("A", StringComparison.OrdinalIgnoreCase)) 
//            .OrderBy(x => x)                   
//            .Select(x => x.ToUpper())          
//            .ToList();

//        result.ForEach(Console.WriteLine);
//    }
//}

//using System;
//using System.Collections.Generic;
//using System.IO;
//using System.Linq;

//class Book
//{
//    public int Id { get; set; }
//    public string Title { get; set; }
//    public string Author { get; set; }
//    public int Year { get; set; }
//    public double Rating { get; set; }
//    public string[] Tags { get; set; } 
//}

//class Program
//{
//    static void Main()
//    {
//        string filePath = @"C:\Users\Student\Desktop\book1"; 
//        if (!File.Exists(filePath))
//        {
//            Console.WriteLine("Fayl tapılmadı: " + filePath);
//            return;
//        }

//        List<Book> books = ReadBooks(filePath);

//        Console.WriteLine($"Oxunan obyekt sayı: {books.Count}");
//        foreach (var book in books)
//        {
//            string tags = book.Tags.Length > 0 ? string.Join(", ", book.Tags) : "None";
//            Console.WriteLine($"{book.Id}: {book.Title} by {book.Author}, Year: {book.Year}, Rating: {book.Rating}, Tags: {tags}");
//        }
//    }

//    static List<Book> ReadBooks(string path)
//    {
//        var result = new List<Book>();

//        foreach (var line in File.ReadLines(path))
//        {
//            var parts = line.Split(';');

//            if (parts.Length < 5)
//                continue;

//            if (!int.TryParse(parts[0], out int id))
//                continue;

//            string title = parts[1];
//            string author = parts[2];

//            if (!int.TryParse(parts[3], out int year))
//                continue;

//            if (!double.TryParse(parts[4], out double rating) || rating < 0 || rating > 5)
//                continue;

//            string[] tags = parts.Length >= 6 && !string.IsNullOrWhiteSpace(parts[5])
//                ? parts[5].Split(',', StringSplitOptions.RemoveEmptyEntries)
//                : new string[0];

//            result.Add(new Book
//            {
//                Id = id,
//                Title = title,
//                Author = author,
//                Year = year,
//                Rating = rating,
//                Tags = tags
//            });
//        }

//        return result;
//    }
//}

//using System;
//using System.Collections.Generic;
//using System.Linq;

//class Product
//{
//    public string Name { get; set; }
//    public double Price { get; set; }
//}

//class Program
//{
//    static void Main()
//    {
//        List<Product> products = new List<Product>
//        {
//            new Product { Name = "Laptop", Price = 1500 },
//            new Product { Name = "Mouse", Price = 25 },
//            new Product { Name = "Phone", Price = 800 }
//        };

//        var mostExpensive = products.OrderByDescending(p => p.Price).FirstOrDefault();
//        if (mostExpensive != null)
//            Console.WriteLine($"En bahalı mehsul: {mostExpensive.Name}, Qiymet: {mostExpensive.Price}");
//    }
//}

//using System;
//using System.Collections.Generic;
//using System.Linq;

class Student
{
    public string Name { get; set; }
    public List<int> Grades { get; set; }
}

class Program
{
    static void Main()
    {
        List<Student> students = new List<Student>
        {
            new Student { Name = "Sudabe", Grades = new List<int>{70, 80, 60} },
            new Student { Name = "Telman", Grades = new List<int>{50, 55, 60} },
            new Student { Name = "Mazahir", Grades = new List<int>{90, 85, 95} }
        };

        foreach (var s in students)
        {
            double avg = s.Grades.Average();
            if (avg > 60)
                Console.WriteLine($"{s.Name} - average: {avg:F2}");
        }
    }
}

