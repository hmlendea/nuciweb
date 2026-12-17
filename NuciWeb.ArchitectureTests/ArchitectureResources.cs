using System;
using System.IO;
using System.Linq;
using System.Reflection;

namespace NuciWeb.ArchitectureTests
{
    internal static class ArchitectureResources
    {
        private static readonly Assembly assembly = typeof(ArchitectureResources).Assembly;

        internal static string[] Names(string prefix)
            => [.. assembly.GetManifestResourceNames()
                .Where(name => name.StartsWith(prefix, StringComparison.Ordinal))
                .OrderBy(static name => name, StringComparer.Ordinal)];

        internal static string Read(string name)
        {
            using Stream? stream = assembly.GetManifestResourceStream(name);

            if (stream is null)
            {
                throw new InvalidOperationException(
                    $"Required architecture input is missing: {name}");
            }

            using StreamReader reader = new(stream);

            return reader.ReadToEnd();
        }
    }
}
