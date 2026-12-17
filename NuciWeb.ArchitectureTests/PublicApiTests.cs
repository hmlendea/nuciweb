using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

using NUnit.Framework;

namespace NuciWeb.ArchitectureTests
{
    [TestFixture]
    public sealed class PublicApiTests
    {
        private static readonly string[] publicApiBaseline =
        [
            "NuciWeb.HtmlAttributeNames",
            "NuciWeb.HtmlAttributeNames.Class : System.String { get; }",
            "NuciWeb.HtmlAttributeNames.Hyperlink : System.String { get; }",
            "NuciWeb.HtmlAttributeNames.Id : System.String { get; }",
            "NuciWeb.HtmlAttributeNames.Name : System.String { get; }",
            "NuciWeb.HtmlAttributeNames.Source : System.String { get; }",
            "NuciWeb.HtmlAttributeNames.Style : System.String { get; }",
            "NuciWeb.HtmlAttributeNames.Value : System.String { get; }",
            "NuciWeb.Select",
            "NuciWeb.Select.ByClass(System.String className) : System.String",
            "NuciWeb.Select.ByExactValue(System.String value) : System.String",
            "NuciWeb.Select.ById(System.String id) : System.String",
            "NuciWeb.Select.ByName(System.String name) : System.String",
            "NuciWeb.Select.ByPartialValue(System.String value) : System.String",
            "NuciWeb.Select.ByXPath(System.String xpath) : System.String"
        ];

        [Test]
        public static void GivenPublicApi_WhenComparedToVersion410_ThenExistingContractsArePreserved()
        {
            List<string> signatures = [];
            Type[] types = typeof(Select).Assembly.GetExportedTypes();

            Assert.That(types, Is.Not.Empty);

            foreach (Type type in types)
            {
                Assert.That(type.FullName, Is.Not.Null);
                signatures.Add(type.ToString());

                foreach (PropertyInfo property in type.GetProperties(
                    BindingFlags.Public | BindingFlags.Static | BindingFlags.DeclaredOnly))
                {
                    Assert.That(property.CanRead, Is.True);
                    Assert.That(property.CanWrite, Is.False);
                    signatures.Add(
                        $"{type.FullName}.{property.Name} : " +
                        $"{property.PropertyType} {{ get; }}");
                }

                foreach (MethodInfo method in type.GetMethods(
                    BindingFlags.Public | BindingFlags.Static | BindingFlags.DeclaredOnly)
                    .Where(static method => !method.IsSpecialName))
                {
                    string parameters = string.Join(
                        ", ",
                        method.GetParameters().Select(
                            static parameter =>
                                $"{parameter.ParameterType} {parameter.Name}"));

                    signatures.Add(
                        $"{type.FullName}.{method.Name}({parameters}) : " +
                        $"{method.ReturnType}");
                }
            }

            Assert.That(publicApiBaseline, Is.Not.Empty);
            Assert.That(
                signatures.OrderBy(static signature => signature, StringComparer.Ordinal),
                Is.EqualTo(
                    publicApiBaseline.OrderBy(
                        static signature => signature,
                        StringComparer.Ordinal)),
                "Public API changes require explicit contract review " +
                "and a versioned baseline.");
        }
    }
}
