using OddEvenLinkedLs;

Console.WriteLine("Hello, World!");
//head = [1,2,3,4,5]
ListNode myList = new ListNode(1, new ListNode(2, new ListNode(3, new ListNode(4, new ListNode(5)))));
OddevenLsSolution solution = new OddevenLsSolution();
solution.OddEvenList(myList);