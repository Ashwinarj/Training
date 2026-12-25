// ------------------------------------------------------------------------------------------------
// Training ~ A training program for new joinees at Metamation, Batch- July 2026.
// Copyright (c) Trumpf Metamation India.
// ------------------------------------------------------------------------------------------------
// TQueue.cs
// Implementing Queue using circular buffer
// ------------------------------------------------------------------------------------------------
namespace A09._1;

#region class TQueue ------------------------------------------------------------------------------
public class TQueue<T> {
   #region Properties -----------------------------------------------
   public bool IsEmpty => mSize == 0;
   public int Count => mSize;
   #endregion

   #region Methods --------------------------------------------------
   /// <summary>Adds the provided value into the Queue</summary>
   public void Enqueue (T val) {
      if (mSize == mData.Length) Resize ();
      mData[mHead++ % mData.Length] = val;
      mSize++;
   }

   /// <summary>Returns the first value of the queue and Moves to next element in queue</summary>
   public T Dequeue () {
      if (IsEmpty) throw new Exception ("Queue is empty");
      mSize--;
      return mData[mTail++ % mData.Length];
   }

   /// <summary>Returns the first value of the queue</summary>
   public T Peek () {
      if (IsEmpty) throw new Exception ("Queue is empty");
      return mData[mTail];
   }

   /// <summary>Clears entries in the queue</summary>
   public void Clear () {
      mData = new T[mCapacity];
      mSize = 0;
      mHead = 0;
      mTail = 0;
   }
   #endregion
   #region Implementation -------------------------------------------
   void Resize () {
      mCapacity = mData.Length * 2;
      var tmp = new T[mCapacity];
      for (int i = 0; i < mSize; i++) tmp[i] = mData[mHead++ % mData.Length];
      mHead = mData.Length;
      mTail = 0;
      mData = tmp;
   }
   #endregion
   #region Private Data ---------------------------------------------
   T[] mData = new T[mCapacity];
   static int mCapacity = 4;
   int mSize, mHead, mTail;
   #endregion
}
#endregion
