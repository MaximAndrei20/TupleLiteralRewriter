namespace ASTRewriter
{
    public static class TupleLiteralRewriter
    {
        /// <summary>
        /// Replace tuple literals with 'new <typeName>(...)'.
        /// </summary>
        public static Block Rewrite(Block root, string typeName)
        {
            var newStatements = new List<Stmt>();

            foreach (var stmt in root.Statements)
            {
                newStatements.Add(RewriteStmt(stmt, typeName));
            }

            return new Block(newStatements);
        }

        // Helper function to rewrite a single Statement.
        private static Stmt RewriteStmt(Stmt stmt, string typeName)
        {
            return stmt switch
            {
                VarDecl decl => new VarDecl(decl.Name, RewriteExpr(decl.Init, typeName)),
                
                Return ret => new Return(RewriteExpr(ret.Value, typeName)),

                Block block => Rewrite(block, typeName),

                // Handle any other unknown (in this case, impossible) statement types
                _ => throw new NotSupportedException($"Statement type {stmt.GetType().Name} not supported.")
            };
        }

        // Helper function to rewrite a single Expression.
        private static Expr RewriteExpr(Expr expr, string typeName)
        {
            return expr switch
            {
                // 1. Find a TupleLiteral.
                // 2. Recursively rewrite all its elements.
                // 3. Return a NewExpr with the provided typeName and new elements.
                TupleLiteral tuple => new NewExpr(
                    typeName,
                    tuple.Elements.Select(e => RewriteExpr(e, typeName)).ToList()
                ),

                // A NewExpr isn't a tuple, but its arguments could be => must be rewritten
                NewExpr newExpr => new NewExpr(
                    newExpr.TypeName,
                    newExpr.Args.Select(arg => RewriteExpr(arg, typeName)).ToList()
                ),

                // Id and Num don't change.
                Id id => id,
                Num num => num,

                // Handle any other unknown expression types
                _ => throw new NotSupportedException($"Expression type {expr.GetType().Name} not supported.")
            };
        }
    }
}
