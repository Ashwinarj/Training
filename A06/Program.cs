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
      WriteLine ($"{"N-Queen Solver",30}");
      WriteLine ("Select solutions to display: (U)nique or (A)ll");
      var nQueenSolver = new NQueenSolver (8, UserResponse ());
      nQueenSolver.Solve ();
      nQueenSolver.PrintSolutions ();
   }
   static bool UserResponse () {
      for (; ; ) {
         switch (ReadKey (true).Key) {
            case ConsoleKey.U: WriteLine ("Printing Unique Solutions"); return true;
            case ConsoleKey.A: WriteLine ("Printing All Solutions"); return false;
         }
      }
   }
}
#endregion

# region class NQueenSolver -----------------------------------------------------------------------
class NQueenSolver {
   #region Constructor ----------------------------------------------
   /// <summary> Construct NQueenSolver object given the board size </summary>
   public NQueenSolver (int boardSize, bool printUnique) {
      mBoardSize = boardSize;
      board = new int[mBoardSize];
      mPrintUnique = printUnique;
   }
   #endregion

   #region Methods --------------------------------------------------
   /// <summary> Print Valid Solutions </summary>
   public void PrintSolutions () {
      OutputEncoding = System.Text.Encoding.UTF8;
      WriteLine ("Press (↑) Next (↓) Previous (Q) Quit");
      int startRow = CursorTop;
      for (int i = 0; i < validSoln.Count;) {
         PrintBoard (validSoln[i], i);
         switch (ReadKey (true).Key) {
            case ConsoleKey.UpArrow:
               if (i < validSoln.Count - 1) i++;
               break;
            case ConsoleKey.DownArrow:
               if (i > 0) i--; break;
            case ConsoleKey.Q: return;
            default: break;
         }
         var pos = Console.CursorTop;
         for (int row = startRow; row < pos; row++) {
            SetCursorPosition (0, row);
            Write (new string (' ', Console.WindowWidth));
         }
         SetCursorPosition (0, startRow);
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
   bool IsQueenSafe (int row, int col) {
      for (var prevRow = 0; prevRow < row; prevRow++) {
         if (board[prevRow] == col) return false;
         if (Abs (board[prevRow] - col) == Abs (prevRow - row)) return false;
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
         if (!mPrintUnique || !IsBoardSymmetry (board)) validSoln.Add (board.ToArray ());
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
   void PrintBoard (int[] solution, int index) {
      WriteLine ($"Solution {index + 1} out of {validSoln.Count}");
      for (var i = 0; i < mBoardSize; i++) {
         Write (i == 0 ? "┌" : "├");
         for (var j = 0; j < mBoardSize; j++)
            Write ($"───{((j < mBoardSize - 1) ? ((i == 0) ? "┬" : "┼") : ((i == 0) ? "┐\n" : "┤\n"))}");
         for (var k = 0; k < mBoardSize; k++)
            Write ($"│ {((k == solution[i]) ? "♛" : " ")} ");
         Write ("│\n");
      }
      Write ("└");
      for (var l = 0; l < mBoardSize; l++)
         Write ($"───{((l < mBoardSize - 1) ? "┴" : "┘")}");
      WriteLine ();
   }
   #endregion

   #region Private Data ---------------------------------------------
   readonly int mBoardSize;
   readonly List<int[]> validSoln = new ();
   readonly int[] board;
   readonly bool mPrintUnique;
   #endregion
}
#endregion