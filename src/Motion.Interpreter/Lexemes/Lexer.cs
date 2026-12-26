using System.Globalization;
using System.Text;

namespace Motion.Interpreter.Lexemes;

public sealed class Lexer
{
    private static readonly Dictionary<string, TokenType> Keywords = new()
    {
        ["array"] = TokenType.Array,
        ["bool"] = TokenType.Bool,
        ["else"] = TokenType.Else,
        ["false"] = TokenType.False,
        ["for"] = TokenType.For,
        ["func"] = TokenType.Func,
        ["if"] = TokenType.If,
        ["int"] = TokenType.Int,
        ["print"] = TokenType.Print,
        ["read"] = TokenType.Read,
        ["return"] = TokenType.Return,
        ["string"] = TokenType.StringKeyword,
        ["struct"] = TokenType.Struct,
        ["true"] = TokenType.True,
        ["var"] = TokenType.Var,
        ["while"] = TokenType.While,
    };

    private readonly string _text;
    private int _position;
    private int _line;
    private int _column;

    public Lexer(string text)
    {
        _text = text ?? throw new ArgumentNullException(nameof(text));
        _line = 1;
        _column = 1;
    }

    public SourcePosition Position => new(_line, _column);

    public Token ParseToken()
    {
        if (!SkipWhitespaceAndComments())
        {
            return new Token(TokenType.Error, "/*", Position);
        }

        if (IsEnd())
        {
            return new Token(TokenType.EndOfFile, string.Empty, Position);
        }

        SourcePosition start = Position;
        char current = Peek();

        if (IsIdentifierStart(current))
        {
            return ReadIdentifierOrKeyword(start);
        }

        if (char.IsAsciiDigit(current))
        {
            return ReadNumber(start);
        }

        if (current == '"')
        {
            return ReadString(start);
        }

        return ReadOperatorOrPunctuation(start);
    }

    private char Peek(int offset = 0)
    {
        int index = _position + offset;
        return index < _text.Length ? _text[index] : '\0';
    }

    private void Advance()
    {
        if (_position >= _text.Length)
        {
            return;
        }

        if (_text[_position] == '\n')
        {
            _line++;
            _column = 1;
        }
        else
        {
            _column++;
        }

        _position++;
    }

    private bool IsEnd() => _position >= _text.Length;

    private bool SkipWhitespaceAndComments()
    {
        while (!IsEnd())
        {
            char current = Peek();

            if (current is ' ' or '\t' or '\r' or '\n')
            {
                Advance();
                continue;
            }

            if (current == '/' && Peek(1) == '*')
            {
                if (!SkipBlockComment())
                {
                    return false;
                }

                continue;
            }

            break;
        }

        return true;
    }

    private bool SkipBlockComment()
    {
        Advance();
        Advance();

        while (!IsEnd())
        {
            if (Peek() == '*' && Peek(1) == '/')
            {
                Advance();
                Advance();
                return true;
            }

            Advance();
        }

        return false;
    }

    private Token ReadIdentifierOrKeyword(SourcePosition start)
    {
        int begin = _position;

        while (!IsEnd() && IsIdentifierPart(Peek()))
        {
            Advance();
        }

        string text = _text[begin.._position];
        TokenType type = Keywords.TryGetValue(text, out TokenType keyword) ? keyword : TokenType.Identifier;
        return new Token(type, text, start);
    }

    private Token ReadNumber(SourcePosition start)
    {
        int begin = _position;

        while (!IsEnd() && char.IsAsciiDigit(Peek()))
        {
            Advance();
        }

        bool isFloat = false;
        if (!IsEnd() && Peek() == '.' && char.IsAsciiDigit(Peek(1)))
        {
            isFloat = true;
            Advance();

            while (!IsEnd() && char.IsAsciiDigit(Peek()))
            {
                Advance();
            }
        }

        string text = _text[begin.._position];
        if (!isFloat && !IsValidIntegerLiteral(text))
        {
            return new Token(TokenType.Error, text, start);
        }

        return new Token(isFloat ? TokenType.Float : TokenType.Integer, text, start);
    }

    private static bool IsValidIntegerLiteral(string text)
    {
        if (text.Length > 1 && text[0] == '0')
        {
            return false;
        }

        return uint.TryParse(text, NumberStyles.None, CultureInfo.InvariantCulture, out uint value)
            && value <= int.MaxValue;
    }

    private Token ReadString(SourcePosition start)
    {
        StringBuilder value = new();
        bool hasError = false;

        Advance();

        while (!IsEnd())
        {
            char current = Peek();

            if (current == '\n')
            {
                return new Token(TokenType.Error, value.ToString(), start);
            }

            if (current == '\\')
            {
                Advance();

                if (IsEnd())
                {
                    return new Token(TokenType.Error, value.ToString(), start);
                }

                char escaped = Peek();
                switch (escaped)
                {
                    case '\\':
                        value.Append('\\');
                        break;
                    case '"':
                        value.Append('"');
                        break;
                    case 'n':
                        value.Append('\n');
                        break;
                    case 't':
                        value.Append('\t');
                        break;
                    default:
                        hasError = true;
                        break;
                }

                Advance();
                continue;
            }

            if (current == '"')
            {
                Advance();
                return new Token(hasError ? TokenType.Error : TokenType.String, value.ToString(), start);
            }

            value.Append(current);
            Advance();
        }

        return new Token(TokenType.Error, value.ToString(), start);
    }

    private Token ReadOperatorOrPunctuation(SourcePosition start)
    {
        char current = Peek();
        Advance();

        switch (current)
        {
            case '+':
                return new Token(TokenType.Plus, "+", start);
            case '-':
                return new Token(TokenType.Minus, "-", start);
            case '*':
                return new Token(TokenType.Star, "*", start);
            case '/':
                return new Token(TokenType.Slash, "/", start);
            case '%':
                return new Token(TokenType.Percent, "%", start);
            case '(':
                return new Token(TokenType.LeftParen, "(", start);
            case ')':
                return new Token(TokenType.RightParen, ")", start);
            case '{':
                return new Token(TokenType.LeftBrace, "{", start);
            case '}':
                return new Token(TokenType.RightBrace, "}", start);
            case '[':
                return new Token(TokenType.LeftBracket, "[", start);
            case ']':
                return new Token(TokenType.RightBracket, "]", start);
            case ',':
                return new Token(TokenType.Comma, ",", start);
            case ';':
                return new Token(TokenType.Semicolon, ";", start);
            case ':':
                return new Token(TokenType.Colon, ":", start);
            case '.':
                return new Token(TokenType.Dot, ".", start);
            case '=':
                if (!IsEnd() && Peek() == '=')
                {
                    Advance();
                    return new Token(TokenType.Equal, "==", start);
                }

                return new Token(TokenType.Assign, "=", start);
            case '!':
                if (!IsEnd() && Peek() == '=')
                {
                    Advance();
                    return new Token(TokenType.NotEqual, "!=", start);
                }

                return new Token(TokenType.Not, "!", start);
            case '<':
                if (!IsEnd() && Peek() == '=')
                {
                    Advance();
                    return new Token(TokenType.LessOrEqual, "<=", start);
                }

                return new Token(TokenType.Less, "<", start);
            case '>':
                if (!IsEnd() && Peek() == '=')
                {
                    Advance();
                    return new Token(TokenType.GreaterOrEqual, ">=", start);
                }

                return new Token(TokenType.Greater, ">", start);
            case '&':
                if (!IsEnd() && Peek() == '&')
                {
                    Advance();
                    return new Token(TokenType.And, "&&", start);
                }

                return new Token(TokenType.Error, "&", start);
            case '|':
                if (!IsEnd() && Peek() == '|')
                {
                    Advance();
                    return new Token(TokenType.Or, "||", start);
                }

                return new Token(TokenType.Error, "|", start);
            default:
                return new Token(TokenType.Error, current.ToString(), start);
        }
    }

    private static bool IsIdentifierStart(char c) => c is '_' || char.IsAsciiLetter(c);

    private static bool IsIdentifierPart(char c) => c is '_' || char.IsAsciiLetterOrDigit(c);
}
