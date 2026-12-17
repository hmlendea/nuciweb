using System.Linq;
using System.Xml.Linq;

using NUnit.Framework;

namespace NuciWeb.ArchitectureTests
{
    [TestFixture]
    public sealed class SolutionConventionTests
    {
        [Test]
        public static void GivenSolution_WhenInspected_ThenProjectsUseTheDocumentedStructure()
        {
            XDocument solution = XDocument.Parse(
                ArchitectureResources.Read("Projects/NuciWeb.slnx"));
            XElement root = solution.Elements().Single();
            XElement[] projects = [.. root.Elements()];

            Assert.That(solution.Declaration, Is.Null);
            Assert.That(root.Name.LocalName, Is.EqualTo("Solution"));
            Assert.That(root.Attributes(), Is.Empty);
            Assert.That(
                projects.Select(static project => project.Name.LocalName),
                Is.All.EqualTo("Project"));
            Assert.That(
                projects.Select(static project => project.Attribute("Path")?.Value),
                Is.EqualTo(new[]
                {
                    "NuciWeb/NuciWeb.csproj",
                    "NuciWeb.ArchitectureTests/NuciWeb.ArchitectureTests.csproj",
                    "NuciWeb.UnitTests/NuciWeb.UnitTests.csproj"
                }));

            foreach (XElement project in projects)
            {
                Assert.That(
                    project.Attributes().Select(
                        static attribute => attribute.Name.LocalName),
                    Is.EqualTo(new[] { "Path" }));
            }
        }
    }
}
