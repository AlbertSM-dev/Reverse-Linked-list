// See https://aka.ms/new-console-template for more information
using System.Collections.Generic;

public class LinkedListNode
{
    public int val;
    public LinkedListNode next;
    public LinkedListNode(int val = 0, LinkedListNode next = null)
    {
        this.val = val;
        this.next = next;            
    }
}

public class Solution
{
    public static LinkedListNode ReverseList(LinkedListNode head)
    {
        // Reverse the linked list iteratively
        LinkedListNode prev = null;
        LinkedListNode current = head;
        while (current != null)
        {
            LinkedListNode nextTemp = current.next;
            current.next = prev;
            prev = current;
            current = nextTemp;
        }
        return prev;
    }
}



public class Program
{
    // Make ListNode static so it can be accessed from static Main
    private static LinkedListNode ListNode = new LinkedListNode(1,
        new LinkedListNode(2,
            new LinkedListNode(3,
                new LinkedListNode(4,
                    new LinkedListNode(5)))));

    private static void Main(string[] args)
    {
        LinkedListNode reversedList = Solution.ReverseList(ListNode);

        // Print the reversed list
        PrintList(reversedList);
    }

    private static void PrintList(LinkedListNode head)
    {
        LinkedListNode current = head;
        while (current != null)
        {
            Console.Write(current.val + " ");
            current = current.next;
        }
        Console.WriteLine();
    }
}