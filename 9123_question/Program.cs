using System;

namespace _9123_question
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // ==========================================
            // Comprehensive Execution & Test Validation Harness
            // ==========================================

            Console.WriteLine("--- Testing 9123: Digits (SplitNode) ---");

            // Test 1: Mixed numbers with internal zeros and consecutive zero nodes
            Node<int> l1 = Arr2List(new int[] { 12, 0, 307, 0, 0, 5, 100 });
            Console.WriteLine($"\n  1. Before: {l1}");
            SplitNode(l1);
            Console.WriteLine($"     After:  Expected = 1->2->3->7->5->1, Actual = {l1}");

            // Test 2: Numbers ending with zero
            Node<int> l2 = Arr2List(new int[] { 10, 20, 30 });
            Console.WriteLine($"\n  2. Before: {l2}");
            SplitNode(l2);
            Console.WriteLine($"     After:  Expected = 1->2->3, Actual = {l2}");

            // Test 3: Trailing consecutive zero nodes
            Node<int> l3 = Arr2List(new int[] { 5, 0, 0 });
            Console.WriteLine($"\n  3. Before: {l3}");
            SplitNode(l3);
            Console.WriteLine($"     After:  Expected = 5, Actual = {l3}");

            // Test 4: Mixed trailing zeros and zero node
            Node<int> l4 = Arr2List(new int[] { 70, 0, 8, 600 });
            Console.WriteLine($"\n  4. Before: {l4}");
            SplitNode(l4);
            Console.WriteLine($"     After:  Expected = 7->8->6, Actual = {l4}");

            // Test 5: Single multi-digit number
            Node<int> l5 = Arr2List(new int[] { 1234 });
            Console.WriteLine($"\n  5. Before: {l5}");
            SplitNode(l5);
            Console.WriteLine($"     After:  Expected = 1->2->3->4, Actual = {l5}");

            // Test 6: Already single non-zero digits
            Node<int> l6 = Arr2List(new int[] { 9, 8, 7 });
            Console.WriteLine($"\n  6. Before: {l6}");
            SplitNode(l6);
            Console.WriteLine($"     After:  Expected = 9->8->7, Actual = {l6}");

            // Test 7: Empty list
            Node<int> l7 = null;
            Console.WriteLine($"\n  7. Before: (empty)");
            SplitNode(l7);
            Console.WriteLine($"     After:  Expected = (empty), Actual = {(l7 == null ? "(empty)" : l7.ToString())}");
        }

        // Unified Array to List
        public static Node<T> Arr2List<T>(T[] arr)
        {
            if (arr == null || arr.Length == 0) return null;

            Node<T> head = new Node<T>(arr[0]);
            Node<T> last = head;

            for (int i = 1; i < arr.Length; i++)
            {
                last.SetNext(new Node<T>(arr[i]));
                last = last.GetNext();
            }

            return head;
        }

        // Part A
        // Given a linked list of non-negative integers (>= 0).
        // If the list is not empty, the first node's value is guaranteed to be non-zero.
        // Transforms the list in place into a list of all non-zero digits in order:
        //   - Each number is replaced by its non-zero digits (including removing 0 digits inside a number).
        //   - Every node whose value is 0 is deleted from the list.
        //   - If the list is empty, does nothing.
        //   - The first node remains the first node, so the method returns void.
        // Constraints:
        //   - You may create new nodes, but do NOT build a new list — modify the existing list.
        //   - Do not use an array or an additional list.
        // param : Node<int> (lst)
        // return : void
        // examples:
        //   lst: ->12->0->307->0->0->5->100 => ->1->2->3->7->5->1
        //   lst: ->10->20->30               => ->1->2->3
        //   lst: ->5->0->0                  => ->5
        //   lst: ->70->0->8->600            => ->7->8->6
        //   lst: ->1234                     => ->1->2->3->4
        //   lst: ->9->8->7                  => ->9->8->7
        //   lst: null                       => null
        public static void SplitNode(Node<int> lst)
        {

        }
    }
}