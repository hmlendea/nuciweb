using System;
using System.Linq;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

using NUnit.Framework;

namespace NuciWeb.ArchitectureTests
{
    [TestFixture]
    public sealed class TestSourceConventionTests
    {
        [TestCase("NuciWeb.UnitTests")]
        [TestCase("NuciWeb.ArchitectureTests")]
        public static void GivenTestSources_WhenInspected_ThenFixturesAndCasesUseNUnitConventions(
            string project)
        {
            string[] names = ArchitectureResources.Names($"Sources/{project}/");
            int fixtureCount = 0;

            Assert.That(names, Is.Not.Empty);

            foreach (string name in names)
            {
                SyntaxNode root = CSharpSyntaxTree
                    .ParseText(ArchitectureResources.Read(name))
                    .GetRoot();

                foreach (ClassDeclarationSyntax type in root.DescendantNodes()
                    .OfType<ClassDeclarationSyntax>())
                {
                    if (!type.Identifier.ValueText.EndsWith("Tests", StringComparison.Ordinal))
                    {
                        continue;
                    }

                    fixtureCount++;
                    Assert.That(type.Modifiers.Any(SyntaxKind.SealedKeyword), Is.True, name);
                    Assert.That(
                        type.AttributeLists.SelectMany(static list => list.Attributes)
                            .Select(static attribute => attribute.Name.ToString()),
                        Does.Contain("TestFixture"),
                        name);

                    MethodDeclarationSyntax[] tests = type.Members
                        .OfType<MethodDeclarationSyntax>()
                        .Where(static method => method.Modifiers.Any(SyntaxKind.PublicKeyword))
                        .ToArray();

                    Assert.That(tests, Is.Not.Empty, name);

                    foreach (MethodDeclarationSyntax test in tests)
                    {
                        string[] attributes = test.AttributeLists
                            .SelectMany(static list => list.Attributes)
                            .Select(static attribute => attribute.Name.ToString())
                            .ToArray();

                        Assert.That(
                            test.Identifier.ValueText,
                            Does.Match("^Given.+_When.+_Then.+$"),
                            name);
                        Assert.That(
                            attributes,
                            Has.Some.EqualTo("Test").Or.EqualTo("TestCase"),
                            name);
                        Assert.That(
                            test.ParameterList.Parameters.Count,
                            Is.LessThanOrEqualTo(7),
                            name);

                        if (attributes.Contains("TestCase"))
                        {
                            Assert.That(
                                attributes.Count(
                                    static attribute => attribute == "TestCase"),
                                Is.GreaterThanOrEqualTo(2),
                                name);
                        }
                    }
                }
            }

            Assert.That(
                fixtureCount,
                Is.GreaterThan(0),
                $"{project}: no NUnit fixtures were checked.");
        }
    }
}
