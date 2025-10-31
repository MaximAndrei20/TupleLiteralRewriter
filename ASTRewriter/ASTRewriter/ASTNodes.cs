using System;
using System.Collections.Generic;

public abstract record Expr;
public sealed record Id(string Name) : Expr;
public sealed record Num(string Text) : Expr;
public sealed record TupleLiteral(IReadOnlyList<Expr> Elements) : Expr;
public sealed record NewExpr(string TypeName, IReadOnlyList<Expr> Args) : Expr;

public abstract record Stmt;
public sealed record VarDecl(string Name, Expr Init) : Stmt;
public sealed record Return(Expr Value) : Stmt;
public sealed record Block(IReadOnlyList<Stmt> Statements) : Stmt;