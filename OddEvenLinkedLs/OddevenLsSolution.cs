namespace OddEvenLinkedLs
{
    internal class OddevenLsSolution
    {
        public ListNode OddEvenList(ListNode head)
        {
            GILFOMPA(0, head);
            return head;
        }

        public ListNode GILFOMPA(int num, ListNode current) {
            if (current == null|| current.next == null)
            {
                if (num%2==0)
                {
                    return current;
                }
                else
                {
                    return null;
                }
                
            }

            ListNode tail = GILFOMPA(num + 1, current.next);

            if (tail == null)
            {
                tail = current;
            }

            if (num%2==0)
            {
                ListNode temp = current.next;
                current.next = current.next.next;

                ListNode temp2 = tail.next;
                tail.next = temp;
                temp.next = temp2;

            }

            return tail;
        }
    }

    public class ListNode
    {
        public int val;
        public ListNode next;
        public ListNode(int val = 0, ListNode next = null)
        {
            this.val = val;
            this.next = next;
        }
    }
}
