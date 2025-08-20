using System;
using System.Collections.Generic;

namespace Assignment04
{
    #region Part01
   
    // Part 01 - Book Class
   
    public class Book
    {
        public string ISBN { get; set; }
        public string Title { get; set; }
        public string Authors { get; set; }
        public DateTime PublicationDate { get; set; }
        public decimal Price { get; set; }

        // Constructor
        public Book(string _ISBN, string _Title, string _Authors, DateTime _PublicationDate, decimal _Price)
        {
            ISBN = _ISBN;
            Title = _Title;
            Authors = _Authors;
            PublicationDate = _PublicationDate;
            Price = _Price;
        }

        // Override ToString
        public override string ToString()
        {
            return $"ISBN: {ISBN}, Title: {Title}, Authors: {Authors}, " +
                   $"Publication Date: {PublicationDate.ToShortDateString()}, Price: {Price}";
        }
    }

   
    // BookFunctions Class
   
    public class BookFunctions
    {
        public static string GetTitle(Book B) => B.Title;
        public static string GetAuthors(Book B) => B.Authors;
        public static string GetPrice(Book B) => B.Price.ToString("C");
        public static string GetISBN(Book B) => B.ISBN;
        public static string GetPublicationDate(Book B) => B.PublicationDate.ToShortDateString();
    }

    
    // LibraryEngine Class
    
    public class LibraryEngine
    {
        // Define delegate
        public delegate string BookDelegate(Book b);

        // ProcessBooks Function
        public static void ProcessBooks(List<Book> bList, BookDelegate fPtr)
        {
            foreach (Book b in bList)
            {
                Console.WriteLine(fPtr(b));
            }
        }
    }
    #endregion


    #region Part02
   
    // Part 02 - Custom List Extensions
  
    public static class ListExtensions
    {
        public static bool Exists<T>(this List<T> list, Predicate<T> match)
        {
            foreach (var item in list)
                if (match(item)) return true;
            return false;
        }

        public static T Find<T>(this List<T> list, Predicate<T> match)
        {
            foreach (var item in list)
                if (match(item)) return item;
            return default(T);
        }

        public static List<T> FindAll<T>(this List<T> list, Predicate<T> match)
        {
            List<T> result = new List<T>();
            foreach (var item in list)
                if (match(item)) result.Add(item);
            return result;
        }

        public static int FindIndex<T>(this List<T> list, Predicate<T> match)
        {
            for (int i = 0; i < list.Count; i++)
                if (match(list[i])) return i;
            return -1;
        }

        public static T FindLast<T>(this List<T> list, Predicate<T> match)
        {
            for (int i = list.Count - 1; i >= 0; i--)
                if (match(list[i])) return list[i];
            return default(T);
        }

        public static int FindLastIndex<T>(this List<T> list, Predicate<T> match)
        {
            for (int i = list.Count - 1; i >= 0; i--)
                if (match(list[i])) return i;
            return -1;
        }

        public static void ForEach<T>(this List<T> list, Action<T> action)
        {
            foreach (var item in list)
                action(item);
        }

        public static bool TrueForAll<T>(this List<T> list, Predicate<T> match)
        {
            foreach (var item in list)
                if (!match(item)) return false;
            return true;
        }
    }
    #endregion

    
#region Program Test
   
    class Program
    {
        static void Main(string[] args)
        {
            List<Book> books = new List<Book>()
            {
                new Book("111", "C# Basics", "Ali", new DateTime(2020,1,1), 150),
                new Book("222", "OOP in C#", "Sara", new DateTime(2021,5,10), 200),
                new Book("333", "Advanced C#", "Omar", new DateTime(2022,8,15), 300),
            };

            Console.WriteLine("=== Delegate (User Defined) ===");
            LibraryEngine.ProcessBooks(books, new LibraryEngine.BookDelegate(BookFunctions.GetTitle));

            Console.WriteLine("=== Built-in Delegate (Func) ===");
            LibraryEngine.ProcessBooks(books, new LibraryEngine.BookDelegate(b => BookFunctions.GetAuthors(b)));

            Console.WriteLine("=== Anonymous Method ===");
            LibraryEngine.ProcessBooks(books, delegate (Book b) { return b.ISBN; });

            Console.WriteLine("=== Lambda Expression ===");
            LibraryEngine.ProcessBooks(books, b => b.PublicationDate.ToShortDateString());

            Console.WriteLine("\n=== Testing ListExtensions ===");
            List<int> numbers = new List<int>() { 1, 2, 3, 4, 5, 6 };

            Console.WriteLine("Exists > 4: " + numbers.Exists(x => x > 4));
            Console.WriteLine("Find > 3: " + numbers.Find(x => x > 3));
            Console.WriteLine("FindAll even: " + string.Join(",", numbers.FindAll(x => x % 2 == 0)));
            Console.WriteLine("FindIndex == 3: " + numbers.FindIndex(x => x == 3));
            Console.WriteLine("FindLast even: " + numbers.FindLast(x => x % 2 == 0));
            Console.WriteLine("FindLastIndex even: " + numbers.FindLastIndex(x => x % 2 == 0));
            numbers.ForEach(x => Console.Write(x + " "));
            Console.WriteLine("\nTrueForAll > 0: " + numbers.TrueForAll(x => x > 0));
        }
    }
    #endregion
}