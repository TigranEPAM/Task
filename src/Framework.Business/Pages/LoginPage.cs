using OpenQA.Selenium;
using Framework.Core;
namespace Framework.Business.Pages
{
    public class LoginPage : BasePage
    {
        private readonly By _username = By.Id("username");
        private readonly By _password = By.Id("password");
        private readonly By _loginButton = By.CssSelector("button[type='submit']");

        public LoginPage(IWebDriver driver) : base(driver) { }

        public void EnterUsername(string username) => WaitForElement(_username).SendKeys(username);
        public void EnterPassword(string password) => WaitForElement(_password).SendKeys(password);
        public void ClickLogin() => WaitForElement(_loginButton).Click();

        public void Login(string username, string password)
        {
            EnterUsername(username);
            EnterPassword(password);
            ClickLogin();
        }
    }
}
