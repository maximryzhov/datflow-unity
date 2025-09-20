using System.Collections.Generic;

namespace DatExpr
{
    public abstract class Expr
    {
        public int Pos { get; set; }
    }

    public class NumberExpr : Expr
    {
        public double Value { get; }
        public NumberExpr(double v, int pos) { Value = v; Pos = pos; }
        public override string ToString() => Value.ToString();
    }

    public class StringExpr : Expr
    {
        public string Value { get; }
        public StringExpr(string v, int pos) { Value = v; Pos = pos; }
        public override string ToString() => $"\"{Value}\"";
    }

    public class BoolExpr : Expr
    {
        public bool Value { get; }
        public BoolExpr(bool v, int pos) { Value = v; Pos = pos; }
        public override string ToString() => Value ? "true" : "false";
    }

    public class VariableExpr : Expr
    {
        public string Name { get; }
        public VariableExpr(string name, int pos) { Name = name; Pos = pos; }
        public override string ToString() => Name;
    }

    public class UnaryExpr : Expr
    {
        public string Op { get; }
        public Expr Right { get; }
        public UnaryExpr(string op, Expr right, int pos) { Op = op; Right = right; Pos = pos; }
        public override string ToString() => $"({Op}{Right})";
    }

    public class BinaryExpr : Expr
    {
        public Expr Left { get; }
        public string Op { get; }
        public Expr Right { get; }
        public BinaryExpr(Expr l, string op, Expr r, int pos) { Left = l; Op = op; Right = r; Pos = pos; }
        public override string ToString() => $"({Left} {Op} {Right})";
    }

    // Assignment node (supports =, +=, -=, *=, /=). Left must be variable.
    public class AssignmentExpr : Expr
    {
        public VariableExpr Target { get; }
        public string Op { get; } // "=", "+=", ...
        public Expr Value { get; }
        public AssignmentExpr(VariableExpr target, string op, Expr value, int pos) { Target = target; Op = op; Value = value; Pos = pos; }
        public override string ToString() => $"({Target.Name} {Op} {Value})";
    }

    // Methods
    public class CallExpr : Expr
    {
        public List<string> Path { get; }
        public List<Expr> Arguments { get; }

        public CallExpr(List<string> path, List<Expr> args, int pos)
        {
            Path = path;
            Arguments = args;
            Pos = pos;
        }

        public override string ToString() =>
            $"{string.Join(".", Path)}({string.Join(", ", Arguments)})";
    }
}
