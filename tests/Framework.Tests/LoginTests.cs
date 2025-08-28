using NUnit.Framework;
using Framework.Core;
using Framework.Business.Models;
using Framework.Business.Flows;
using FluentAssertions;

namespace Framework.Tests
{
    [TestFixture]
    public class LoginTests : TestBase
    {
        [Test]
        public void Login_WithValidCredentials_NavigatesToDashboard()
        {
            var user = new UserModel("admin", "password");
            var flow = new LoginFlow(DriverFactory.Driver);

            flow.LoginAs(user);

            // Simple verification - adjust according to your app
            DriverFactory.Driver.Url.Should().Contain("dashboard");
        }
    }
}
