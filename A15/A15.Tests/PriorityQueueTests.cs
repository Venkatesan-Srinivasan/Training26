// ------------------------------------------------------------------------------------------------
// Training ~ A training program for new joinees at Metamation, Batch - July 2026.
// Copyright (c) Trumpf Metamation India.
// ------------------------------------------------------------------------------------------------
// PriorityQueue.cs
// Tests the Priority queue implementation.
// ------------------------------------------------------------------------------------------------
using PriorityQueue;

#region class PriorityQueueTests  -----------------------------------------------------------------
/// <summary>Test the PriorityQueue</summary>
[TestClass]
public class PriorityQueueTests {
   #region Test Methods ---------------------------------------------
   // Test the Queue is Empty
   [TestMethod]
   public void TestIsEmpty () {
      var pq = new PriorityQueue<int> ();
      Assert.IsTrue (pq.IsEmpty);
      pq.Enqueue (9);
      Assert.IsFalse (pq.IsEmpty);
      pq.Dequeue ();
      Assert.IsTrue (pq.IsEmpty);
   }

   // Test the Queue that dequeues first element
   [TestMethod]
   public void TestEnqueueTypeInt () {
      var pq = new PriorityQueue<int> ();
      pq.Enqueue (10);
      Assert.AreEqual (10, pq.Dequeue ());
   }

   // Test Negative numbers and zeros to queue
   [TestMethod]
   public void TestNegativeNumbers () {
      var pq = new PriorityQueue<int> ();
      foreach (int n in new[] { 5, -3, 0, -10, 7 }) pq.Enqueue (n);
      foreach (int expected in new[] { -10, -3, 0, 5, 7 }) Assert.AreEqual (expected, pq.Dequeue ());
   }

   // Test Queue that accepts character type
   [TestMethod]
   public void TestEnqueueTypeChar () {
      var pq = new PriorityQueue<char> ();
      pq.Enqueue ('Z');
      pq.Enqueue ('T');
      Assert.AreEqual ('T', pq.Dequeue ());
      Assert.AreEqual ('Z', pq.Dequeue ());
   }

   // Test Queue works with string
   [TestMethod]
   public void TestEnqueueTypeString () {
      var pq = new PriorityQueue<string> ();
      pq.Enqueue ("Apple");
      pq.Enqueue ("Avocado");
      Assert.AreEqual ("Apple", pq.Dequeue ());
      Assert.AreEqual ("Avocado", pq.Dequeue ());
   }

   // Test Queue that throws exception in an empty queue
   [TestMethod]
   public void TestDequeueThrowsOnEmptyQueue () {
      var pq = new PriorityQueue<string> ();
      var ex = Assert.ThrowsExactly<InvalidOperationException> (pq.Dequeue);
      Assert.AreEqual ("Queue is empty", ex.Message);
   }

   // Test the Queue Sorts the int and dequeues correct order
   [TestMethod]
   public void TestQueueSortsIntCorrectOrder () {
      var pq = new PriorityQueue<int> ();
      foreach (int n in new[] { 10, 9, 0, 15, 2, 6 }) pq.Enqueue (n);
      foreach (int expected in new[] { 0, 2, 6, 9, 10, 15 })
         Assert.AreEqual (expected, pq.Dequeue ());
   }

   // Test the Queue Sorts the char and dequeues correct order
   [TestMethod]
   public void TestQueueSortsCharCorrectOrder () {
      var pq = new PriorityQueue<char> ();
      foreach (char c in "ydCAB") pq.Enqueue (c);
      foreach (char expected in "ABCdy") Assert.AreEqual (expected, pq.Dequeue ());
   }


   // Test the Queue Sorts the duplicates and dequeues correct order
   [TestMethod]
   public void TestQueueSortsIntDuplicates () {
      var pq = new PriorityQueue<int> ();
      foreach (int n in new[] { 10, 9, 12, 10, 15, 12, 6 }) pq.Enqueue (n);
      foreach (int expected in new[] { 6, 9, 10, 10, 12, 12, 15 })
         Assert.AreEqual (expected, pq.Dequeue ());
   }
   #endregion
}
#endregion