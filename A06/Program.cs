// ------------------------------------------------------------------------------------------------
// Training ~ A training program for new joinees at Metamation, Batch- July 2026.
// Copyright (c) Trumpf Metamation India.
// ------------------------------------------------------------------------------------------------
// Program.cs
// Placing Queens in the 8x8 Chessboard without interference
// ------------------------------------------------------------------------------------------------
namespace A06;

using static System.Console;
using static Math;

# region class Program ----------------------------------------------------------------------------
class Program {
   static void Main (string[] args) {
      var nQueenSolver = new NQueenSolver (8);
      nQueenSolver.Solve ();
      nQueenSolver.PrintSolutions ();
   }
}
#endregion

# region class NQueenSolver -----------------------------------------------------------------------
class NQueenSolver {
   #region Constructor ----------------------------------------------
   /// <summary> Construct NQueenSolver object given the board size </summary>
   public NQueenSolver (int boardSize){
      mBoardSize = boardSize;
      board = new int[mBoardSize];
   }
   #endregion

   #region Methods --------------------------------------------------
   /// <summary> Print Valid Solutions </summary>
   public void PrintSolutions () {
      OutputEncoding = System.Text.Encoding.UTF8;
      for (var i = 0; i < validSoln.Count; i++) {
         WriteLine ($"Solution {i + 1} out of {validSoln.Count}");
         PrintBoard (validSoln[i]);
         WriteLine ();
      }
   }

   /// <summary> Invokes Queen Placement method </summary>
   public void Solve () => PredictQueenPosition ();
   #endregion

   #region Implementation -------------------------------------------
   /// <summary> Checks the solution present inside the list </summary>
   bool Exists (int[] solution) => validSoln.Any (x => x.SequenceEqual (solution));

   /// <summary> Checks if the provided solution symmetric to other found solution </summary>
   bool IsBoardSymmetry (int[] solution) {
      var temp = solution;
      for (var i = 0; i < 4; i++) {
         temp = RotateSolution (temp);
         if (Exists (temp) || Exists ([.. temp.Reverse ()])) return true;
      }
      return false;
   }

   /// <summary> Checks whether the queen can be placement in the column </summary>
   bool IsQueenSafe (int curRow, int curColumn) {
      for (var prevRow = 0; prevRow < curRow; prevRow++) {
         if (board[prevRow] == curColumn) return false;
         if (Abs (board[prevRow] - curColumn) == Abs (prevRow - curRow)) return false;
      }
      return true;
   }

   /// <summary> Rotates the solution by 90 degree </summary>
   int[] RotateSolution (int[] solution) {
      var tempSoln = new int[mBoardSize];
      for (var i = 0; i < mBoardSize; i++) {
         tempSoln[solution[i]] = mBoardSize - 1 - i;
      }
      return tempSoln;
   }

   /// <summary> Predicts the Queen placement in the given board </summary>
   void PredictQueenPosition (int row = 0) {
      if (row == mBoardSize) {
         if (!IsBoardSymmetry (board)) validSoln.Add (board.ToArray ());
         return;
      }
      for (var column = 0; column < mBoardSize; column++) {
         if (IsQueenSafe (row, column)) {
            board[row] = column;
            PredictQueenPosition (row + 1);
         }
      }
   }

   /// <summary> Prints the solution </summary>
   void PrintBoard (int[] solution) {
      for (var i = 0; i < mBoardSize; i++) {
         Write (i == 0 ? "┌" : "├");
         for (var j = 0; j < mBoardSize; j++)
            Write ($"───{((j < mBoardSize - 1) ? ((i == 0) ? "┬" : "┼") : ((i == 0) ? "┐\n" : "┤\n"))}");
         for (var k = 0; k < mBoardSize; k++) {
            Write ($"│ {((k == solution[i]) ? "♛" : " ")} ");
         }
         Write ("│\n");
      }
      Write ("└");
      for (var l = 0; l < mBoardSize; l++) {
         Write ($"───{((l < mBoardSize - 1) ? "┴" : "┘")}");
      }
   }
   #endregion

   #region Private Data ---------------------------------------------
   readonly int mBoardSize;
   readonly List<int[]> validSoln = new ();
   readonly int[] board;
   #endregion
}
   #endregion