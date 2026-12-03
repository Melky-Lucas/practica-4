using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;

namespace RecipeCatalogTests;

public sealed class SeleniumFixture : IDisposable
{
    public IWebDriver Driver { get; }
    public WebDriverWait Wait { get; }
    public string AppUrl { get; }

    public SeleniumFixture()
    {
        TestReport.Reset();

        // Permite pasar la ruta o URL del index.html vía variable de entorno RECIPE_APP_URL
        string? envUrl = Environment.GetEnvironmentVariable("RECIPE_APP_URL");
        if (!string.IsNullOrWhiteSpace(envUrl))
        {
            AppUrl = envUrl;
        }
        else
        {
            string localHtml = Path.GetFullPath(
                Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "recipe-catalog-web", "index.html"));
            AppUrl = new Uri(localHtml).AbsoluteUri;
        }

        var options = new ChromeOptions();
        if (string.Equals(Environment.GetEnvironmentVariable("HEADLESS"), "true", StringComparison.OrdinalIgnoreCase))
        {
            options.AddArgument("--headless=new");
        }
        options.AddArgument("--no-sandbox");
        options.AddArgument("--disable-dev-shm-usage");
        options.AddArgument("--window-size=1366,900");

        Driver = new ChromeDriver(options);
        Wait = new WebDriverWait(Driver, TimeSpan.FromSeconds(10));
    }

    public void OpenFreshApp()
    {
        Driver.Navigate().GoToUrl(AppUrl);
        ((IJavaScriptExecutor)Driver).ExecuteScript("localStorage.clear();");
        Driver.Navigate().Refresh();
        Wait.Until(d => d.FindElement(By.Id("loginForm")).Displayed);
    }

    public void LoginAsDemoUser()
    {
        Driver.FindElement(By.Id("loginEmail")).Clear();
        Driver.FindElement(By.Id("loginEmail")).SendKeys("admin@recetas.com");
        Driver.FindElement(By.Id("loginPassword")).Clear();
        Driver.FindElement(By.Id("loginPassword")).SendKeys("Admin123!");
        Driver.FindElement(By.Id("loginSubmitBtn")).Click();
        Wait.Until(d => d.FindElement(By.Id("catalogSection")).Displayed);
    }

    public void Dispose()
    {
        try
        {
            TestReport.WriteHtmlReport();
        }
        finally
        {
            Driver.Quit();
            Driver.Dispose();
        }
    }
}
