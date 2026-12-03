using OpenQA.Selenium;
using Xunit;

namespace RecipeCatalogTests;

[CollectionDefinition("SeleniumCollection")]
public sealed class SeleniumCollection : ICollectionFixture<SeleniumFixture> { }

[Collection("SeleniumCollection")]
public sealed class RecipeCatalogTests
{
    private readonly SeleniumFixture _fx;
    private IWebDriver Driver => _fx.Driver;

    public RecipeCatalogTests(SeleniumFixture fx)
    {
        _fx = fx;
    }

    private void RunScenario(
        string hu,
        string scenarioName,
        string scenarioType,
        Action body)
    {
        try
        {
            body();
            TestReport.Record(Driver, hu, scenarioName, scenarioType, true, "Escenario completado correctamente.");
        }
        catch (Exception ex)
        {
            TestReport.Record(Driver, hu, scenarioName, scenarioType, false, ex.Message);
            throw;
        }
    }

    // HU-01: Inicio de sesión
    [Fact]
    public void HU01_Login_CaminoFeliz() => RunScenario(
        "HU-01",
        "LoginCredencialesValidas",
        "Camino feliz",
        () =>
        {
            _fx.OpenFreshApp();
            _fx.LoginAsDemoUser();
            Assert.True(Driver.FindElement(By.Id("catalogSection")).Displayed);
        });

    [Fact]
    public void HU01_Login_PruebaNegativa() => RunScenario(
        "HU-01",
        "LoginCredencialesInvalidas",
        "Prueba negativa",
        () =>
        {
            _fx.OpenFreshApp();
            Driver.FindElement(By.Id("loginEmail")).SendKeys("admin@recetas.com");
            Driver.FindElement(By.Id("loginPassword")).SendKeys("ClaveIncorrecta");
            Driver.FindElement(By.Id("loginSubmitBtn")).Click();

            string error = Driver.FindElement(By.Id("loginError")).Text;
            Assert.False(string.IsNullOrWhiteSpace(error));
        });

    [Fact]
    public void HU01_Login_PruebaLimites() => RunScenario(
        "HU-01",
        "LoginPasswordLimite50Chars",
        "Prueba de límites",
        () =>
        {
            _fx.OpenFreshApp();
            string exact50 = new('a', 50);
            Driver.FindElement(By.Id("loginEmail")).SendKeys("admin@recetas.com");
            Driver.FindElement(By.Id("loginPassword")).SendKeys(exact50);

            string actualVal = Driver.FindElement(By.Id("loginPassword")).GetAttribute("value") ?? "";
            Assert.Equal(50, actualVal.Length);
        });

    // HU-02: Crear receta
    [Fact]
    public void HU02_CrearReceta_CaminoFeliz() => RunScenario(
        "HU-02",
        "CrearRecetaValida",
        "Camino feliz",
        () =>
        {
            _fx.OpenFreshApp();
            _fx.LoginAsDemoUser();

            Driver.FindElement(By.Id("recipeTitle")).SendKeys("Sopa de Pollo");
            Driver.FindElement(By.Id("recipeIngredients")).SendKeys("Pollo, zanahoria, apio, sal");
            Driver.FindElement(By.Id("recipeSteps")).SendKeys("Cocer el pollo con vegetales y sazonar.");
            Driver.FindElement(By.Id("saveRecipeBtn")).Click();

            _fx.Wait.Until(d => d.PageSource.Contains("Sopa de Pollo"));
            Assert.Contains("Sopa de Pollo", Driver.FindElement(By.Id("recipesList")).Text);
        });

    [Fact]
    public void HU02_CrearReceta_PruebaNegativa() => RunScenario(
        "HU-02",
        "CrearRecetaCamposVacios",
        "Prueba negativa",
        () =>
        {
            _fx.OpenFreshApp();
            _fx.LoginAsDemoUser();

            Driver.FindElement(By.Id("recipeTitle")).SendKeys("Te");
            Driver.FindElement(By.Id("recipeIngredients")).SendKeys("Agua");
            Driver.FindElement(By.Id("recipeSteps")).SendKeys("Hervir");
            Driver.FindElement(By.Id("saveRecipeBtn")).Click();

            string error = Driver.FindElement(By.Id("recipeError")).Text;
            Assert.False(string.IsNullOrWhiteSpace(error));
        });

    [Fact]
    public void HU02_CrearReceta_PruebaLimites() => RunScenario(
        "HU-02",
        "CrearRecetaTituloLimite80Chars",
        "Prueba de límites",
        () =>
        {
            _fx.OpenFreshApp();
            _fx.LoginAsDemoUser();

            string title80 = new('R', 80);
            Driver.FindElement(By.Id("recipeTitle")).SendKeys(title80);
            Driver.FindElement(By.Id("recipeIngredients")).SendKeys("Harina, huevos, leche");
            Driver.FindElement(By.Id("recipeSteps")).SendKeys("Mezclar y hornear por 25 minutos.");
            Driver.FindElement(By.Id("saveRecipeBtn")).Click();

            _fx.Wait.Until(d => d.PageSource.Contains(title80));
            Assert.Contains(title80, Driver.FindElement(By.Id("recipesList")).Text);
        });

    // HU-03: Consultar y buscar recetas
    [Fact]
    public void HU03_BuscarReceta_CaminoFeliz() => RunScenario(
        "HU-03",
        "BuscarRecetaExistente",
        "Camino feliz",
        () =>
        {
            _fx.OpenFreshApp();
            _fx.LoginAsDemoUser();

            Driver.FindElement(By.Id("searchInput")).SendKeys("Pasta");
            string listText = Driver.FindElement(By.Id("recipesList")).Text;
            Assert.Contains("Pasta al Ajo", listText);
            Assert.DoesNotContain("Ensalada César", listText);
        });

    [Fact]
    public void HU03_BuscarReceta_PruebaNegativa() => RunScenario(
        "HU-03",
        "BuscarRecetaSinCoincidencias",
        "Prueba negativa",
        () =>
        {
            _fx.OpenFreshApp();
            _fx.LoginAsDemoUser();

            Driver.FindElement(By.Id("searchInput")).SendKeys("PlatilloInexistenteXYZ");
            Assert.True(Driver.FindElement(By.Id("emptyState")).Displayed);
        });

    [Fact]
    public void HU03_BuscarReceta_PruebaLimites() => RunScenario(
        "HU-03",
        "BuscarTextoLimite80Chars",
        "Prueba de límites",
        () =>
        {
            _fx.OpenFreshApp();
            _fx.LoginAsDemoUser();

            string query80 = new('x', 80);
            var input = Driver.FindElement(By.Id("searchInput"));
            input.SendKeys(query80);
            Assert.Equal(80, (input.GetAttribute("value") ?? "").Length);
        });

    // HU-04: Editar receta
    [Fact]
    public void HU04_EditarReceta_CaminoFeliz() => RunScenario(
        "HU-04",
        "EditarRecetaExistente",
        "Camino feliz",
        () =>
        {
            _fx.OpenFreshApp();
            _fx.LoginAsDemoUser();

            Driver.FindElements(By.CssSelector(".edit-btn")).First().Click();
            var titleBox = Driver.FindElement(By.Id("recipeTitle"));
            titleBox.Clear();
            titleBox.SendKeys("Pasta al Ajo Especial");
            Driver.FindElement(By.Id("saveRecipeBtn")).Click();

            _fx.Wait.Until(d => d.PageSource.Contains("Pasta al Ajo Especial"));
            Assert.Contains("Pasta al Ajo Especial", Driver.FindElement(By.Id("recipesList")).Text);
        });

    [Fact]
    public void HU04_EditarReceta_PruebaNegativa() => RunScenario(
        "HU-04",
        "EditarRecetaDejandoTituloVacio",
        "Prueba negativa",
        () =>
        {
            _fx.OpenFreshApp();
            _fx.LoginAsDemoUser();

            Driver.FindElements(By.CssSelector(".edit-btn")).First().Click();
            var titleBox = Driver.FindElement(By.Id("recipeTitle"));
            titleBox.Clear();
            Driver.FindElement(By.Id("saveRecipeBtn")).Click();

            string error = Driver.FindElement(By.Id("recipeError")).Text;
            Assert.False(string.IsNullOrWhiteSpace(error));
        });

    [Fact]
    public void HU04_EditarReceta_PruebaLimites() => RunScenario(
        "HU-04",
        "EditarRecetaTituloMinimo3Chars",
        "Prueba de límites",
        () =>
        {
            _fx.OpenFreshApp();
            _fx.LoginAsDemoUser();

            Driver.FindElements(By.CssSelector(".edit-btn")).First().Click();
            var titleBox = Driver.FindElement(By.Id("recipeTitle"));
            titleBox.Clear();
            titleBox.SendKeys("Pan");
            Driver.FindElement(By.Id("saveRecipeBtn")).Click();

            _fx.Wait.Until(d => d.PageSource.Contains("Pan"));
            Assert.Contains("Pan", Driver.FindElement(By.Id("recipesList")).Text);
        });

    // HU-05: Eliminar receta
    [Fact]
    public void HU05_EliminarReceta_CaminoFeliz() => RunScenario(
        "HU-05",
        "EliminarRecetaExistente",
        "Camino feliz",
        () =>
        {
            _fx.OpenFreshApp();
            _fx.LoginAsDemoUser();

            int initialCount = Driver.FindElements(By.CssSelector(".recipe-item")).Count;
            Driver.FindElements(By.CssSelector(".delete-btn")).First().Click();

            int afterCount = Driver.FindElements(By.CssSelector(".recipe-item")).Count;
            Assert.Equal(initialCount - 1, afterCount);
        });

    [Fact]
    public void HU05_EliminarReceta_PruebaNegativa() => RunScenario(
        "HU-05",
        "EliminarSinSesionActiva",
        "Prueba negativa",
        () =>
        {
            _fx.OpenFreshApp();
            Assert.Empty(Driver.FindElements(By.CssSelector(".delete-btn")));
            Assert.True(Driver.FindElement(By.Id("loginSection")).Displayed);
        });

    [Fact]
    public void HU05_EliminarReceta_PruebaLimites() => RunScenario(
        "HU-05",
        "EliminarHastaDejarListaVacia",
        "Prueba de límites",
        () =>
        {
            _fx.OpenFreshApp();
            _fx.LoginAsDemoUser();

            while (Driver.FindElements(By.CssSelector(".delete-btn")).Count > 0)
            {
                Driver.FindElements(By.CssSelector(".delete-btn")).First().Click();
            }

            Assert.True(Driver.FindElement(By.Id("emptyState")).Displayed);
        });
}
