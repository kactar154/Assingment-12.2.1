using System.Collections.Generic;
using Assingment_12;
using Assingment_12._2._1;


//1. (#203)Given the head of a linked list and an integer val, remove all the nodes of the linked list that has Node.val == val,
//and return the new head.





LinkedList list = new LinkedList();
list.Add(10);
list.Add(20);
list.Add(30);
list.Add(40);
list.Add(40);
list.Add(50);

// method using recurrsion
//When the head of the input node is the target we want to delete,
//we just return head.next instead of head to skip it. (That's the third line), else we will return head.
// We apply the same thing to every other node until it reaches null. (That's the second line).

ListNode removeElements(ListNode head, int val)
{
    if (head == null) return null;
    head.Next = removeElements(head.Next, val);
    return head.Data == val ? head.Next : head; // ? will return either head.next if the head list data is = to the val or just head
}




list.Head = removeElements(list.Head, 40);
list.Print();


