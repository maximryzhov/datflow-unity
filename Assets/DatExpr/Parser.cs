using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;

namespace DatExpr
{
    public class Parser
    {
        private readonly IList<Token> _tokens;
        private int _idx = 0;

        public Parser(IList<Token> tokens)
        {
            _tokens = tokens ?? throw new ArgumentNullException(nameof(tokens));
        }

        public static Expr Parse(string input)
        {
            var tokenizer = new Tokenizer(input);
            var toks = tokenizer.Tokenize();
            var p = new Parser((IList<Token>)toks);
            var expr = p.ParseExpression();
            p.Expect(TokenType.EOF);
            return expr;
        }

        private Token Peek() => _tokens[_idx];
        private Token Next()
        {
            var t = _tokens[_idx];
            _idx = Math.Min(_idx + 1, _tokens.Count - 1);
            return t;
        }

        private bool Match(TokenType ttype, out Token tok)
        {
            tok = Peek();
            if (tok.Type == ttype)
            {
                Next();
                return true;
            }
            return false;
        }

        private bool CheckOperator(string op)
        {
            var t = Peek();
            return t.Type == TokenType.Operator && t.Value == op;
        }

        private Token Expect(TokenType type)
        {
            var t = Peek();
            if (t.Type != type)
            {
                throw new ParseException($"Expected {type}, got {t.Type} ('{t.Value}')", t.Pos);
            }
            return Next();
        }

        // Entry point
        public Expr ParseExpression()
        {
            return ParseAssignment();
        }

        // assignment: IDENT "=" assignment | conditional
        // support compound ops: += -= *= /=
        private Expr ParseAssignment()
        {
            var left = ParseLogicalOr();

            // Only allow assignment if next token is an assignment operator
            var t = Peek();
            if (t.Type == TokenType.Operator &&
                (t.Value == "=" || t.Value == "+=" || t.Value == "-=" || t.Value == "*=" || t.Value == "/="))
            {
                var opTok = Next(); // consume operator
                // left must be a variable (not e.g. a computed expression)
                Console.WriteLine(left);
                if (left is VariableExpr varExpr)
                {
                    var right = ParseAssignment(); // right-associative
                    return new AssignmentExpr(varExpr, opTok.Value, right, opTok.Pos);
                }
                else
                {
                    throw new ParseException($"Left-hand side of assignment must be a variable", left.Pos);
                }
            }

            return left;
        }

        // logical OR: and ('||' and)*
        private Expr ParseLogicalOr()
        {
            var left = ParseLogicalAnd();
            while (CheckOperator("||"))
            {
                var op = Next();
                var right = ParseLogicalAnd();
                left = new BinaryExpr(left, op.Value, right, op.Pos);
            }
            return left;
        }

        // logical AND: equality ('&&' equality)*
        private Expr ParseLogicalAnd()
        {
            var left = ParseEquality();
            while (CheckOperator("&&"))
            {
                var op = Next();
                var right = ParseEquality();
                left = new BinaryExpr(left, op.Value, right, op.Pos);
            }
            return left;
        }

        // equality: comparison (("==" | "!=") comparison)*
        private Expr ParseEquality()
        {
            var left = ParseComparison();
            while (true)
            {
                if (CheckOperator("==") || CheckOperator("!="))
                {
                    var op = Next();
                    var right = ParseComparison();
                    left = new BinaryExpr(left, op.Value, right, op.Pos);
                }
                else break;
            }
            return left;
        }

        // comparison: additive ( ("<" | ">" | "<=" | ">=") additive )*
        private Expr ParseComparison()
        {
            var left = ParseAdditive();
            while (true)
            {
                if (CheckOperator("<") || CheckOperator(">") || CheckOperator("<=") || CheckOperator(">="))
                {
                    var op = Next();
                    var right = ParseAdditive();
                    left = new BinaryExpr(left, op.Value, right, op.Pos);
                }
                else break;
            }
            return left;
        }

        // additive: multiplicative ( ("+" | "-") multiplicative )*
        private Expr ParseAdditive()
        {
            var left = ParseMultiplicative();
            while (true)
            {
                if (CheckOperator("+") || CheckOperator("-"))
                {
                    var op = Next();
                    var right = ParseMultiplicative();
                    left = new BinaryExpr(left, op.Value, right, op.Pos);
                }
                else break;
            }
            return left;
        }

        // multiplicative: unary ( ("*" | "/") unary )*
        private Expr ParseMultiplicative()
        {
            var left = ParseUnary();
            while (true)
            {
                if (CheckOperator("*") || CheckOperator("/"))
                {
                    var op = Next();
                    var right = ParseUnary();
                    left = new BinaryExpr(left, op.Value, right, op.Pos);
                }
                else break;
            }
            return left;
        }

        // unary: ("!" | "-") unary | primary
        private Expr ParseUnary()
        {
            if (CheckOperator("!"))
            {
                var op = Next();
                var right = ParseUnary();
                return new UnaryExpr(op.Value, right, op.Pos);
            }
            if (CheckOperator("-"))
            {
                var op = Next();
                var right = ParseUnary();
                return new UnaryExpr(op.Value, right, op.Pos);
            }
            return ParsePrimary();
        }

        // primary: NUMBER | STRING | TRUE | FALSE | VARIABLE | IDENTIFIER "(" args? ")" | "(" expression ")"
        private Expr ParsePrimary()
        {
            var t = Peek();

            if (t.Type == TokenType.Number)
            {
                Next();
                if (double.TryParse(t.Value, out var d))
                    return new NumberExpr(d, t.Pos);
                else
                    throw new ParseException($"Invalid number literal '{t.Value}'", t.Pos);
            }

            if (t.Type == TokenType.String)
            {
                Next();
                var val = Unquote(t.Value);
                return new StringExpr(val, t.Pos);
            }

            if (t.Type == TokenType.True)
            {
                Next();
                return new BoolExpr(true, t.Pos);
            }

            if (t.Type == TokenType.False)
            {
                Next();
                return new BoolExpr(false, t.Pos);
            }

            if (t.Type == TokenType.Variable)
            {
                Next();
                return new VariableExpr(t.Value, t.Pos);
            }

            if (t.Type == TokenType.Identifier)
            {
                // collect path: id(.id)*
                var path = new List<string>();
                path.Add(t.Value);
                Next();

                while (Peek().Type == TokenType.Dot)
                {
                    Next(); // skip '.'

                    if (Peek().Type != TokenType.Identifier)
                        throw new ParseException($"Expected identifier after '.' at position {Peek().Pos}");

                    path.Add(Peek().Value);
                    Next();
                }

                if (Peek().Type == TokenType.LParen)
                {
                    Next(); // consume '('
                    var args = new List<Expr>();

                    if (Peek().Type != TokenType.RParen)
                    {
                        while (true)
                        {
                            args.Add(ParseExpression());

                            if (Peek().Type == TokenType.Comma)
                            {
                                Next(); // consume comma
                                continue;
                            }
                            break;
                        }
                    }

                    if (Peek().Type != TokenType.RParen)
                        throw new ParseException("Expected ')' after arguments");

                    Next(); // consume ')'

                    return new CallExpr(path, args, t.Pos);
                }

                // Not a call, just a variable (but only single name, no dot)
                if (path.Count > 1)
                    throw new ParseException("Dotted identifiers are only valid for calls");

                return new VariableExpr(path[0], t.Pos);
            }

            if (t.Type == TokenType.LParen)
            {
                Next();
                var inner = ParseExpression();
                Expect(TokenType.RParen);
                return inner;
            }

            throw new ParseException($"Unexpected token '{t.Value}' of type {t.Type}", t.Pos);
        }

        private static string Unquote(string s)
        {
            if (s.Length >= 2 && (s[0] == '"' && s[^1] == '"' || s[0] == '\'' && s[^1] == '\''))
            {
                var inner = s.Substring(1, s.Length - 2);
                // simple unescape for common escapes
                return Regex.Unescape(inner);
            }
            return s;
        }
    }
}
