// ------------------------------------------------------------------------------------------------
// Training ~ A training program for new joinees at Metamation, Batch - July 2026.
// Copyright (c) Trumpf Metamation India.
// ------------------------------------------------------------------------------------------------
// Program.cs
// A15: Priority Queue
// Program to implement a PriorityQueue<T> using the Heap data structure.
// This is a binary tree that implements the shape property to maintain balance and
// the ordering property that enables it to work as a priority queue.
// ------------------------------------------------------------------------------------------------

namespace PriorityQueue;

#region public class PriorityQueue-----------------------------------------------------------------
public class PriorityQueue<T> where T : IComparable<T> {

   #region Methods --------------------------------------------------
   // Enqueue: Adds the element to the list and Sorted.
   public void Enqueue (T value) {
      mList.Add (value);
      SiftUp ();
   }

   // Dequeue: Rempoves the element from the list and Sorted.
   public T Dequeue () {
      if (IsEmpty) throw new InvalidOperationException ("Queue is empty");
      T value = mList[0];
      int last = mList.Count - 1;
      mList[0] = mList[last];
      mList.RemoveAt (last);
      SiftDown ();
      return value;
   }

   // Checks whether the list is empty.
   public bool IsEmpty => mList.Count == 0;
   #endregion

   #region Implementations ------------------------------------------
   // SiftDown method will compare parent to child starts at the root and ends at the leaves.
   void SiftDown () {
      int parent = 0, n = mList.Count;
      while (true) {
         int left = 2 * parent + 1, right = left + 1, smallest = parent;
         if (left < n && mList[left].CompareTo (mList[smallest]) < 0) smallest = left;
         if (right < n && mList[right].CompareTo (mList[smallest]) < 0) smallest = right;
         if (smallest == parent) break;
         (mList[parent], mList[smallest]) = (mList[smallest], mList[parent]);
         parent = smallest;
      }
   }

   // SiftUp method will compare child to parent starts from leaves and ends at the root.
   void SiftUp () {
      int child = mList.Count - 1;
      while (child > 0) {
         int parent = (child - 1) / 2;
         if (mList[child].CompareTo (mList[parent]) >= 0) break;
         (mList[parent], mList[child]) = (mList[child], mList[parent]);
         child = parent;
      }
   }
   #endregion

   #region Private --------------------------------------------------
   List<T> mList = [];
   #endregion
}
#endregion