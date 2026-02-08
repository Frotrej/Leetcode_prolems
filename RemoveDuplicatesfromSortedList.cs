namespace Leetcode_pomoc
{
	internal class RemoveDuplicatesfromSortedList
	{
		public ListNode RemoveDuplicatesfromSortedListMethod(ListNode head)
		{
			ListNode current = head;
			if (head == null) return head;


			while (current.next != null)
			{
				if (current.val == current.next.val)
				{
					if (current.next.next == null) current.next = null;

					else current.next = current.next.next;
				}

				else current = current.next;
			}
			return head;
		}
	}

	//Definition for singly-linked list.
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
