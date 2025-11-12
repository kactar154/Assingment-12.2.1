using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using Assingment_12._2._1;

namespace Assingment_12._2._1
{
    public class ListNode
    {
        public int Data;
        public ListNode Next;
        public ListNode(int value)
        {
            Data = value;
            Next = null;
        }
    }
}
public class LinkedList
{
   public ListNode Head;

    // Add node at the end
    public void Add(int data)
    {
        ListNode newNode = new ListNode(data);
        if (Head == null)
        {
            Head = newNode;
            return;
        }

        ListNode current = Head;
        while (current.Next != null)
        {
            current = current.Next;
        }
        current.Next = newNode;
    }
    public void Print()
    {
        ListNode current = Head;
        while (current != null)
        {
            Console.Write(current.Data + " ");
            current = current.Next;
        }
        Console.WriteLine();
    }
}
