using System;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;

using ArchUnitNET.Domain;
using ArchUnitNET.Fluent;
using ArchUnitNET.NUnit;

using ArchLoader = ArchUnitNET.Loader.ArchLoader;
using Assembly = System.Reflection.Assembly;

using NUnit.Framework;

using static ArchUnitNET.Fluent.ArchRuleDefinition;

namespace NuciWeb.ArchitectureTests
{
    [TestFixture]
    public sealed class DependencyBoundaryTests
    {
        private static readonly Assembly productionAssembly =
            typeof(Select).Assembly;

        private static readonly Architecture architecture = new ArchLoader()
            .LoadAssemblies(productionAssembly)
            .Build();

        [Test]
        public static void GivenProductionAssembly_WhenInspected_ThenUtilitiesArePublicStaticAndStateless()
        {
            Type[] types = productionAssembly.GetExportedTypes();

            Assert.That(
                types,
                Is.EquivalentTo([typeof(Select), typeof(HtmlAttributeNames)]));

            foreach (Type type in types)
            {
                Assert.That(type.Namespace, Is.EqualTo("NuciWeb"), type.FullName);
                Assert.That(type.IsAbstract && type.IsSealed, Is.True, type.FullName);
                Assert.That(
                    type.GetFields(
                        BindingFlags.Public | BindingFlags.NonPublic |
                        BindingFlags.Instance | BindingFlags.Static |
                        BindingFlags.DeclaredOnly),
                    Is.Empty,
                    $"{type.FullName}: utilities must not retain state.");
                Assert.That(type.GetEvents(), Is.Empty, type.FullName);
            }
        }

        [Test]
        public static void GivenAttributeNames_WhenDependenciesAreChecked_ThenTheyDoNotDependOnSelectors()
        {
            IObjectProvider<IType> attributes = Types().That()
                .HaveFullName(typeof(HtmlAttributeNames).FullName);
            IObjectProvider<IType> selectors = Types().That()
                .HaveFullName(typeof(Select).FullName);

            Assert.That(attributes.GetObjects(architecture).Count(), Is.EqualTo(1));
            Assert.That(selectors.GetObjects(architecture).Count(), Is.EqualTo(1));

            Types().That().Are(attributes)
                .Should().NotDependOnAny(selectors)
                .Because(
                    "attribute names are independent; " +
                    "only Select may depend on HtmlAttributeNames")
                .Check(architecture);
        }

        [Test]
        public static void GivenProductionAssembly_WhenReferencesAreChecked_ThenOnlyFrameworkAssembliesAreUsed()
        {
            AssemblyName[] references = productionAssembly.GetReferencedAssemblies();

            Assert.That(references, Is.Not.Empty);
            Assert.That(
                references.Select(static reference => reference.Name),
                Is.All.Matches<string>(
                    static name => name == "System.Runtime" ||
                        name == "System.Private.CoreLib"),
                "The selector library must remain independent of test, browser, " +
                "and infrastructure assemblies.");
            Assert.That(
                productionAssembly.GetCustomAttributes<InternalsVisibleToAttribute>(),
                Is.Empty);
        }
    }
}
