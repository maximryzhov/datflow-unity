using System.Collections.Generic;
using System.Text.RegularExpressions;

namespace DatExpr
{
    // --- Tokenizer --------------------------------------------------------
    public enum TokenType
    {
        Number,
        String,
        True,
        False,
        Variable,
        Identifier,
        Operator,
        LParen,
        RParen,
        Comma,
        EOF,
        Dot,
        Null
    }

    public class Token
    {
        public TokenType Type { get; }
        public string Value { get; }
        public int Pos { get; }

        public Token(TokenType type, string value, int pos)
        {
            Type = type;
            Value = value;
            Pos = pos;
        }

        public override string ToString() => $"Token({Type}, '{Value}', {Pos})";
    }

    public class Tokenizer
    {
        private static readonly (TokenType type, string pattern)[] tokenSpecs = new[]
        {
            (TokenType.Number,     @"\d+(\.\d+)?"),
            (TokenType.String,     @"([""'])(?:\\.|(?!\1).)*\1"),
            (TokenType.True,       @"\btrue\b"),
            (TokenType.False,      @"\bfalse\b"),

            (TokenType.Variable,   @"\$[a-zA-Z_][a-zA-Z0-9_]*"),
            (TokenType.Identifier, @"[a-zA-Z_][a-zA-Z0-9_]*"),
            (TokenType.LParen,     @"\("),
            (TokenType.RParen,     @"\)"),
            (TokenType.Comma,      @","),
            (TokenType.Null,       @"[ \t\r\n]+"), // skip whitespace
            (TokenType.Dot,        @"\."),
            // operators includes compound assignment, comparison, logical and unary not
            (TokenType.Operator,   @"\+=|-=|\*=|/=|==|!=|<=|>=|\|\||&&|!|[+\-*/=<>]"),

        };

        private readonly string _input;
        private readonly List<Token> _tokens = new();
        private int _pos = 0;

        private static readonly Regex[] _regexes;

        static Tokenizer()
        {
            _regexes = new Regex[tokenSpecs.Length];
            for (int i = 0; i < tokenSpecs.Length; i++)
            {
                _regexes[i] = new Regex("^" + tokenSpecs[i].pattern, RegexOptions.Compiled);
            }
        }

        public Tokenizer(string input)
        {
            _input = input ?? "";
        }

        public IReadOnlyList<Token> Tokenize()
        {
            while (_pos < _input.Length)
            {
                bool matched = false;
                for (int i = 0; i < tokenSpecs.Length; i++)
                {
                    var (type, _) = tokenSpecs[i];
                    var regex = _regexes[i];
                    var slice = _input.Substring(_pos);
                    var m = regex.Match(slice);
                    if (m.Success)
                    {
                        matched = true;
                        var text = m.Value;
                        if (type != TokenType.Null)
                        {
                            _tokens.Add(new Token(type, text, _pos));
                        }
                        _pos += text.Length;
                        break;
                    }
                }

                if (!matched)
                {
                    throw new ParseException($"Unexpected character '{_input[_pos]}'", _pos);
                }
            }

            _tokens.Add(new Token(TokenType.EOF, string.Empty, _pos));
            return _tokens;
        }
    }

}
