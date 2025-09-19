using System;

namespace DatExpr
{
    public static class Helpers
    {
        public static bool IsNumber(object o)
        {
            return o is sbyte || o is byte || o is short || o is ushort ||
                   o is int || o is uint || o is long || o is ulong ||
                   o is float || o is double || o is decimal;
        }

        public static double ToDouble(object o)
        {
            if (o == null) return 0.0;
            if (o is double d) return d;
            if (o is float f) return (double)f;
            if (o is int i) return i;
            if (o is long l) return l;
            if (o is decimal dec) return (double)dec;
            if (o is string s && double.TryParse(s, out var ds)) return ds;
            if (o is bool b) return b ? 1.0 : 0.0;
            throw new EvalException($"Cannot convert value '{o}' to number");
        }

        public static bool ToBool(object o)
        {
            if (o == null) return false;
            if (o is bool b) return b;
            if (IsNumber(o)) return ToDouble(o) != 0.0;
            if (o is string s) return !string.IsNullOrEmpty(s);
            return true; // fallback: treat objects as true
        }

        public static string ToStringVal(object o)
        {
            if (o == null) return "";
            return o switch
            {
                string s => s,
                bool b => b ? "true" : "false",
                _ => Convert.ToString(o, System.Globalization.CultureInfo.InvariantCulture)
            };
        }

        public static object CombineAdd(object left, object right, int pos)
        {
            if (left is string || right is string)
            {
                return ToStringVal(left) + ToStringVal(right);
            }
            return ToDouble(left) + ToDouble(right);
        }
    }
}
