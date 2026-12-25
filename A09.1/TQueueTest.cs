// ------------------------------------------------------------------------------------------------
// Training ~ A training program for new joinees at Metamation, Batch- July 2026.
// Copyright (c) Trumpf Metamation India.
// ------------------------------------------------------------------------------------------------
// TQueueTest.cs
// Test cases for testing TQueue
// ------------------------------------------------------------------------------------------------

using static System.Console;

namespace A09._1 {
   class TQueueTest {
      static void Main () {
         EnqueueOneElement ();
         PeekRemoveElementCheck ();
         FIFO_Check ();
         EnqueueMultipleValue ();
         DequeuingEmptyQueue ();
         DequeuingOneElement ();
         CircularBufferCheck ();
         PeekEmptyQueue ();
      }

      #region Helper ------------------------------------------------
      static void PrintResult (string prompt, bool result) {
         ForegroundColor = result ? ConsoleColor.Green : ConsoleColor.Red;
         WriteLine ($"{prompt,-50}: {(result ? "[Pass]" : "[Fail]")}");
         ResetColor ();
      }

      static TQueue<T> EnqueueAll<T> (T[] val) {
         TQueue<T> queue = new ();
         for (int i = 0; i < val.Length; i++) queue.Enqueue (val[i]);
         return queue;
      }
      #endregion

      #region Testcases ---------------------------------------------
      static void EnqueueOneElement () {
         var testType = "Enqueue One Element";
         TQueue<int> queue = new ();
         queue.Enqueue (10);
         PrintResult (testType, queue.Peek () == 10);
      }

      static void FIFO_Check () {
         var testType = "FIFO check after multiple enqueue";
         bool isTestPassed = true;
         int[] testArray = { 10, 20, 36, 50, 89, 75, 98, 47 };
         var queue = EnqueueAll (testArray);
         for (int i = 0; i < testArray.Length; i++)
            if (queue.Dequeue () != testArray[i]) { isTestPassed = false; break; }
         PrintResult (testType, isTestPassed);
      }
      static void EnqueueMultipleValue () {
         var testType = "Check the count of queue after multiple enqueue";
         var queue = EnqueueAll ([10, 20, 36, 50, 89, 75, 98, 47]);
         PrintResult (testType, queue.Count == 8);
      }
      static void DequeuingEmptyQueue () {
         var testType = "Dequeuing Empty Queue";
         try {
            TQueue<int> queue = new ();
            queue.Dequeue ();
            PrintResult (testType, false);
         } catch {
            PrintResult (testType, true);
         }
      }

      static void DequeuingOneElement () {
         var testType = "Dequeuing One Element Queue, Queue size check";
         TQueue<int> queue = new ();
         queue.Enqueue (23);
         queue.Dequeue ();
         PrintResult (testType, queue.Count == 0);
      }
      static void PeekRemoveElementCheck () {
         var testType = "Check whether Peek removes element";
         TQueue<int> queue = new ();
         queue.Enqueue (56);
         PrintResult (testType, queue.Peek () == queue.Dequeue ());
      }
      static void CircularBufferCheck () {
         var testType = "Check Circular queue works";
         bool isTestPassed = true;
         TQueue<int> queue = new ();
         queue = EnqueueAll ([10, 20, 30, 40, 50]);
         queue.Dequeue ();
         queue.Dequeue ();
         queue.Enqueue (78);
         queue.Enqueue (96);
         int[] result = [30, 40, 50, 78, 96];
         for (int i = 0; i < result.Length; i++)
            if (queue.Dequeue () != result[i]) { isTestPassed = false; break; }
         PrintResult (testType, isTestPassed);
      }
      static void PeekEmptyQueue () {
         var testType = "Peek Empty Queue throws Exception";
         try {
            TQueue<int> queue = new ();
            queue.Peek ();
            PrintResult (testType, false);
         } catch {
            PrintResult (testType, true);
         }
      }
      #endregion
   }
}
