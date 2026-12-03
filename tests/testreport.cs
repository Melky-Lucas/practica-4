using System.Net;
using System.Text;
using OpenQA.Selenium;

namespace RecipeCatalogTests;

public sealed record TestScenarioResult(
    string UserStory,
    string ScenarioName,
    string ScenarioType,
    bool Passed,
    string Details,
    string ScreenshotFileName
);

public static class TestReport
{
    private static readonly object LockObj = new();
    private static readonly List<TestScenarioResult> Results = new();
    private static readonly string ArtifactsDir = Path.Combine(AppContext.BaseDirectory, "TestArtifacts");
    private static readonly string ScreenshotsDir = Path.Combine(ArtifactsDir, "screenshots");

    public static void Reset()
    {
        lock (LockObj)
        {
            Results.Clear();
            Directory.CreateDirectory(ScreenshotsDir);
        }
    }

    public static void Record(
        IWebDriver driver,
        string userStory,
        string scenarioName,
        string scenarioType,
        bool passed,
        string details)
    {
        lock (LockObj)
        {
            Directory.CreateDirectory(ScreenshotsDir);
            string safeName = string.Concat(scenarioName.Where(char.IsLetterOrDigit));
            if (string.IsNullOrWhiteSpace(safeName)) safeName = "Scenario";

            string fileName = $"{Results.Count + 1:00}_{safeName}.png";
            string fullPath = Path.Combine(ScreenshotsDir, fileName);

            try
            {
                if (driver is ITakesScreenshot screenshotDriver)
                {
                    Screenshot shot = screenshotDriver.GetScreenshot();
                    shot.SaveAsFile(fullPath);
                }
            }
            catch (Exception ex)
            {
                details = $"{details} | Error al capturar pantalla: {ex.Message}";
            }

            Results.Add(new TestScenarioResult(
                userStory,
                scenarioName,
                scenarioType,
                passed,
                details,
                fileName
            ));
        }
    }

    public static string WriteHtmlReport()
    {
        lock (LockObj)
        {
            Directory.CreateDirectory(ArtifactsDir);
            string reportPath = Path.Combine(ArtifactsDir, "SeleniumReport.html");

            int total = Results.Count;
            int passedCount = Results.Count(r => r.Passed);
            int failedCount = total - passedCount;

            var rows = new StringBuilder();
            foreach (var item in Results)
            {
                string statusClass = item.Passed ? "pass" : "fail";
                string statusText = item.Passed ? "PASSED" : "FAILED";
                string imgRelPath = $"screenshots/{WebUtility.HtmlEncode(item.ScreenshotFileName)}";

                rows.AppendLine($"""
                    <tr class="{statusClass}">
                      <td>{WebUtility.HtmlEncode(item.UserStory)}</td>
                      <td>{WebUtility.HtmlEncode(item.ScenarioName)}</td>
                      <td>{WebUtility.HtmlEncode(item.ScenarioType)}</td>
                      <td><strong>{statusText}</strong></td>
                      <td>{WebUtility.HtmlEncode(item.Details)}</td>
                      <td><a href="{imgRelPath}" target="_blank"><img src="{imgRelPath}" alt="{WebUtility.HtmlEncode(item.ScenarioName)}" /></a></td>
                    </tr>
                """);
            }

            string html = $$"""
                <!DOCTYPE html>
                <html lang="es">
                <head>
                  <meta charset="UTF-8" />
                  <title>Reporte de Pruebas Selenium</title>
                  <style>
                    body { font-family: Arial, sans-serif; margin: 24px; background: #f8fafc; color: #0f172a; }
                    .summary { display: flex; gap: 16px; margin-bottom: 20px; }
                    .box { background: #fff; padding: 14px 18px; border-radius: 8px; box-shadow: 0 1px 3px rgba(0,0,0,.1); }
                    table { width: 100%; border-collapse: collapse; background: #fff; }
                    th, td { border: 1px solid #cbd5e1; padding: 10px; text-align: left; vertical-align: top; font-size: 14px; }
                    th { background: #1e293b; color: #fff; }
                    tr.pass td:nth-child(4) { color: #15803d; }
                    tr.fail td:nth-child(4) { color: #b91c1c; }
                    img { width: 160px; height: auto; border-radius: 4px; border: 1px solid #cbd5e1; }
                  </style>
                </head>
                <body>
                  <h1>Reporte de Ejecución - Selenium WebDriver</h1>
                  <p>Generado: {{DateTime.Now:yyyy-MM-dd HH:mm:ss}}</p>
                  <div class="summary">
                    <div class="box">Total: <strong>{{total}}</strong></div>
                    <div class="box">Exitosas: <strong>{{passedCount}}</strong></div>
                    <div class="box">Fallidas: <strong>{{failedCount}}</strong></div>
                  </div>
                  <table>
                    <thead>
                      <tr>
                        <th>HU</th>
                        <th>Escenario</th>
                        <th>Tipo</th>
                        <th>Estado</th>
                        <th>Detalle</th>
                        <th>Captura</th>
                      </tr>
                    </thead>
                    <tbody>
                      {{rows}}
                    </tbody>
                  </table>
                </body>
                </html>
                """;

            File.WriteAllText(reportPath, html, Encoding.UTF8);
            return reportPath;
        }
    }
}
