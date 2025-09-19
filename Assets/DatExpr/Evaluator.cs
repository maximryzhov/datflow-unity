using System;

namespace DatExpr
{
    public class Evaluator
    {
        private readonly EvalContext _context;

        public Evaluator(EvalContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }

        // Evaluates an expression and returns an object: double, bool, string, or function-return value
        public object Evaluate(Expr expr)
        {
            switch (expr)
            {
                case NumberExpr n:
                    {
                        if (n.Value != Math.Truncate(n.Value)) return (float)n.Value;
                        else return (int)n.Value;
                    }
                case BoolExpr b: return b.Value;
                case StringExpr s: return s.Value;
                case VariableExpr v: return EvalVariable(v);
                case UnaryExpr u: return EvalUnary(u);
                case BinaryExpr b: return EvalBinary(b);
                case AssignmentExpr a: return EvalAssignment(a);
                case CallExpr c: return EvalMethod(c);
                default:
                    throw new EvalException($"Unknown expression node {expr?.GetType().Name}");
            }
        }

        private object EvalVariable(VariableExpr v)
        {
            var name = v.Name;
            if (string.IsNullOrEmpty(name)) return null;

            // If variable starts with $, require lookup
            if (name[0] == '$')
            {
                var key = name.Substring(1);
                _context.TryGetVariable(key, out var val);
                return val;
            }
            else
            {
                // otherwise treat as bareword string literal
                return name;
            }
        }

        public object EvalMethod(CallExpr call)
        {
            Delegate func;
            string funcName;

            // dotted path: library.method
            if (call.Path.Count > 1)
            {
                var libName = call.Path[0];
                var methodName = call.Path[1];
                funcName = $"{libName}.{methodName}";
                _context.TryGetLibraryMethod(libName, methodName, out func);
            }
            else // global function
            {
                funcName = call.Path[0];
                _context.TryGetMethod(funcName, out func);                 
            }

            // Automatically match parameters
            var method = func.Method;
            var parameters = method.GetParameters();
            if (call.Arguments.Count != parameters.Length)
                throw new ArgumentException($"Function '{funcName}' expects {parameters.Length} arguments");

            var convertedArgs = new object[call.Arguments.Count];
            for (int i = 0; i < call.Arguments.Count; i++)
            {
                convertedArgs[i] = Evaluate(call.Arguments[i]);
            }
            // TODO: a small performance tweak to replace DynamicInvoke with a cached delegate call,
            // which is slightly faster in hot loops but keeps it generic
            return func.DynamicInvoke(convertedArgs);
        }

        private object EvalUnary(UnaryExpr u)
        {
            var right = Evaluate(u.Right);

            switch (u.Op)
            {
                case "!":
                    return !Helpers.ToBool(right);
                case "-":
                    return -Helpers.ToDouble(right);
                default:
                    throw new EvalException($"Unknown unary operator '{u.Op}'", u.Pos);
            }
        }

        private object EvalBinary(BinaryExpr b)
        {
            var left = Evaluate(b.Left);
            var right = Evaluate(b.Right);
            var op = b.Op;

            // Arithmetic
            if (op == "+" || op == "-" || op == "*" || op == "/")
            {
                // If either operand is a string and op == "+", do concatenation
                if (op == "+" && (left is string || right is string))
                {
                    return Helpers.ToStringVal(left) + Helpers.ToStringVal(right);
                }

                var ln = Helpers.ToDouble(left);
                var rn = Helpers.ToDouble(right);

                return op switch
                {
                    "+" => ln + rn,
                    "-" => ln - rn,
                    "*" => ln * rn,
                    "/" => rn == 0 ? throw new EvalException("Division by zero", b.Pos) : ln / rn,
                    _ => throw new EvalException($"Unknown arithmetic operator '{op}'", b.Pos)
                };
            }

            // Comparisons
            if (op == "==" || op == "!=" || op == "<" || op == ">" || op == "<=" || op == ">=")
            {
                // Try numeric comparison first if both are numeric-ish
                if (Helpers.IsNumber(left) && Helpers.IsNumber(right))
                {
                    var ln = Helpers.ToDouble(left);
                    var rn = Helpers.ToDouble(right);
                    var result = op switch
                    {
                        "==" => ln == rn,
                        "!=" => ln != rn,
                        "<" => ln < rn,
                        ">" => ln > rn,
                        "<=" => ln <= rn,
                        ">=" => ln >= rn,
                        _ => throw new EvalException($"Unknown comparison '{op}'", b.Pos)
                    };
                    return result;
                }

                // Otherwise compare as strings or booleans
                if (left is bool lb && right is bool rb)
                {
                    return op switch
                    {
                        "==" => lb == rb,
                        "!=" => lb != rb,
                        _ => throw new EvalException($"Operator '{op}' not supported for booleans", b.Pos)
                    };
                }

                // compare as strings
                var ls = Helpers.ToStringVal(left);
                var rs = Helpers.ToStringVal(right);
                var cmp = string.Compare(ls, rs, StringComparison.Ordinal);
                return op switch
                {
                    "==" => cmp == 0,
                    "!=" => cmp != 0,
                    "<" => cmp < 0,
                    ">" => cmp > 0,
                    "<=" => cmp <= 0,
                    ">=" => cmp >= 0,
                    _ => throw new EvalException($"Unknown comparison '{op}'", b.Pos)
                };
            }

            // Logical
            if (op == "&&" || op == "||")
            {
                var lv = Helpers.ToBool(left);
                if (op == "&&")
                {
                    if (!lv) return false;
                    return Helpers.ToBool(right);
                }
                else
                {
                    if (lv) return true;
                    return Helpers.ToBool(right);
                }
            }

            throw new EvalException($"Unsupported binary operator '{op}'", b.Pos);
        }

        private object EvalAssignment(AssignmentExpr a)
        {
            var varName = a.Target.Name;
            if (string.IsNullOrEmpty(varName))
                throw new EvalException("Invalid assignment target", a.Pos);

            // Normalize name (strip $ if present)
            var key = varName[0] == '$' ? varName.Substring(1) : varName;

            // Evaluate right side
            var rVal = Evaluate(a.Value);

            // If plain "=", just set
            if (a.Op == "=")
            {
                _context.SetVariable(key, rVal);
                return rVal;
            }

            _context.TryGetVariable(key, out var curr);

            object result = a.Op switch
            {
                "+=" => Helpers.CombineAdd(curr, rVal, a.Pos),
                "-=" => Helpers.ToDouble(curr) - Helpers.ToDouble(rVal),
                "*=" => Helpers.ToDouble(curr) * Helpers.ToDouble(rVal),
                "/-=" => Helpers.ToDouble(rVal) != 0 ? Helpers.ToDouble(curr) / Helpers.ToDouble(rVal) : throw new EvalException("Division by zero in /=", a.Pos),
                _ => throw new EvalException($"Unsupported assignment operator '{a.Op}'", a.Pos)
            };


            _context.SetVariable(key, result);
            return result;
        }

    }
}
