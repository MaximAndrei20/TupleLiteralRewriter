# AST Rewriter Task

A C# project that recursively traverses an Abstract Syntax Tree (AST) to rewrite `TupleLiteral` nodes into `NewExpr` nodes.

This solution demonstrates:
* Recursive AST traversal (visitor pattern) on immutable records
* Clean project structure (Core Library + Test Project)
* Unit testing with **FluentAssertions** for deep, structural object comparison

## 🚀 How to Run & Test

1.  Open `TupleRewriterSolution.sln` in **Visual Studio 2022** or **JetBrains Rider**.
2.  Build the solution to restore all dependencies.
3.  Open the **Test Explorer** (`Test > Test Explorer` in VS or the `Unit Tests` window in Rider).
4.  Click **"Run All Tests"**.
