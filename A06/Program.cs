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
   static void Main () {
      var (boardSize, showUniqueOnly) = GetSolverSettings ();
      var nQueenSolver = new NQueenSolver (boardSize, showUniqueOnly);
      PrintSolutions (nQueenSolver.GetSolutions ());
   }

   #region Implementation -------------------------------------------
   /// <summary>Clears the console from the specified row to the current position</summary>
   static void ClearScreen (int startRow) {
      var pos = CursorTop;
      for (int row = startRow; row < pos; row++) {
         SetCursorPosition (0, row);
         Write (new string (' ', WindowWidth));
      }
      SetCursorPosition (0, startRow);
   }

   /// <summary>Gets the board size and solution to display from the user</summary>
   static (int, bool) GetSolverSettings () {
      WriteLine ($"{"N Queen Solver",30}");
      int startRow = CursorTop, boardSize;
      for (; ; ) {
         Write ("Enter Board Size: ");
         if (int.TryParse (ReadLine (), out boardSize) && boardSize > 3) {
            ClearScreen (startRow);
            WriteLine ($"Selected Board Size is {boardSize}");
            break;
         } else WriteLine ("Invalid Board size");
      }
      startRow = CursorTop;
      WriteLine ("Show only unique solutions? (Y/N)");
      for (; ; ) {
         var key = ReadKey (true).Key;
         if (key is ConsoleKey.Y or ConsoleKey.N) {
            ClearScreen (startRow);
            WriteLine ($"Printing {(key == ConsoleKey.Y ? "Unique Solutions" : "All Solutions")}");
            return (boardSize, key == ConsoleKey.Y);
         }
      }
   }

   /// <summary>Prints the solution</summary>
   static void PrintBoard (int[] solution) {
      int boardSize = solution.Length;
      for (var i = 0; i < boardSize; i++) {
         Write (i == 0 ? "┌" : "├");
         for (var j = 0; j < boardSize; j++)
            Write ($"───{((j < boardSize - 1) ? ((i == 0) ? "┬" : "┼") : ((i == 0) ? "┐\n" : "┤\n"))}");
         for (var k = 0; k < boardSize; k++) Write ($"│ {((k == solution[i]) ? "♛" : " ")} ");
         Write ("│\n");
      }
      Write ("└");
      for (var l = 0; l < boardSize; l++) Write ($"───{((l < boardSize - 1) ? "┴" : "┘")}");
      WriteLine ();
   }

   /// <summary>Print Valid Solutions</summary>
   static void PrintSolutions (List<int[]> validSoln) {
      OutputEncoding = System.Text.Encoding.UTF8;
      CursorVisible = false;
      WriteLine ("Press (↑) Next (↓) Previous (Q) Quit");
      int startRow = CursorTop;
      for (int index = 0, lastIndex = -1; index < validSoln.Count;) {
         if (lastIndex != index) {
            ClearScreen (startRow);
            WriteLine ($"Solution {index + 1} out of {validSoln.Count}");
            PrintBoard (validSoln[index]);
            lastIndex = index;
         }
         switch (ReadKey (true).Key) {
            case ConsoleKey.UpArrow: if (index < validSoln.Count - 1) index++; break;
            case ConsoleKey.DownArrow: if (index > 0) index--; break;
            case ConsoleKey.Q: return;
         }
      }
   #endregion

   }
}
#endregion

# region class NQueenSolver -----------------------------------------------------------------------
class NQueenSolver {
   #region Constructor ----------------------------------------------
   /// <summary>Construct NQueenSolver object given the board size</summary>
   public NQueenSolver (int boardSize, bool printUnique) {
      mBoardSize = boardSize;
      mBoard = new int[mBoardSize];
      mPrintUnique = printUnique;
      PredictQueenPosition ();
   }
   #endregion

   #region Methods --------------------------------------------------
   public List<int[]> GetSolutions () => mValidSoln;
   #endregion

   #region Implementation -------------------------------------------
   /// <summary>Checks the solution present inside the list</summary>
   bool IsDuplicate (int[] solution) => mValidSoln.Any (x => x.SequenceEqual (solution));

   /// <summary>Checks if the provided solution symmetric to other found solution</summary>
   bool IsUnique (int[] solution) {
      var temp = solution;
      for (var i = 0; i < 4; i++) {
         temp = Rotate (temp);
         if (IsDuplicate (temp) || IsDuplicate ([.. temp.Reverse ()])) return true;
      }
      return false;
   }

   /// <summary>Checks whether the queen can be placement in the column</summary>
   bool IsQueenSafe (int row, int col) {
      for (var prevRow = 0; prevRow < row; prevRow++) {
         if (mBoard[prevRow] == col) return false;
         if (Abs (mBoard[prevRow] - col) == Abs (prevRow - row)) return false;
      }
      return true;
   }

   /// <summary>Rotates the solution by 90 degree</summary>
   int[] Rotate (int[] solution) {
      var tempSoln = new int[mBoardSize];
      for (var i = 0; i < mBoardSize; i++) tempSoln[solution[i]] = mBoardSize - 1 - i;
      return tempSoln;
   }

   /// <summary>Predicts the Queen placement in the given board</summary>
   void PredictQueenPosition (int row = 0) {
      if (row == mBoardSize) {
         if (!mPrintUnique || !IsUnique (mBoard)) mValidSoln.Add ([.. mBoard]);
         return;
      }
      for (var column = 0; column < mBoardSize; column++) {
         if (IsQueenSafe (row, column)) {
            mBoard[row] = column;
            PredictQueenPosition (row + 1);
         }
      }
   }
   #endregion

   #region Private Data ---------------------------------------------
   readonly int mBoardSize;
   readonly List<int[]> mValidSoln = [];
   readonly int[] mBoard;
   readonly bool mPrintUnique;
   #endregion
}
#endregion