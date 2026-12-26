namespace Motion.Interpreter.Lexemes;

public sealed record Token(TokenType Type, string Text, SourcePosition Position);
