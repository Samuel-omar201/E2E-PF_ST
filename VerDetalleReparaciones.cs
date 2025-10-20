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
    public class VerDetalleReparaciones
    {
        private static IWebDriver driver;
        private static WebDriverWait wait;
        private static string baseURL;
        private StringBuilder verificationErrors;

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
            catch {  }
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
        public void TheVerReparacionesTest()
        {
            driver.Navigate().GoToUrl(baseURL);
            RealizarLogin("admin@autex.com", "123456");

            IrAReparaciones();

            var titulo = TryVisible(By.XPath("//h1[normalize-space()='Reparaciones de Vehículos']"));
            if (titulo == null)
                Assert.Fail("No se visualiza el encabezado 'Reparaciones de Vehículos'.");

            var primeraCard = TryVisible(By.XPath("(//div[@data-slot='card'])[1]"));
            if (primeraCard == null)
                Assert.Fail("No se encontró la primera tarjeta de reparación (data-slot='card').");

            IWebElement botonVerDetalles = null;

            botonVerDetalles = TryElementInside(primeraCard, By.XPath(".//button[normalize-space()='Ver Detalles']"));

            if (botonVerDetalles == null)
            {
                botonVerDetalles = TryElementInside(primeraCard,
                    By.XPath(".//div[@data-slot='card-header']//*[self::button or self::a][contains(normalize-space(.), 'Ver Detalles')]"));
            }

            if (botonVerDetalles == null)
            {
                botonVerDetalles = TryElementInside(primeraCard,
                    By.XPath(".//div[@data-slot='card-header']//*[self::button or self::a][.//svg[contains(@class,'lucide-eye')]]"));
            }

            if (botonVerDetalles == null)
            {
                botonVerDetalles = TryVisible(By.XPath("(//button[normalize-space()='Ver Detalles'])[1]"))
                                   ?? TryVisible(By.XPath("(//a[contains(normalize-space(.),'Ver Detalles')])[1]"))
                                   ?? TryVisible(By.XPath("(//*[self::button or self::a][.//svg[contains(@class,'lucide-eye')] and contains(normalize-space(.),'Ver Detalles')])[1]"))
                                   ?? TryVisible(By.XPath("(//*[@role='button' and contains(normalize-space(.), 'Ver Detalles')])[1]"));
            }

            if (botonVerDetalles == null)
            {
                DumpCardDebug(primeraCard);
                Assert.Fail("No se encontró el botón 'Ver Detalles' con ninguna de las estrategias.");
            }

            Hover(primeraCard);
            ScrollIntoView(botonVerDetalles);
            RobustClick(botonVerDetalles, "Ver Detalles");

            var btnAgregarSeguimiento = TryVisible(By.XPath("//button[normalize-space()='Agregar Seguimiento']"));
            if (btnAgregarSeguimiento == null)
                Assert.Fail("No apareció el botón 'Agregar Seguimiento' en el detalle tras abrir 'Ver Detalles'.");
            Assert.IsTrue(btnAgregarSeguimiento.Displayed, "El botón 'Agregar Seguimiento' no está visible.");
        }

        private void IrAReparaciones()
        {
            try
            {
                var url = driver.Url ?? "";
                if (url.Contains("/reparaciones", StringComparison.OrdinalIgnoreCase))
                    return;
            }
            catch {  }

            try
            {
                wait.Until(ExpectedConditions.InvisibilityOfElementLocated(
                    By.CssSelector("input#correo, input#email, input[name='email'], input[type='email']")));
            }
            catch {  }

            try { wait.Until(ExpectedConditions.InvisibilityOfElementLocated(By.CssSelector(".loading, .loader, [data-loading='true']"))); } catch { }
            TryVisible(By.XPath("//aside|//nav|//header"));

            IWebElement enlace = null;
            By[] candidatos = new[]
            {
                By.LinkText("Reparaciones"),
                By.PartialLinkText("Reparaciones"),
                By.CssSelector("a[href='/reparaciones']"),
                By.XPath("//a[@href='/reparaciones']"),
                By.XPath("//a[.//span[normalize-space()='Reparaciones']]"),
                By.XPath("//nav//a[contains(normalize-space(.), 'Reparaciones')]"),
                By.XPath("//aside//a[contains(normalize-space(.), 'Reparaciones')]")
            };

            foreach (var by in candidatos)
            {
                enlace = TryClickable(by);
                if (enlace != null)
                {
                    try
                    {
                        ScrollIntoView(enlace);
                        SafeClick(enlace);
                        break;
                    }
                    catch { }
                }
            }

            if (enlace == null)
            {
                driver.Navigate().GoToUrl(baseURL.TrimEnd('/') + "/reparaciones");
            }

            var titulo = TryVisible(By.XPath("//h1[normalize-space()='Reparaciones de Vehículos']"));
            bool okTitulo = titulo != null;
            bool okURL = false;
            try { okURL = (driver.Url ?? "").Contains("/reparaciones", StringComparison.OrdinalIgnoreCase); } catch { }

            if (!(okTitulo && okURL))
            {
                driver.Navigate().GoToUrl(baseURL.TrimEnd('/') + "/reparaciones");
                titulo = TryVisible(By.XPath("//h1[normalize-space()='Reparaciones de Vehículos']"));
                okTitulo = titulo != null;
                try { okURL = (driver.Url ?? "").Contains("/reparaciones", StringComparison.OrdinalIgnoreCase); } catch { }
            }

            if (!(okTitulo && okURL))
            {
                Assert.Fail("No se pudo navegar al módulo de Reparaciones tras el login.");
            }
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

        private static IWebElement TryElementInside(IWebElement root, By byInside)
        {
            try
            {
                var el = root.FindElement(byInside);
                return el; 
            }
            catch { return null; }
        }

        private static void Hover(IWebElement el)
        {
            try { new Actions(driver).MoveToElement(el).Perform(); }
            catch {  }
        }

        private static void ScrollIntoView(IWebElement el)
        {
            try
            {
                ((IJavaScriptExecutor)driver).ExecuteScript(
                    "arguments[0].scrollIntoView({block:'center', inline:'center'});", el);
            }
            catch {  }
        }

        private static void SafeClick(IWebElement el)
        {
            try { el.Click(); }
            catch
            {
                ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].click();", el);
            }
        }

        private static void RobustClick(IWebElement el, string descripcion)
        {
            try { el.Click(); return; } catch {  }

            try
            {
                ScrollIntoView(el);
                new Actions(driver).MoveToElement(el).Perform();
                el.Click();
                return;
            }
            catch { }

            try
            {
                ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].click();", el);
                return;
            }
            catch (Exception ex)
            {
                Assert.Fail($"No se pudo hacer clic en '{descripcion}': {ex.Message}");
            }
        }

        private void RealizarLogin(string usuario, string clave)
        {
            bool apareceLogin = false;
            try
            {
                wait.Until(ExpectedConditions.ElementExists(By.CssSelector("input#correo, input#email, input[name='email'], input[type='email']")));
                apareceLogin = true;
            }
            catch {  }

            if (!apareceLogin) return;

            var correoInput = TryVisible(By.CssSelector("input#correo, input#email, input[name='email'], input[type='email']"));
            var passInput = TryVisible(By.CssSelector("input#contraseña, input#contrasena, input#password, input[type='password']"));
            var submitBtn = TryClickable(By.CssSelector("button[type='submit']"));

            if (correoInput == null || passInput == null || submitBtn == null)
                Assert.Fail("No se encontró el formulario de login completo.");

            correoInput.Clear(); correoInput.SendKeys(usuario);
            passInput.Clear(); passInput.SendKeys(clave);
            SafeClick(submitBtn);

            try
            {
                wait.Until(ExpectedConditions.InvisibilityOfElementLocated(
                    By.CssSelector("input#correo, input#email, input[name='email'], input[type='email']")));
            }
            catch {  }

            try { wait.Until(ExpectedConditions.InvisibilityOfElementLocated(By.CssSelector(".loading, .loader, [data-loading='true']"))); } catch { }
            TryVisible(By.XPath("//aside|//nav|//header"));
        }

        private void DumpCardDebug(IWebElement card)
        {
            try
            {
                var candidates = card.FindElements(By.XPath(".//div[@data-slot='card-header']//*[self::button or self::a]"));
                Console.WriteLine($"[DEBUG] Botones/enlaces en header de la primera card: {candidates.Count}");
                int i = 1;
                foreach (var c in candidates)
                {
                    try
                    {
                        var tag = c.TagName;
                        var text = (c.Text ?? "").Trim();
                        var cls = c.GetAttribute("class") ?? "";
                        Console.WriteLine($"[DEBUG] #{i++} <{tag}> class='{cls}' text='{text}'");
                    }
                    catch { }
                }

                try
                {
                    var header = card.FindElement(By.XPath(".//div[@data-slot='card-header']"));
                    var outer = ((IJavaScriptExecutor)driver).ExecuteScript("return arguments[0].outerHTML;", header) as string;
                    Console.WriteLine("[DEBUG] Header outerHTML:");
                    Console.WriteLine(outer);
                }
                catch {  }
            }
            catch {  }
        }
    }
}