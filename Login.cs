using System;
using System.Text;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using OpenQA.Selenium;
using OpenQA.Selenium.Firefox;
using OpenQA.Selenium.Support.UI;
using SeleniumExtras.WaitHelpers;

namespace AutexProPruebas
{
    [TestClass]
    public class Login
    {
        private static IWebDriver driver;
        private StringBuilder verificationErrors;
        private static string baseURL;
        private static WebDriverWait wait;

        [ClassInitialize]
        public static void InitializeClass(TestContext testContext)
        {
            var options = new FirefoxOptions();
            driver = new FirefoxDriver(options);
            driver.Manage().Timeouts().PageLoad = TimeSpan.FromSeconds(30);
            driver.Manage().Timeouts().AsynchronousJavaScript = TimeSpan.FromSeconds(30);
            driver.Manage().Window.Maximize();

            
            wait = new WebDriverWait(driver, TimeSpan.FromSeconds(20));

            baseURL = "https://fe-pf-st.vercel.app/";
        }

        [ClassCleanup]
        public static void CleanupClass()
        {
            try
            {
                driver.Quit();
            }
            catch (Exception)
            {
             
            }
            finally
            {
                driver.Dispose();
            }
        }

        [TestInitialize]
        public void InitializeTest()
        {
            verificationErrors = new StringBuilder();
        }

        [TestCleanup]
        public void CleanupTest()
        {
            Assert.AreEqual("", verificationErrors.ToString());
        }

        [TestMethod]
        public void TheLoginTest()
        {
            driver.Navigate().GoToUrl(baseURL);

            var correoInput = WaitVisible(By.CssSelector("input#correo, input#email, input[name='email'], input[type='email']"));
            correoInput.Clear();
            correoInput.SendKeys("admin@autex.com");

            var passInput = WaitVisible(By.CssSelector("input#contraseña, input#contrasena, input#password, input[type='password']"));
            passInput.Clear();
            passInput.SendKeys("123456");

            var submitBtn = WaitClickable(By.CssSelector("button[type='submit']"));
            submitBtn.Click();

            var dashboardLink = WaitVisible(By.XPath("//a[@href='/' and @data-active='true'][.//span[normalize-space()='Dashboard']]"));

            Assert.IsNotNull(dashboardLink, "No se encontró el enlace activo de Dashboard en el sidebar.");
            Assert.IsTrue(dashboardLink.Displayed, "El enlace de Dashboard no está visible.");

            var spanText = dashboardLink.FindElement(By.XPath(".//span")).Text?.Trim();
            StringAssert.Contains(spanText, "Dashboard", "El texto del enlace no es 'Dashboard'.");
        }

        private IWebElement WaitVisible(By by)
        {
            return wait.Until(SeleniumExtras.WaitHelpers.ExpectedConditions.ElementIsVisible(by));
        }

        private IWebElement WaitClickable(By by)
        {
            return wait.Until(SeleniumExtras.WaitHelpers.ExpectedConditions.ElementToBeClickable(by));
        }
    }
}