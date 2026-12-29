using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Remote;
using Reqnroll;

namespace ReqnrollNunitBrowserStack;

// Reqnroll hooks that create and quit a Selenium driver per scenario.
//
// The driver points at a local hub URL with plain options. When the tests run through
// the BrowserStack SDK (`dotnet test` after `dotnet tool restore`), the SDK replaces the
// hub URL and capabilities with the BrowserStack hub and the platforms declared in
// browserstack.yml. No BrowserStack-specific code is needed in the tests.
[Binding]
public sealed class WebDriverHooks
{
    internal const string DriverKey = "Driver";

    private readonly ScenarioContext _scenarioContext;

    public WebDriverHooks(ScenarioContext scenarioContext)
    {
        _scenarioContext = scenarioContext;
    }

    [BeforeScenario]
    public void Initialize()
    {
        var options = new ChromeOptions { BrowserVersion = "latest" };
        IWebDriver driver = new RemoteWebDriver(new Uri("http://localhost:4444/wd/hub/"), options);
        _scenarioContext.Set(driver, DriverKey);
    }

    [AfterScenario]
    public void TearDown()
    {
        if (_scenarioContext.TryGetValue(DriverKey, out IWebDriver? driver) && driver is not null)
        {
            driver.Quit();
        }
    }
}
