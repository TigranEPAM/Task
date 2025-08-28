using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using System;
namespace Framework.Core
{
    public abstract class BasePage
    {
        protected IWebDriver Driver { get; }
        protected WebDriverWait Wait { get; }

        protected BasePage(IWebDriver driver, TimeSpan? timeout = null)
        {
            Driver = driver;
            Wait = new WebDriverWait(driver, timeout ?? TimeSpan.FromSeconds(10));
        }

        protected IWebElement WaitForElement(By by) => Wait.Until(d => d.FindElement(by));
    }
}
