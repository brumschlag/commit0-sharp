using System.Text;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace SkeletonGenerator;

internal static class Program
{
    private static readonly HashSet<string> SkipFileNames =
    [
        "NullableAttributes.cs",
        "MaybeNullWhenAttribute.cs",
        "INotificationHandler.cs",
    ];

    public static async Task<int> Main(string[] args)
    {
        if (args.Length is 0 or > 2)
        {
            Console.Error.WriteLine("Usage: SkeletonGenerator <source-directory> [--dry-run]");
            return 1;
        }

        string sourceDir = Path.GetFullPath(args[0]);
        bool dryRun = args.Length == 2 && args[1] == "--dry-run";

        if (!Directory.Exists(sourceDir))
        {
            Console.Error.WriteLine($"Directory not found: {sourceDir}");
            return 1;
        }

        int filesChanged = 0;
        int membersStubbed = 0;

        foreach (string file in Directory.EnumerateFiles(sourceDir, "*.cs", SearchOption.AllDirectories))
        {
            if (SkipFileNames.Contains(Path.GetFileName(file)))
            {
                continue;
            }

            string text = await File.ReadAllTextAsync(file);
            SyntaxTree tree = CSharpSyntaxTree.ParseText(text, path: file);
            var root = (CompilationUnitSyntax)await tree.GetRootAsync();

            var rewriter = new MethodStubber();
            CompilationUnitSyntax updated = (CompilationUnitSyntax)rewriter.Visit(root)!;
            if (rewriter.MembersStubbed == 0)
            {
                continue;
            }

            membersStubbed += rewriter.MembersStubbed;
            filesChanged++;

            if (dryRun)
            {
                Console.WriteLine($"Would update {file} ({rewriter.MembersStubbed} members)");
                continue;
            }

            string formatted = updated.NormalizeWhitespace().ToFullString();
            await File.WriteAllTextAsync(file, formatted, Encoding.UTF8);
            Console.WriteLine($"Updated {file} ({rewriter.MembersStubbed} members)");
        }

        Console.WriteLine(dryRun
            ? $"Dry run: {filesChanged} files, {membersStubbed} members would be stubbed."
            : $"Done: {filesChanged} files, {membersStubbed} members stubbed.");

        return 0;
    }
}

internal sealed class MethodStubber : CSharpSyntaxRewriter
{
    public int MembersStubbed { get; private set; }

    public override SyntaxNode? VisitMethodDeclaration(MethodDeclarationSyntax node)
    {
        if (ShouldSkip(node.Modifiers) || ContainsPreprocessorDirectives(node))
        {
            return base.VisitMethodDeclaration(node);
        }

        if (node.Body is not null)
        {
            MembersStubbed++;
            return node.WithBody(CreateMethodBody(node)).WithExpressionBody(null);
        }

        if (node.ExpressionBody is not null)
        {
            MembersStubbed++;
            return StubExpressionBody(node);
        }

        return base.VisitMethodDeclaration(node);
    }

    public override SyntaxNode? VisitAccessorDeclaration(AccessorDeclarationSyntax node)
    {
        if (node.Body is not null)
        {
            MembersStubbed++;
            return node.WithBody(CreateThrowBody()).WithExpressionBody(null);
        }

        if (node.ExpressionBody is not null)
        {
            MembersStubbed++;
            return node.WithExpressionBody(null).WithBody(CreateThrowBody()).WithSemicolonToken(default);
        }

        return base.VisitAccessorDeclaration(node);
    }

    public override SyntaxNode? VisitConstructorDeclaration(ConstructorDeclarationSyntax node)
    {
        if (ContainsPreprocessorDirectives(node))
        {
            return base.VisitConstructorDeclaration(node);
        }

        if (node.Body is not null && !node.Modifiers.Any(SyntaxKind.StaticKeyword))
        {
            MembersStubbed++;
            return node.WithBody(CreateThrowBody()).WithExpressionBody(null);
        }

        if (node.ExpressionBody is not null)
        {
            MembersStubbed++;
            return StubExpressionBody(node);
        }

        return base.VisitConstructorDeclaration(node);
    }

    private static bool ShouldSkip(SyntaxTokenList modifiers) =>
        modifiers.Any(SyntaxKind.AbstractKeyword)
        || modifiers.Any(SyntaxKind.ExternKeyword)
        || modifiers.Any(SyntaxKind.PartialKeyword);

    private static bool ContainsPreprocessorDirectives(SyntaxNode node)
    {
        string text = node.ToFullString();
        return text.Contains("#if", StringComparison.Ordinal)
            || text.Contains("#else", StringComparison.Ordinal)
            || text.Contains("#elif", StringComparison.Ordinal)
            || text.Contains("#endif", StringComparison.Ordinal);
    }

    private static T StubExpressionBody<T>(T node)
        where T : MemberDeclarationSyntax =>
        node switch
        {
            MethodDeclarationSyntax method => (T)(MemberDeclarationSyntax)method
                .WithExpressionBody(null)
                .WithBody(CreateMethodBody(method))
                .WithSemicolonToken(default),
            ConstructorDeclarationSyntax ctor => (T)(MemberDeclarationSyntax)ctor
                .WithExpressionBody(null)
                .WithBody(CreateThrowBody())
                .WithSemicolonToken(default),
            _ => node,
        };

    private static BlockSyntax CreateMethodBody(MethodDeclarationSyntax method)
    {
        if (IsAsyncIterator(method))
        {
            return SyntaxFactory.Block(
                SyntaxFactory.ParseStatement("await System.Threading.Tasks.Task.CompletedTask;"),
                SyntaxFactory.YieldStatement(SyntaxKind.YieldBreakStatement));
        }

        return CreateThrowBody();
    }

    private static bool IsAsyncIterator(MethodDeclarationSyntax method)
    {
        if (!method.Modifiers.Any(SyntaxKind.AsyncKeyword))
        {
            return false;
        }

        string returnType = method.ReturnType.ToString();
        return returnType.Contains("IAsyncEnumerable", StringComparison.Ordinal);
    }

    private static BlockSyntax CreateThrowBody() =>
        SyntaxFactory.Block(
            SyntaxFactory.ThrowStatement(
                SyntaxFactory.ObjectCreationExpression(
                        SyntaxFactory.ParseTypeName("System.NotImplementedException"))
                    .WithArgumentList(SyntaxFactory.ArgumentList())));
}
