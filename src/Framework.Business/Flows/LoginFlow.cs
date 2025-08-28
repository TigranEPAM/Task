using Framework.Business.Pages;
using OpenQA.Selenium;
using Framework.Business.Models;

namespace Framework.Business.Flows
{
    public class LoginFlow
    {
        private readonly LoginPage _loginPage;
        public LoginFlow(IWebDriver driver) => _loginPage = new LoginPage(driver);

        public void LoginAs(UserModel user) => _loginPage.Login(user.Username, user.Password);
    }
}
