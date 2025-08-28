using NUnit.Framework;
using Framework.Core;
using System.IO;
using Microsoft.Extensions.Configuration;

namespace Framework.Core
{
    public abstract class TestBase
    {
        protected string BaseUrl { get; private set; } = string.Empty;

        [OneTimeSetUp]
        public void OneTimeSetup()
        {
            var config = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile(Path.Combine("..","..","..","Config","appsettings.json"), optional: false)
                .Build();

            BaseUrl = config["BaseUrl"] ?? string.Empty;
        }

        [SetUp]
        public void Setup()
        {
            DriverFactory.Driver.Navigate().GoToUrl(BaseUrl);
        }

        [TearDown]
        public void TearDown()
        {
            DriverFactory.QuitDriver();
        }
    }
}
