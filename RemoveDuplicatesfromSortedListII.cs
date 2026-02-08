using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

//For definition for singly-linked list look into RemoveDuplicatesfromSortedList

namespace Leetcode_pomoc
{
	internal class RemoveDuplicatesfromSortedListII
	{

		public ListNode RemoveDuplicatesfromSortedListIIMethod(ListNode head)
		{
			ListNode lastUnique = null;
			ListNode node = head;

			while (node != null && node.next != null)
			{
				if (node.val == node.next.val)
				{
					do
					{
						node.next = node.next.next;
					} while (node.next != null && node.val == node.next.val);

					if (lastUnique == null)
					{
						head = node.next;
						node = node.next;
					}
					else
					{
						lastUnique.next = node.next;
						node = lastUnique;
					}
				}
				else
				{
					lastUnique = node;
					node = node.next;
				}
			}

			return head;
		}
	}
}
