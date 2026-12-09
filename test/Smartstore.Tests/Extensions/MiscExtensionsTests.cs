using NUnit.Framework;
using Smartstore.Test.Common;
using Smartstore.Test.Common.Stubs;

namespace Smartstore.Tests.Extensions;

[TestFixture]
public class MiscExtensionsTests
{
    [Test]
    [Ignore("Restored in milestone 2: MiscExtensions.IsNullOrDefault<T>(this T?) extension")]
    public void Can_check_IsNullOrDefault()
    {
        int? x1 = null;
        x1.IsNullOrDefault().ShouldBeTrue();

        int? x2 = 0;
        x2.IsNullOrDefault().ShouldBeTrue();

        int? x3 = 1;
        x3.IsNullOrDefault().ShouldBeFalse();
    }
}
