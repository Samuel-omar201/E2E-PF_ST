using System;
using System.Text;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using OpenQA.Selenium;
using OpenQA.Selenium.Firefox;
using OpenQA.Selenium.Support.UI;
using SeleniumExtras.WaitHelpers;
using OpenQA.Selenium.Interactions;

namespace AutexProPruebas
{
    [TestClass]
    public class RefrescarHistorial
    {
        private static IWebDriver driver;
        private static WebDriverWait wait;
        private static string baseURL;
        private StringBuilder verificationErrors;

        [ClassInitialize]
        public static void InitializeClass(TestContext context)
        {
            var options = new FirefoxOptions();
            driver = new FirefoxDriver(options);
            driver.Manage().Timeouts().PageLoad = TimeSpan.FromSeconds(40);
            driver.Manage().Timeouts().AsynchronousJavaScript = TimeSpan.FromSeconds(40);
            driver.Manage().Window.Maximize();

            wait = new WebDriverWait(driver, TimeSpan.FromSeconds(35));
            baseURL = "https://fe-pf-st.vercel.app/";
        }

        [ClassCleanup]
        public static void CleanupClass()
        {
            try { driver.Quit(); }
            catch { }
            finally { driver.Dispose(); }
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
        public void TheRefrescarHistorialTest()
        {
            driver.Navigate().GoToUrl(baseURL);
            RealizarLogin("admin@autex.com", "123456");

            IrAHistorial();

            var primeraFila = TryVisible(By.XPath("(//table//tr[1]//td[1]) | (//div[contains(@class,'row')])[1]"));
            string valorAntes = primeraFila?.Text?.Trim() ?? "";

            if (primeraFila == null)
                Assert.Fail("No se encontró ninguna fila visible en el historial antes de refrescar.");

            IWebElement botonRefrescar = TryVisible(By.XPath("//button[contains(.,'Refrescar') or .//svg[contains(@class,'refresh')]]"));
            if (botonRefrescar == null)
            {
                botonRefrescar = TryVisible(By.XPath("(.//*[normalize-space(text())='Historial completo de servicios facturados']/following::button)[1]"));
            }
            if (botonRefrescar == null)
                Assert.Fail("No se encontró el botón de 'Refrescar'.");

            ScrollIntoView(botonRefrescar);
            SafeClick(botonRefrescar);

            System.Threading.Thread.Sleep(2000);

            var filaDespues = TryVisible(By.XPath("(//table//tr[1]//td[1]) | (//div[contains(@class,'row')])[1]"));
            string valorDespues = filaDespues?.Text?.Trim() ?? "";

            if (filaDespues == null)
                Assert.Fail("El historial desapareció o no se cargó después de refrescar.");

            Assert.IsTrue(!string.IsNullOrEmpty(valorDespues),
                "El historial no muestra datos después del refrescar.");
        }
        private void IrAHistorial()
        {
            IWebElement enlace = null;
            By[] candidatos = new[]
            {
                By.LinkText("Historial"),
                By.PartialLinkText("Historial"),
                By.CssSelector("a[href='/historial']"),
                By.XPath("//a[@href='/historial']"),
                By.XPath("//a[.//span[normalize-space()='Historial']]"),
                By.XPath("//nav//a[contains(normalize-space(.),'Historial')]"),
                By.XPath("//aside//a[contains(normalize-space(.),'Historial')]")
            };

            foreach (var by in candidatos)
            {
                enlace = TryClickable(by);
                if (enlace != null)
                {
                    ScrollIntoView(enlace);
                    SafeClick(enlace);
                    break;
                }
            }

            if (enlace == null)
                driver.Navigate().GoToUrl(baseURL.TrimEnd('/') + "/historial");

            var titulo = TryVisible(By.XPath("//h1[contains(.,'Historial')]"));
            if (titulo == null)
                Assert.Fail("No se logró ingresar al módulo de Historial.");
        }

        private void RealizarLogin(string usuario, string clave)
        {
            bool apareceLogin = false;
            try
            {
                wait.Until(ExpectedConditions.ElementExists(
                    By.CssSelector("input#correo, input#email, input[name='email'], input[type='email']")));
                apareceLogin = true;
            }
            catch { }

            if (!apareceLogin) return;

            var correoInput = TryVisible(By.CssSelector("input#correo, input#email, input[name='email'], input[type='email']"));
            var passInput = TryVisible(By.CssSelector("input#contraseña, input#contrasena, input#password, input[type='password']"));
            var submitBtn = TryClickable(By.CssSelector("button[type='submit']"));

            if (correoInput == null || passInput == null || submitBtn == null)
                Assert.Fail("No se encontró el formulario de login completo.");

            correoInput.Clear();
            correoInput.SendKeys(usuario);
            passInput.Clear();
            passInput.SendKeys(clave);
            SafeClick(submitBtn);

            try
            {
                wait.Until(ExpectedConditions.InvisibilityOfElementLocated(By.CssSelector("input#correo")));
            }
            catch { }
        }

        private static IWebElement TryVisible(By by)
        {
            try { return wait.Until(ExpectedConditions.ElementIsVisible(by)); }
            catch { return null; }
        }

        private static IWebElement TryClickable(By by)
        {
            try { return wait.Until(ExpectedConditions.ElementToBeClickable(by)); }
            catch { return null; }
        }

        private static void ScrollIntoView(IWebElement el)
        {
            try { ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].scrollIntoView({block:'center'});", el); }
            catch { }
        }

        private static void SafeClick(IWebElement el)
        {
            try { el.Click(); }
            catch
            {
                ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].click();", el);
            }
        }
    }
}