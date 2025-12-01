using System;
using System.IO;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;

namespace RentEasy.SeleniumTests
{
    public class Program
    {
        private static string BaseUrl = "http://localhost:5262";
        private static string LoginUrl = $"{BaseUrl}/login.html";

        // Carpeta Screenshots en la carpeta de ejecución (bin\Debug\net8.0\Screenshots)
        private static readonly string ScreenshotsDir = Path.Combine(Environment.CurrentDirectory, "Screenshots");

        public static void Main(string[] args)
        {
            Directory.CreateDirectory(ScreenshotsDir);

            var options = new ChromeOptions();
            options.AddArgument("--start-maximized");

            using (var driver = new ChromeDriver(options))
            {
                try
                {
                    // PRUEBAS DE LOGIN
                    TestLoginCorrecto(driver);
                    TestLoginConCredencialesInvalidas(driver);
                    TestLoginConCamposVacios(driver);

                    // PRUEBAS DE CRUD (solo validación visual de endpoints)
                    TestVerEndpointPost(driver);
                    TestVerEndpointPut(driver);
                    TestVerEndpointDelete(driver);

                    Console.WriteLine();
                    Console.WriteLine("=== Todas las pruebas finalizadas ===");
                    Console.WriteLine("Presiona una tecla para cerrar...");
                    Console.ReadKey();
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Error general en las pruebas:");
                    Console.WriteLine(ex.Message);
                    Console.ReadKey();
                }
            }
        }

        // ==========================
        // PRUEBAS DE LOGIN
        // ==========================

        private static void TestLoginCorrecto(IWebDriver driver)
        {
            Console.WriteLine();
            Console.WriteLine("---- Prueba 1: Login correcto ----");

            driver.Navigate().GoToUrl(LoginUrl);

            var user = driver.FindElement(By.Id("usuario"));
            var pass = driver.FindElement(By.Id("clave"));
            var button = driver.FindElement(By.TagName("button"));

            user.Clear();
            user.SendKeys("admin");

            pass.Clear();
            pass.SendKeys("1234");

            button.Click();

            var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
            wait.Until(d => d.Url.Contains("/swagger"));

            TakeScreenshot(driver, "login_correcto.png");

            Console.WriteLine("Login correcto, URL: " + driver.Url);
        }

        private static void TestLoginConCredencialesInvalidas(IWebDriver driver)
        {
            Console.WriteLine();
            Console.WriteLine("---- Prueba 2: Login con credenciales incorrectas ----");

            driver.Navigate().GoToUrl(LoginUrl);

            var user = driver.FindElement(By.Id("usuario"));
            var pass = driver.FindElement(By.Id("clave"));
            var button = driver.FindElement(By.TagName("button"));

            user.Clear();
            user.SendKeys("usuario_malo");

            pass.Clear();
            pass.SendKeys("clave_incorrecta");

            button.Click();

            System.Threading.Thread.Sleep(1000);

            TakeScreenshot(driver, "login_credenciales_invalidas.png");

            Console.WriteLine("Screenshot de error guardado.");
        }

        private static void TestLoginConCamposVacios(IWebDriver driver)
        {
            Console.WriteLine();
            Console.WriteLine("---- Prueba 3: Login con campos vacíos ----");

            driver.Navigate().GoToUrl(LoginUrl);

            var user = driver.FindElement(By.Id("usuario"));
            var pass = driver.FindElement(By.Id("clave"));
            var button = driver.FindElement(By.TagName("button"));

            user.Clear();
            pass.Clear();

            button.Click();

            System.Threading.Thread.Sleep(1000);

            TakeScreenshot(driver, "login_campos_vacios.png");

            Console.WriteLine("Screenshot de validación vacío guardado.");
        }

        // ==========================
        // PRUEBAS CRUD VISUALES EN SWAGGER
        // ==========================

        private static void TestVerEndpointPost(IWebDriver driver)
        {
            Console.WriteLine();
            Console.WriteLine("---- Prueba 4: Ver endpoint POST /api/PropertiesApi en Swagger ----");

            driver.Navigate().GoToUrl($"{BaseUrl}/swagger/index.html");

            var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));

            var buttons = wait.Until(d => d.FindElements(By.CssSelector("button.opblock-summary-control")));
            IWebElement postButton = null;

            foreach (var b in buttons)
            {
                var text = b.Text;
                if (text.Contains("POST") && text.Contains("/api/PropertiesApi"))
                {
                    postButton = b;
                    break;
                }
            }

            if (postButton == null)
            {
                Console.WriteLine("No se encontró el endpoint POST /api/PropertiesApi en Swagger.");
                return;
            }

            // Expandir el bloque si está colapsado
            postButton.Click();
            System.Threading.Thread.Sleep(1000);

            TakeScreenshot(driver, "swagger_post_propertiesapi.png");

            Console.WriteLine("Screenshot del endpoint POST tomado.");
        }

        private static void TestVerEndpointPut(IWebDriver driver)
        {
            Console.WriteLine();
            Console.WriteLine("---- Prueba 5: Ver endpoint PUT /api/PropertiesApi/{id} en Swagger ----");

            driver.Navigate().GoToUrl($"{BaseUrl}/swagger/index.html");

            var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));

            var buttons = wait.Until(d => d.FindElements(By.CssSelector("button.opblock-summary-control")));
            IWebElement putButton = null;

            foreach (var b in buttons)
            {
                var text = b.Text;
                if (text.Contains("PUT") && text.Contains("/api/PropertiesApi/{id}"))
                {
                    putButton = b;
                    break;
                }
            }

            if (putButton == null)
            {
                Console.WriteLine("No se encontró el endpoint PUT /api/PropertiesApi/{id} en Swagger.");
                return;
            }

            putButton.Click();
            System.Threading.Thread.Sleep(1000);

            TakeScreenshot(driver, "swagger_put_propertiesapi.png");

            Console.WriteLine("Screenshot del endpoint PUT tomado.");
        }

        private static void TestVerEndpointDelete(IWebDriver driver)
        {
            Console.WriteLine();
            Console.WriteLine("---- Prueba 6: Ver endpoint DELETE /api/PropertiesApi/{id} en Swagger ----");

            driver.Navigate().GoToUrl($"{BaseUrl}/swagger/index.html");

            var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));

            var buttons = wait.Until(d => d.FindElements(By.CssSelector("button.opblock-summary-control")));
            IWebElement deleteButton = null;

            foreach (var b in buttons)
            {
                var text = b.Text;
                if (text.Contains("DELETE") && text.Contains("/api/PropertiesApi/{id}"))
                {
                    deleteButton = b;
                    break;
                }
            }

            if (deleteButton == null)
            {
                Console.WriteLine("No se encontró el endpoint DELETE /api/PropertiesApi/{id} en Swagger.");
                return;
            }

            deleteButton.Click();
            System.Threading.Thread.Sleep(1000);

            TakeScreenshot(driver, "swagger_delete_propertiesapi.png");

            Console.WriteLine("Screenshot del endpoint DELETE tomado.");
        }

        // ==========================
        // UTILIDAD: SCREENSHOTS
        // ==========================

        private static void TakeScreenshot(IWebDriver driver, string fileName)
        {
            try
            {
                var screenshotDriver = (ITakesScreenshot)driver;
                var screenshot = screenshotDriver.GetScreenshot();

                var path = Path.Combine(ScreenshotsDir, fileName);

                File.WriteAllBytes(path, screenshot.AsByteArray);

                Console.WriteLine("Screenshot guardado en: " + path);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error tomando screenshot:");
                Console.WriteLine(ex.Message);
            }
        }
    }
}
