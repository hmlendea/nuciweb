using System;
using System.Linq;
using System.Xml.Linq;

using NUnit.Framework;

namespace NuciWeb.ArchitectureTests
{
    [TestFixture]
    public sealed class ProjectConventionTests
    {
        [TestCase("NuciWeb")]
        [TestCase("NuciWeb.ArchitectureTests")]
        [TestCase("NuciWeb.UnitTests")]
        public static void GivenProject_WhenInspected_ThenCompilerPolicyIsExplicit(
            string project)
        {
            XElement root = XElement.Parse(
                ArchitectureResources.Read($"Projects/{project}.csproj"));

            Assert.That(root.Name.LocalName, Is.EqualTo("Project"));
            Assert.That(root.Attribute("Sdk")?.Value, Is.EqualTo("Microsoft.NET.Sdk"));
            AssertProperty(root, "TargetFramework", "net10.0");
            AssertProperty(root, "RootNamespace", project);
            AssertProperty(root, "ImplicitUsings", "disable");
            AssertProperty(root, "LangVersion", "latest");
            AssertProperty(root, "Nullable", "enable");

            string[] packages = [.. root.Descendants("PackageReference")
                .Select(static reference => reference.Attribute("Include")?.Value)
                .OfType<string>()];

            Assert.That(
                packages,
                Is.Ordered.Using<string>(StringComparer.OrdinalIgnoreCase),
                project);
        }

        [Test]
        public static void GivenProductionProject_WhenInspected_ThenItHasNoExternalReferencesOrFriends()
        {
            XElement root = XElement.Parse(
                ArchitectureResources.Read("Projects/NuciWeb.csproj"));

            Assert.That(root.Descendants("PackageReference"), Is.Empty);
            Assert.That(root.Descendants("ProjectReference"), Is.Empty);
            Assert.That(root.Descendants("Reference"), Is.Empty);
            Assert.That(root.Descendants("InternalsVisibleTo"), Is.Empty);
            AssertProperty(root, "IsPackable", "true");
        }

        [TestCase("NuciWeb.ArchitectureTests")]
        [TestCase("NuciWeb.UnitTests")]
        public static void GivenTestProject_WhenInspected_ThenItIsNotPackagedAndReferencesOnlyProduction(
            string project)
        {
            XElement root = XElement.Parse(
                ArchitectureResources.Read($"Projects/{project}.csproj"));
            string[] references = [.. root.Descendants("ProjectReference")
                .Select(
                    static reference => reference.Attribute("Include")?.Value
                        .Replace('\\', '/'))
                .OfType<string>()];

            AssertProperty(root, "IsTestProject", "true");
            AssertProperty(root, "ExcludeFromCodeCoverage", "true");
            AssertProperty(root, "IsPackable", "false");
            Assert.That(references, Is.EqualTo(new[] { "../NuciWeb/NuciWeb.csproj" }));
        }

        private static void AssertProperty(XElement root, string name, string expected)
            => Assert.That(
                root.Descendants(name).Select(static property => property.Value),
                Is.EqualTo(new[] { expected }),
                $"{name} must be declared exactly once as {expected}.");
    }
}
