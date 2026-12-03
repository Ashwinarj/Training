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

class Program {
   static int boardSize = 8;
   static List<int[]> validSoln = new ();
   static int[] board = new int[boardSize];
   static void Main (string[] args) {
      OutputEncoding = System.Text.Encoding.UTF8;
      PredictQueenPosition ();
      for (var i = 0; i < validSoln.Count; i++) {
         WriteLine ($"Solution {i + 1} out of {validSoln.Count}");
         PrintBoard (validSoln[i]);
         WriteLine ();
      }
   }

   // Predicts the Queen placement in the given board
   static void PredictQueenPosition (int row = 0) {
      if (row == boardSize) {
         if (!IsBoardSymmetry (board)) validSoln.Add (board.ToArray ());
         return;
      }
      for (var column = 0; column < boardSize; column++) {
         if (IsQueenSafe (row, column)) {
            board[row] = column;
            PredictQueenPosition (row + 1);
         }
      }
   }

   // Checks whether the queen can be placement in the column
   static bool IsQueenSafe (int curRow, int curColumn) {
      for (var prevRow = 0; prevRow < curRow; prevRow++) {
         if (board[prevRow] == curColumn) return false;
         if (Abs (board[prevRow] - curColumn) == Abs (prevRow - curRow)) return false;
      }
      return true;
   }

   // Checks if the provided solution symmetric to other found solution
   static bool IsBoardSymmetry (int[] solution) {
      var temp = solution;
      for (var i = 0; i < 4; i++) {
         temp = RotateSolution (temp);
         if (Exists (temp) || Exists ([.. temp.Reverse ()])) return true;
      }
      return false;
   }
   static bool Exists (int[] solution) => validSoln.Any (x => x.SequenceEqual (solution));

   // Rotates the solution by 90 degree
   static int[] RotateSolution (int[] solution) {
      var tempSoln = new int[boardSize];
      for (var i = 0; i < boardSize; i++) {
         tempSoln[solution[i]] = boardSize - 1 - i;
      }
      return tempSoln;
   }

   // Prints the solution
   static void PrintBoard (int[] solution) {
      for (var i = 0; i < boardSize; i++) {
         Write (i == 0 ? "┌" : "├");
         for (var j = 0; j < boardSize; j++)
            Write ($"───{((j < boardSize - 1) ? ((i == 0) ? "┬" : "┼") : ((i == 0) ? "┐\n" : "┤\n"))}");
         for (var k = 0; k < boardSize; k++) {
            Write ($"│ {((k == solution[i]) ? "♛" : " ")} ");
         }
         Write ("│\n");
      }
      Write ("└");
      for (var l = 0; l < boardSize; l++) {
         Write ($"───{((l < boardSize - 1) ? "┴" : "┘")}");
      }
   }
}
