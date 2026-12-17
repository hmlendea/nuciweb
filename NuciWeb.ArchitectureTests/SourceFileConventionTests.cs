using System;
using System.IO;
using System.Linq;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

using NUnit.Framework;

namespace NuciWeb.ArchitectureTests
{
    [TestFixture]
    public sealed class SourceFileConventionTests
    {
        [TestCase("NuciWeb")]
        [TestCase("NuciWeb.UnitTests")]
        [TestCase("NuciWeb.ArchitectureTests")]
        public static void GivenProjectSources_WhenInspected_ThenFilesContainOneMatchingType(
            string project)
        {
            string[] names = ArchitectureResources.Names($"Sources/{project}/");

            Assert.That(
                names,
                Is.Not.Empty,
                $"{project}: required handwritten sources are missing.");

            foreach (string name in names)
            {
                SyntaxNode root = CSharpSyntaxTree
                    .ParseText(ArchitectureResources.Read(name))
                    .GetRoot();
                SyntaxNode[] declarations = root.DescendantNodes()
                    .Where(
                        static node => node is BaseTypeDeclarationSyntax ||
                            node is DelegateDeclarationSyntax)
                    .ToArray();

                Assert.That(
                    declarations,
                    Has.Length.EqualTo(1),
                    $"{name}: exactly one type is required.");

                SyntaxToken identifier = declarations[0].ChildTokens()
                    .Single(static token => token.IsKind(SyntaxKind.IdentifierToken));

                Assert.That(
                    identifier.ValueText,
                    Is.EqualTo(Path.GetFileNameWithoutExtension(name)),
                    name);
                Assert.That(
                    root.DescendantNodes().OfType<GlobalStatementSyntax>(),
                    Is.Empty,
                    name);
                Assert.That(
                    root.DescendantNodes()
                        .OfType<BaseNamespaceDeclarationSyntax>()
                        .Select(static item => item.Name.ToString()),
                    Is.EqualTo(new[] { project }),
                    $"{name}: namespace must correspond to its project.");
            }
        }

        [Test]
        public static void GivenProductionSources_WhenInspected_ThenPublicMembersHaveXmlSummaries()
        {
            string[] names = ArchitectureResources.Names("Sources/NuciWeb/");

            Assert.That(names, Is.Not.Empty);

            foreach (string name in names)
            {
                SyntaxNode root = CSharpSyntaxTree
                    .ParseText(ArchitectureResources.Read(name))
                    .GetRoot();
                MemberDeclarationSyntax[] members = root.DescendantNodes()
                    .OfType<MemberDeclarationSyntax>()
                    .Where(static member => member.Modifiers.Any(SyntaxKind.PublicKeyword))
                    .ToArray();

                Assert.That(members, Is.Not.Empty, name);

                foreach (MemberDeclarationSyntax member in members)
                {
                    XmlElementSyntax[] summaries = member.GetLeadingTrivia()
                        .Select(static trivia => trivia.GetStructure())
                        .OfType<DocumentationCommentTriviaSyntax>()
                        .SelectMany(
                            static comment => comment.Content.OfType<XmlElementSyntax>())
                        .Where(
                            static element =>
                                element.StartTag.Name.LocalName.ValueText == "summary")
                        .ToArray();

                    Assert.That(
                        summaries,
                        Has.Length.EqualTo(1),
                        $"{name}: public members require a summary.");
                    Assert.That(
                        summaries[0].Content.ToFullString().Trim(),
                        Is.Not.Empty,
                        name);
                }
            }
        }

        [Test]
        public static void GivenProductionSources_WhenInspected_ThenDeclarationsUseExplicitTypesAndNamespaces()
        {
            string[] names = ArchitectureResources.Names("Sources/NuciWeb/");

            Assert.That(names, Is.Not.Empty);

            foreach (string name in names)
            {
                SyntaxNode root = CSharpSyntaxTree
                    .ParseText(ArchitectureResources.Read(name))
                    .GetRoot();

                Assert.That(
                    root.DescendantNodes()
                        .OfType<FileScopedNamespaceDeclarationSyntax>(),
                    Is.Empty,
                    name);
                Assert.That(
                    root.DescendantNodes().OfType<ConditionalExpressionSyntax>(),
                    Is.Empty,
                    name);
                Assert.That(
                    root.DescendantNodes().OfType<TupleTypeSyntax>(),
                    Is.Empty,
                    name);
                Assert.That(
                    root.DescendantNodes().OfType<TupleExpressionSyntax>(),
                    Is.Empty,
                    name);
                Assert.That(
                    root.DescendantNodes()
                        .OfType<VariableDeclarationSyntax>()
                        .Where(static item => item.Type.IsVar),
                    Is.Empty,
                    $"{name}: explicit variable types are required.");
                Assert.That(
                    root.DescendantNodes()
                        .OfType<ParameterListSyntax>()
                        .Where(static parameters => parameters.Parameters.Count > 7),
                    Is.Empty,
                    $"{name}: members accept at most seven parameters.");
            }
        }
    }
}
