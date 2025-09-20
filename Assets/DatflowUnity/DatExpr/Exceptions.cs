

using System;

namespace DatExpr {

    public class ParseException : Exception
    {
        public int Position { get; }
        public ParseException(string message, int pos = -1) : base($"{message} at pos {pos}")
        {
            Position = pos;
        }
    }

    public class EvalException : Exception
    {
        public int Position { get; }
        public EvalException(string message, int pos = -1) : base(message) { Position = pos; }
    }
    public class ContextException : Exception
    {

        public ContextException(string message) : base(message)
        {
        }
    }

}
