// ------------------------------------------------------------------------------------------------
// Training ~ A training program for new joinees at Metamation, Batch- July 2026.
// Copyright (c) Trumpf Metamation India.
// ------------------------------------------------------------------------------------------------
// Program.cs
// Parse string into double
// ------------------------------------------------------------------------------------------------
using static System.Console;
using static System.Math;

namespace A07;

#region class Program -----------------------------------------------------------------------------
class Program {
   static void Main (string[] args) {
      WriteLine ($"{"Test Case",-23} {"TryParse",-23} {"DoubleParser",-23}");
      string?[] test_cases = test_cases = ["3.05", "1e309", "abc", "-007.50", "NaN",
         "45.6", "1,2,3", "e3","-89", "12345678901", "56.", ",5", "0x1A", "1e0", "7e+", "-0",
         "  7. 89  ", "1.7976931348623157e308", "١٢", "1ee3", "0.1", "+9.81", "50%", "hello",
         "1e-22", "41E5", "-e3", "4 e3", "Infinity", "007", "4..5", "1,000.5", "5e-324",
         "-.5E-2", "7f", "", "9223372036854775807", "-.4", "1e.3", "inf", "35xyz",
         "0e5", "1.5e22", "++6", "1,000", "2.675", "E", "$25", "3e4.5", "1E-0", "23 ",
         "2147483647", "..8", "1e+-3", "00.5", "1e1,0", ".5e2", "1/2", "5E2", "-0.0", "1e99999",
         " ", "3.14159265358979", "+e3", "9m", "5b.6", "2e", "9-", "-1e309", "１２",
         "12345678901234567890123", "0.75", "1e3e3", "1.1", "nan", "1,,2", "5.e3",
         "(8)", "1e-23", "+34", "-6.5", ".", "1e308", "-nan", "1_000", "1e00", "45 67", "000.000",
         "6.3E-4", "0.000001", ".,5", "2e 3", ".e3", "1e22", "xyz35", "-", "9e-",
         "123.456", "3d", "8,", "3 4", "0.30000000000000004", "1e-400", "- 19", "2147483648",
         "99999999999999999999", "1.2.3", "3.7e2", "0", "1e--3", "1.5e-23", " 98", "+.9",
         "NAN", "1.2.3e4", "2e4", "8+", "6 .5", "6.02e23", null, " 61 ", ".25", "--3", "  4.56  ",
         "+", "7", "0.2", "+0", "1e+05", "-0e-5", "0000", "0.3", "9.99", "123e23", "-.0"];

      foreach (var test in test_cases) {
         WriteLine ($"{test,-23} " +
            $"{(double.TryParse (test, out double value) ? value : double.NaN),-23} " +
            $"{DoubleParser.Parse (test),-23}");
      }
   }
}
#endregion

#region class DoubleParser ------------------------------------------------------------------------
class DoubleParser {
   #region Methods --------------------------------------------------
   public static double Parse (string? input) => DoParse (input);
   #endregion

   #region Implementation -------------------------------------------
   static double DoParse (string? input) {
      double parsed = new ();
      int num_sign = 1, exp_sign = 1, exponent = 0;
      double divisor = 1;
      bool seenDigit = false, seenExponentDigit = false;
      input = input?.Trim ();
      if (string.IsNullOrEmpty (input) || input == "") return double.NaN;
      int pos = 0;
      if (input[pos] is '+' or '-') {
         num_sign = input[pos] == '+' ? 1 : -1;
         pos++;
      }
      while (pos < input.Length &&
         (input[pos] is >= '0' and <= '9' ||
         (seenDigit && input[pos] == ','))) {
         if (input[pos] == ',') { pos++; continue; }
         parsed = parsed * 10 + (input[pos++] - '0');
         seenDigit = true;
      }
      if (pos < input.Length && input[pos] == '.') {
         while (++pos < input.Length && input[pos] >= '0' && input[pos] <= '9') {
            parsed = parsed + (input[pos] - '0') / (divisor *= 10);
            seenDigit = true;
         }
      }
      if (pos < input.Length && input[pos] is 'e' or 'E') {
         if (++pos < input.Length && input[pos] is '+' or '-') {
            exp_sign = input[pos] == '+' ? 1 : -1;
            pos++;
         }
         while (pos < input.Length && input[pos] is >= '0' and <= '9') {
            exponent = exponent * 10 + (input[pos++] - '0');
            seenExponentDigit = true;
         }
         if (!seenExponentDigit || !seenDigit) return double.NaN;
      }
      if (pos != input.Length || !seenDigit) return double.NaN;
      parsed = num_sign * (exp_sign == 1 ? parsed * Math.Pow (10, exponent) : parsed / Math.Pow (10, exponent));
      return parsed;
   }
   #endregion

   #region Private Data ---------------------------------------------
   #endregion
}
#endregion