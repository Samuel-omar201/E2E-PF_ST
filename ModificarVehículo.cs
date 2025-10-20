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
    public class ModificarVehículo
    {
        private static IWebDriver driver;
        private static WebDriverWait wait;
        private static string baseURL;
        private StringBuilder verificationErrors;
        private bool acceptNextAlert = true;

        [ClassInitialize]
        public static void InitializeClass(TestContext testContext)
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
        public void TheModificarVehículoTest()
        {
            driver.Navigate().GoToUrl(baseURL);
            RealizarLogin("admin@autex.com", "123456");
            IrAVehiculos();
            IWebElement botonEditar = TryVisible(By.XPath("(//button[contains(.,'Editar') or .//svg[contains(@class,'lucide-pencil')]])[1]"));
            if (botonEditar == null)
                botonEditar = TryVisible(By.XPath("(.//*[normalize-space(text())='Activo']/following::button)[1]"));

            if (botonEditar == null)
                Assert.Fail("No se encontró el botón de 'Editar' en la lista de vehículos.");

            ScrollIntoView(botonEditar);
            SafeClick(botonEditar);

            var descripcionInput = TryVisible(By.Id("descripcion"));
            if (descripcionInput == null)
                Assert.Fail("No se encontró el campo de descripción.");

            descripcionInput.Clear();
            descripcionInput.SendKeys("Prueba de modificación automática.");

            var botonSubmit = TryClickable(By.XPath("//button[@type='submit' or contains(.,'Guardar')]"));
            if (botonSubmit == null)
                Assert.Fail("No se encontró el botón para guardar los cambios.");
            SafeClick(botonSubmit);

            string alertText = CloseAlertAndGetItsText();
            Assert.AreEqual("✅ Vehículo actualizado correctamente", alertText,
                $"El texto de la alerta no coincide. Actual: '{alertText}'");
        }

        private void IrAVehiculos()
        {
            IWebElement enlace = null;
            By[] candidatos = new[]
            {
                By.LinkText("Vehículos"),
                By.PartialLinkText("Vehículo"),
                By.CssSelector("a[href='/vehiculos']"),
                By.XPath("//a[.//span[normalize-space()='Vehículos']]"),
                By.XPath("//nav//a[contains(normalize-space(.),'Vehículos')]"),
                By.XPath("//aside//a[contains(normalize-space(.),'Vehículos')]")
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
                driver.Navigate().GoToUrl(baseURL.TrimEnd('/') + "/vehiculos");

            var titulo = TryVisible(By.XPath("//h1[contains(.,'Vehículos')]"));
            if (titulo == null)
                Assert.Fail("No se logró ingresar al módulo de Vehículos.");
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
            try
            {
                ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].scrollIntoView({block:'center'});", el);
            }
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
                wait.Until(ExpectedConditions.InvisibilityOfElementLocated(
                    By.CssSelector("input#correo, input[name='email']")));
            }
            catch { }
        }
        private string CloseAlertAndGetItsText()
        {
            try
            {
                wait.Until(ExpectedConditions.AlertIsPresent());
                IAlert alert = driver.SwitchTo().Alert();
                string alertText = alert.Text.Trim();
                if (acceptNextAlert)
                    alert.Accept();
                else
                    alert.Dismiss();

                acceptNextAlert = true;
                return alertText;
            }
            catch (NoAlertPresentException)
            {
                Assert.Fail("No se encontró la alerta esperada de confirmación de modificación.");
                return "";
            }
        }
    }
}