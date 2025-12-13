
using NUnit.Framework;
using SafeVault.Web.Services;

namespace SafeVault.Tests;

[TestFixture]
public class SecurityTests
{
    [Test]
    public void Sanitize_Removes_Script_Tags()
    {
        var input = "<script>alert(1)</script>";
        var output = AuthService.Sanitize(input);
        Assert.False(output.Contains("<script>"));
    }

    [Test]
    public void Sanitize_Allows_Normal_Text()
    {
        var input = "admin' OR '1'='1";
        var output = AuthService.Sanitize(input);
        Assert.True(output.Contains("admin"));
    }
}
