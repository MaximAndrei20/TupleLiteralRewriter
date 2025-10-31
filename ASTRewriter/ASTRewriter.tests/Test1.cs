using ASTRewriter; 
using FluentAssertions;


[TestClass]
public class TupleLiteralRewriterTests
{
    [TestMethod]
    public void Test_SimpleVarDecl()
    {
        // Input AST: var x = (1, 2);
        var input = new Block(new Stmt[]
        {
            new VarDecl("x", new TupleLiteral(new Expr[] { new Num("1"), new Num("2") }))
        });

        // Expected AST: var x = new MyTuple(1, 2);
        var expected = new Block(new Stmt[]
        {
            new VarDecl("x", new NewExpr("MyTuple", new Expr[] { new Num("1"), new Num("2") }))
        });
        
        var result = TupleLiteralRewriter.Rewrite(input, "MyTuple");
        
        result.Should().BeEquivalentTo(expected);
    }

    [TestMethod]
    public void Test_NestedTuple()
    {
        // Input AST: return (1, (a, 3));
        var input = new Block(new Stmt[]
        {
            new Return(new TupleLiteral(new Expr[]
            {
                new Num("1"),
                new TupleLiteral(new Expr[] { new Id("a"), new Num("3") })
            }))
        });

        // Expected AST: return new GenTuple(1, new GenTuple(a, 3));
        var expected = new Block(new Stmt[]
        {
            new Return(new NewExpr("GenTuple", new Expr[]
            {
                new Num("1"),
                new NewExpr("GenTuple", new Expr[] { new Id("a"), new Num("3") })
            }))
        });
        
        var result = TupleLiteralRewriter.Rewrite(input, "GenTuple");
        
        result.Should().BeEquivalentTo(expected);
    }

    [TestMethod]
    public void Test_NoChange()
    {
        // Input AST: 
        // var y = 10;
        // return y;
        var input = new Block(new Stmt[]
        {
            new VarDecl("y", new Num("10")),
            new Return(new Id("y"))
        });

        // Expected: Should be identical to input
        var expected = new Block(new Stmt[]
        {
            new VarDecl("y", new Num("10")),
            new Return(new Id("y"))
        });
        
        var result = TupleLiteralRewriter.Rewrite(input, "MyTuple");
        
        result.Should().BeEquivalentTo(expected);
    }

    [TestMethod]
    public void Test_NestedBlock()
    {
        // Input AST:
        // {
        //   var z = (1);
        //   {
        //     return (z, 2);
        //   }
        // }
        var input = new Block(new Stmt[]
        {
            new VarDecl("z", new TupleLiteral(new Expr[] { new Num("1") })),
            new Block(new Stmt[]
            {
                new Return(new TupleLiteral(new Expr[] { new Id("z"), new Num("2") }))
            })
        });

        // Expected AST:
        // {
        //   var z = new MyTuple(1);
        //   {
        //     return new MyTuple(z, 2);
        //   }
        // }
        var expected = new Block(new Stmt[]
        {
            new VarDecl("z", new NewExpr("MyTuple", new Expr[] { new Num("1") })),
            new Block(new Stmt[]
            {
                new Return(new NewExpr("MyTuple", new Expr[] { new Id("z"), new Num("2") }))
            })
        });
        
        var result = TupleLiteralRewriter.Rewrite(input, "MyTuple");
        
        result.Should().BeEquivalentTo(expected);
    }

    [TestMethod]
    public void Test_TupleInsideNewExpr()
    {
        // Input AST: var x = new OtherType((1, 2));
        var input = new Block(new Stmt[]
        {
            new VarDecl("x", new NewExpr("OtherType", new Expr[]
            {
                new TupleLiteral(new Expr[] { new Num("1"), new Num("2") })
            }))
        });

        // Expected AST: var x = new OtherType(new MyTuple(1, 2));
        var expected = new Block(new Stmt[]
        {
            new VarDecl("x", new NewExpr("OtherType", new Expr[]
            {
                new NewExpr("MyTuple", new Expr[] { new Num("1"), new Num("2") })
            }))
        });
        
        var result = TupleLiteralRewriter.Rewrite(input, "MyTuple");

        result.Should().BeEquivalentTo(expected);
    }
}