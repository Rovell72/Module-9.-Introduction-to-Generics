////1111111111111111111111111111111
//using System;
//class Program
//{
//    static void Main()
//    {
//        int a = 7, b = 2;
//        Console.WriteLine($"Before swap: a = {a}, b = {b}");
//        Swap(ref a, ref b);
//        Console.WriteLine($"After swap: a = {a}, b = {b}");


//        string x = "Lorem ", y = "Ipsum ";
//        Console.WriteLine($"\nBefore swap: x = {x}, y = {y}");
//        Swap(ref x, ref y);
//        Console.WriteLine($"After swap: x = {x}, y = {y}");
//    }
//    static void Swap<T>(ref T first, ref T second)
//    {
//        T temp = first;
//        first = second;
//        second = temp;
//    }
//}


////4444444444444444444444444444444
//using System;


//class Program
//{
//    static void Main()
//    {
//        LinkedList<int> list = new LinkedList<int>();

//        list.AddLast(10);
//        list.AddLast(20);
//        list.AddFirst(5);

//        Console.WriteLine("List count: " + list.Count);

//        foreach (var item in list)
//        {
//            Console.WriteLine(item);
//        }

//        list.Remove(20);
//        Console.WriteLine("\nAfter removing 20:");
//        foreach (var item in list)
//        {
//            Console.WriteLine(item);
//        }

//        Console.WriteLine("First: " + list.First.Value);
//        Console.WriteLine("Last: " + list.Last.Value);
//    }
//}

//public class LinkedListNode<T>
//{

//    public T Value { get; set; }
//    public LinkedListNode<T> Next { get; set; }

//    public LinkedListNode(T value)
//    {
//        Value = value;
//        Next = null;
//    }
//}


//public class LinkedList<T>
//{
//    public LinkedListNode<T> First { get; private set; }


//    public LinkedListNode<T> Last { get; private set; }

//    public int Count { get; private set; }



//    public LinkedList()
//    {
//        First = null;
//        Last = null;
//        Count = 0;
//    }

//    public void AddFirst(T value)
//    {
//        LinkedListNode<T> node = new LinkedListNode<T>(value);
//        if (First == null)
//        {
//            First = Last = node;
//        }
//        else
//        {
//            node.Next = First;
//            First = node;
//        }
//        Count++;
//    }

//    public void AddLast(T value)
//    {
//        LinkedListNode<T> node = new LinkedListNode<T>(value);
//        if (Last == null)
//        {
//            First = Last = node;
//        }
//        else
//        {
//            Last.Next = node;
//            Last = node;
//        }
//        Count++;
//    }



//    public bool Remove(T value)
//    {
//        LinkedListNode<T> current = First;
//        LinkedListNode<T> previous = null;

//        while (current != null)
//        {
//            if (current.Value.Equals(value))
//            {
//                if (previous == null)
//                    First = current.Next;
//                else
//                    previous.Next = current.Next;

//                if (current.Next == null)
//                    Last = previous;

//                Count--;
//                return true;
//            }
//            previous = current;
//            current = current.Next;
//        }

//        return false;
//    }

//    public System.Collections.Generic.IEnumerator<T> GetEnumerator()
//    {
//        LinkedListNode<T> current = First;
//        while (current != null)
//        {
//            yield return current.Value;
//            current = current.Next;
//        }
//    }
//}
