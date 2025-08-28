using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using System;
namespace Framework.Core
{
    public static class DriverFactory
    {
        [ThreadStatic]
        private static IWebDriver? _driver;

        public static IWebDriver Driver => _driver ??= InitDriver();

        private static IWebDriver InitDriver()
        {
            var options = new ChromeOptions();
            options.AddArgument("--start-maximized");
            options.AddArgument("--disable-gpu");
            // headless switch can be added via config
            return new ChromeDriver(options);
        }

        public static void QuitDriver()
        {
            try
            {
                _driver?.Quit();
                _driver?.Dispose();
            }
            catch (Exception) { /* ignore */ }
            finally
            {
                _driver = null;
            }
        }
    }
}
