using Motion.Interpreter.Lexemes;
using Xunit;

namespace Motion.Interpreter.UnitTests;

public class LexerTests
{
    [Fact]
    public void Empty_source_yields_end_of_file()
    {
        Lexer lexer = new(string.Empty);

        Token token = lexer.ParseToken();

        Assert.Equal(TokenType.EndOfFile, token.Type);
        Assert.Equal(string.Empty, token.Text);
    }

    [Theory]
    [InlineData("array", TokenType.Array)]
    [InlineData("bool", TokenType.Bool)]
    [InlineData("else", TokenType.Else)]
    [InlineData("false", TokenType.False)]
    [InlineData("for", TokenType.For)]
    [InlineData("func", TokenType.Func)]
    [InlineData("if", TokenType.If)]
    [InlineData("int", TokenType.Int)]
    [InlineData("print", TokenType.Print)]
    [InlineData("read", TokenType.Read)]
    [InlineData("return", TokenType.Return)]
    [InlineData("string", TokenType.StringKeyword)]
    [InlineData("struct", TokenType.Struct)]
    [InlineData("true", TokenType.True)]
    [InlineData("var", TokenType.Var)]
    [InlineData("while", TokenType.While)]
    public void Keywords_are_recognized(string text, TokenType expected)
    {
        Lexer lexer = new(text);

        Token token = lexer.ParseToken();

        Assert.Equal(expected, token.Type);
        Assert.Equal(text, token.Text);
    }

    [Theory]
    [InlineData("x", TokenType.Identifier)]
    [InlineData("foo", TokenType.Identifier)]
    [InlineData("foo123", TokenType.Identifier)]
    [InlineData("_private", TokenType.Identifier)]
    [InlineData("a_b_c", TokenType.Identifier)]
    [InlineData("varX", TokenType.Identifier)]
    public void Identifiers_are_recognized(string text, TokenType expected)
    {
        Lexer lexer = new(text);

        Token token = lexer.ParseToken();

        Assert.Equal(expected, token.Type);
        Assert.Equal(text, token.Text);
    }

    [Fact]
    public void Identifiers_are_case_sensitive()
    {
        Lexer lexer = new("Var");

        Token token = lexer.ParseToken();

        Assert.Equal(TokenType.Identifier, token.Type);
        Assert.Equal("Var", token.Text);
    }

    [Fact]
    public void Identifier_starting_with_underscore_and_digits()
    {
        Lexer lexer = new("_123");

        Token token = lexer.ParseToken();

        Assert.Equal(TokenType.Identifier, token.Type);
        Assert.Equal("_123", token.Text);
    }

    [Theory]
    [InlineData("0", "0")]
    [InlineData("123", "123")]
    [InlineData("42", "42")]
    public void Integer_literals_are_recognized(string text, string expected)
    {
        Lexer lexer = new(text);

        Token token = lexer.ParseToken();

        Assert.Equal(TokenType.Integer, token.Type);
        Assert.Equal(expected, token.Text);
    }

    [Theory]
    [InlineData("3.14", "3.14")]
    [InlineData("0.5", "0.5")]
    [InlineData("1.0", "1.0")]
    [InlineData("123.456", "123.456")]
    public void Float_literals_are_recognized(string text, string expected)
    {
        Lexer lexer = new(text);

        Token token = lexer.ParseToken();

        Assert.Equal(TokenType.Float, token.Type);
        Assert.Equal(expected, token.Text);
    }

    [Fact]
    public void Integer_followed_by_dot_and_identifier_stays_integer()
    {
        Lexer lexer = new("1.method");

        Token first = lexer.ParseToken();
        Token second = lexer.ParseToken();
        Token third = lexer.ParseToken();

        Assert.Equal(TokenType.Integer, first.Type);
        Assert.Equal("1", first.Text);
        Assert.Equal(TokenType.Dot, second.Type);
        Assert.Equal(".", second.Text);
        Assert.Equal(TokenType.Identifier, third.Type);
        Assert.Equal("method", third.Text);
    }

    [Theory]
    [InlineData("\"hello\"", "hello")]
    [InlineData("\"\"", "")]
    [InlineData("\"with spaces\"", "with spaces")]
    public void String_literals_are_recognized(string text, string expected)
    {
        Lexer lexer = new(text);

        Token token = lexer.ParseToken();

        Assert.Equal(TokenType.String, token.Type);
        Assert.Equal(expected, token.Text);
    }

    [Theory]
    [InlineData("\"a\\\\b\"", "a\\b")]
    [InlineData("\"a\\\"b\"", "a\"b")]
    [InlineData("\"a\\nb\"", "a\nb")]
    [InlineData("\"a\\tb\"", "a\tb")]
    public void String_escape_sequences_are_preserved_in_text(string text, string expected)
    {
        Lexer lexer = new(text);

        Token token = lexer.ParseToken();

        Assert.Equal(TokenType.String, token.Type);
        Assert.Contains(expected, token.Text, StringComparison.Ordinal);
    }

    [Fact]
    public void Unterminated_string_yields_error()
    {
        Lexer lexer = new("\"hello");

        Token token = lexer.ParseToken();

        Assert.Equal(TokenType.Error, token.Type);
        Assert.Equal("hello", token.Text);
    }

    [Fact]
    public void String_ending_with_backslash_yields_error()
    {
        Lexer lexer = new("\"abc\\");

        Token token = lexer.ParseToken();

        Assert.Equal(TokenType.Error, token.Type);
        Assert.Equal("abc", token.Text);
    }

    [Fact]
    public void String_with_newline_yields_error()
    {
        Lexer lexer = new("\"hello\nworld\"");

        Token token = lexer.ParseToken();

        Assert.Equal(TokenType.Error, token.Type);
        Assert.Equal("hello", token.Text);
    }

    [Fact]
    public void Invalid_escape_sequence_yields_error()
    {
        Lexer lexer = new("\"\\x\"");

        Token token = lexer.ParseToken();

        Assert.Equal(TokenType.Error, token.Type);
    }

    [Theory]
    [InlineData("+", TokenType.Plus)]
    [InlineData("-", TokenType.Minus)]
    [InlineData("*", TokenType.Star)]
    [InlineData("/", TokenType.Slash)]
    [InlineData("%", TokenType.Percent)]
    [InlineData("==", TokenType.Equal)]
    [InlineData("!=", TokenType.NotEqual)]
    [InlineData("<", TokenType.Less)]
    [InlineData(">", TokenType.Greater)]
    [InlineData("<=", TokenType.LessOrEqual)]
    [InlineData(">=", TokenType.GreaterOrEqual)]
    [InlineData("&&", TokenType.And)]
    [InlineData("||", TokenType.Or)]
    [InlineData("!", TokenType.Not)]
    [InlineData("=", TokenType.Assign)]
    public void Operators_are_recognized(string text, TokenType expected)
    {
        Lexer lexer = new(text);

        Token token = lexer.ParseToken();

        Assert.Equal(expected, token.Type);
        Assert.Equal(text, token.Text);
    }

    [Theory]
    [InlineData("(", TokenType.LeftParen)]
    [InlineData(")", TokenType.RightParen)]
    [InlineData("{", TokenType.LeftBrace)]
    [InlineData("}", TokenType.RightBrace)]
    [InlineData("[", TokenType.LeftBracket)]
    [InlineData("]", TokenType.RightBracket)]
    [InlineData(",", TokenType.Comma)]
    [InlineData(";", TokenType.Semicolon)]
    [InlineData(":", TokenType.Colon)]
    [InlineData(".", TokenType.Dot)]
    public void Punctuation_is_recognized(string text, TokenType expected)
    {
        Lexer lexer = new(text);

        Token token = lexer.ParseToken();

        Assert.Equal(expected, token.Type);
        Assert.Equal(text, token.Text);
    }

    [Theory]
    [InlineData(" ", 1, 2)]
    [InlineData("\t", 1, 2)]
    [InlineData("\n", 2, 1)]
    [InlineData("\r\n", 2, 1)]
    public void Whitespace_is_skipped(string whitespace, int expectedLine, int expectedColumn)
    {
        Lexer lexer = new($"{whitespace}42{whitespace}");

        Token token = lexer.ParseToken();

        Assert.Equal(TokenType.Integer, token.Type);
        Assert.Equal("42", token.Text);
        Assert.Equal(new SourcePosition(expectedLine, expectedColumn), token.Position);
    }

    [Fact]
    public void Lexer_tracks_position_across_multiple_lines()
    {
        Lexer lexer = new("func main()\n{\n    x;\n}");

        List<Token> tokens = ReadAllTokens(lexer);

        Assert.Equal(TokenType.Func, tokens[0].Type);
        Assert.Equal(new SourcePosition(1, 1), tokens[0].Position);
        Assert.Equal(TokenType.LeftBrace, tokens[4].Type);
        Assert.Equal(new SourcePosition(2, 1), tokens[4].Position);
        Assert.Equal(TokenType.Identifier, tokens[5].Type);
        Assert.Equal(new SourcePosition(3, 5), tokens[5].Position);
        Assert.Equal(TokenType.Semicolon, tokens[6].Type);
        Assert.Equal(new SourcePosition(3, 6), tokens[6].Position);
    }

    [Fact]
    public void Complete_program_is_tokenized()
    {
        Lexer lexer = new("""
                          func main() {
                              var x = 10;
                              if (x > 5) {
                                  print("Hello");
                              }
                          }
                          """);

        List<Token> tokens = ReadAllTokens(lexer);
        List<TokenType> expectedKinds =
        [
            TokenType.Func,
            TokenType.Identifier,
            TokenType.LeftParen,
            TokenType.RightParen,
            TokenType.LeftBrace,
            TokenType.Var,
            TokenType.Identifier,
            TokenType.Assign,
            TokenType.Integer,
            TokenType.Semicolon,
            TokenType.If,
            TokenType.LeftParen,
            TokenType.Identifier,
            TokenType.Greater,
            TokenType.Integer,
            TokenType.RightParen,
            TokenType.LeftBrace,
            TokenType.Print,
            TokenType.LeftParen,
            TokenType.String,
            TokenType.RightParen,
            TokenType.Semicolon,
            TokenType.RightBrace,
            TokenType.RightBrace,
            TokenType.EndOfFile,
        ];

        Assert.Equal(expectedKinds, tokens.Select(t => t.Type).ToList());
    }

    [Fact]
    public void Invalid_character_yields_error()
    {
        Lexer lexer = new("@");

        Token token = lexer.ParseToken();

        Assert.Equal(TokenType.Error, token.Type);
        Assert.Equal("@", token.Text);
    }

    [Theory]
    [InlineData("&")]
    [InlineData("|")]
    public void Single_ampersand_or_pipe_yields_error(string text)
    {
        Lexer lexer = new(text);

        Token token = lexer.ParseToken();

        Assert.Equal(TokenType.Error, token.Type);
        Assert.Equal(text, token.Text);
    }

    [Theory]
    [InlineData("01")]
    [InlineData("007")]
    public void Integer_with_leading_zero_yields_error(string text)
    {
        Lexer lexer = new(text);

        Token token = lexer.ParseToken();

        Assert.Equal(TokenType.Error, token.Type);
        Assert.Equal(text, token.Text);
    }

    [Fact]
    public void Block_comment_is_skipped()
    {
        Lexer lexer = new("/* comment */42");

        Token token = lexer.ParseToken();

        Assert.Equal(TokenType.Integer, token.Type);
        Assert.Equal("42", token.Text);
    }

    [Fact]
    public void Block_comment_can_span_multiple_lines()
    {
        Lexer lexer = new("/* line1\nline2 */x");

        Token token = lexer.ParseToken();

        Assert.Equal(TokenType.Identifier, token.Type);
        Assert.Equal("x", token.Text);
        Assert.Equal(new SourcePosition(2, 9), token.Position);
    }

    [Fact]
    public void Block_comments_do_not_nest()
    {
        Lexer lexer = new("/* outer /* inner */ still comment */ x");

        Token token = lexer.ParseToken();

        Assert.Equal(TokenType.Identifier, token.Type);
        Assert.Equal("still", token.Text);
    }

    [Fact]
    public void Unterminated_block_comment_yields_error()
    {
        Lexer lexer = new("/* never ends");

        Token token = lexer.ParseToken();

        Assert.Equal(TokenType.Error, token.Type);
        Assert.Equal("/*", token.Text);
    }

    [Fact]
    public void Comment_before_end_of_file_yields_end_of_file()
    {
        Lexer lexer = new("/* comment */");

        Token token = lexer.ParseToken();

        Assert.Equal(TokenType.EndOfFile, token.Type);
    }

    [Fact]
    public void Integer_out_of_int32_range_yields_error()
    {
        Lexer lexer = new("2147483648");

        Token token = lexer.ParseToken();

        Assert.Equal(TokenType.Error, token.Type);
        Assert.Equal("2147483648", token.Text);
    }

    [Fact]
    public void Max_int32_is_recognized()
    {
        Lexer lexer = new("2147483647");

        Token token = lexer.ParseToken();

        Assert.Equal(TokenType.Integer, token.Type);
        Assert.Equal("2147483647", token.Text);
    }

    private static List<Token> ReadAllTokens(Lexer lexer)
    {
        List<Token> tokens = [];

        while (true)
        {
            Token token = lexer.ParseToken();
            tokens.Add(token);

            if (token.Type == TokenType.EndOfFile)
            {
                break;
            }
        }

        return tokens;
    }
}
