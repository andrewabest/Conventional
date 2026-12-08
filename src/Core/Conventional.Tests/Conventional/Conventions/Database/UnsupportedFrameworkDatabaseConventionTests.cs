#if !NET8_0_OR_GREATER
using System;
using FluentAssertions;
using NUnit.Framework;

namespace Conventional.Tests.Conventional.Conventions.Database
{
    // Note: Frameworks older than .NET 8 resolve Conventional's netstandard2.0 build, which has no SQL client.
    public class UnsupportedFrameworkDatabaseConventionTests
    {
        [Test]
        public void DatabaseConventions_ThrowPlatformNotSupported()
        {
            Action action = () => TheDatabase
                .WithConnectionString("Server=.;Database=Conventional")
                .MustConformTo(Convention.AllTablesMustHaveAClusteredIndex);

            action.ShouldThrow<PlatformNotSupportedException>();
        }
    }
}
#endif
