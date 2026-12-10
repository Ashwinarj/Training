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
   static void Main () {
      WriteLine ($"{"Test Case",-23} {"TryParse",-23} {"DoubleParser",-23}");
      string?[] test_cases = ["3.05", "1e309", "abc", "-007.50", "NaN",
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
      DoubleParser.Parse ("12345678901234567890123");
      foreach (var test in test_cases)
         PrintParseComparison (test);
   }
   /// <summary>
   /// Parses the input with double.TryParse and DoubleParser.Parse,
   /// then prints both results (green if they matches and red if not)
   /// </summary>
   static void PrintParseComparison (string? input) {
      double expected = double.TryParse (input, out double value) ? value : double.NaN,
         actual = DoubleParser.Parse (input);
      ForegroundColor = expected.Equals (actual) ? ConsoleColor.Green : ConsoleColor.Red;
      WriteLine ($"{input,-23} {expected,-23} {actual,-23}");
      ResetColor ();
   }
}
#endregion

#region class DoubleParser ------------------------------------------------------------------------
class DoubleParser {
   #region Methods --------------------------------------------------
   public static double Parse (string? input) => DoParse (input);
   #endregion

   #region Implementation -------------------------------------------
   /// <summary> Parses a string into double </summary>
   static double DoParse (string? input) {
      ulong parsed = new ();
      int num_sign = 1, exp_sign = 1, exponent = 0, scale = 0, digitCount = 0;
      bool hasSeenDigit = false, hasSeenExponentDigit = false;
      input = input?.Trim ();
      if (string.IsNullOrEmpty (input) || input == "") return double.NaN;
      int pos = 0;
      if (input[pos] is '+' or '-') {
         num_sign = input[pos] == '+' ? 1 : -1;
         pos++;
      }
      while (pos < input.Length &&
         (input[pos] is >= '0' and <= '9' ||
         (hasSeenDigit && input[pos] == ','))) {
         if (input[pos] == ',') { pos++; continue; }
         if (digitCount < 19) {
            parsed = parsed * 10 + (ulong)(input[pos++] - '0');
            digitCount++;
         } else { scale++; pos++; }
         hasSeenDigit = true;
      }
      if (pos < input.Length && input[pos] == '.') {
         while (++pos < input.Length && input[pos] >= '0' && input[pos] <= '9') {
            if (digitCount < 19) {
               parsed = parsed * 10 + (ulong)(input[pos] - '0');
               digitCount++;
               scale--;
            }
            hasSeenDigit = true;
         }
      }
      if (pos < input.Length && input[pos] is 'e' or 'E') {
         if (++pos < input.Length && input[pos] is '+' or '-') {
            exp_sign = input[pos] == '+' ? 1 : -1;
            pos++;
         }
         while (pos < input.Length && input[pos] is >= '0' and <= '9') {
            exponent = exponent * 10 + (input[pos++] - '0');
            hasSeenExponentDigit = true;
         }
         if (!hasSeenExponentDigit || !hasSeenDigit) return double.NaN;
      }
      if (pos != input.Length || !hasSeenDigit) return double.NaN;
      exponent = (exp_sign * exponent) + scale;
      return num_sign * Scale10 (parsed, exponent);
   }
   /// <summary> Multiplies the value by 10 raised to the given exponent. </summary>
   static double Scale10 (double value, int exponent) {
      if (exponent > 308) {
         value *= Pow (10, 308);
         exponent -= 308;
      } else if (exponent < -308) {
         value /= Pow (10, 308);
         exponent += 308;
      }
      return exponent >= 0 ? value * Pow (10, exponent) : value / Pow (10, -exponent);
   }
   #endregion
}
#endregion