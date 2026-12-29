using NUnit.Framework;
using OpenQA.Selenium;
using Reqnroll;

namespace ReqnrollNunitBrowserStack.StepDefinitions;

[Binding]
public class LocalTestSteps
{
    private readonly ScenarioContext _scenarioContext;

    public LocalTestSteps(ScenarioContext scenarioContext)
    {
        _scenarioContext = scenarioContext;
    }

    private IWebDriver Driver => _scenarioContext.Get<IWebDriver>(WebDriverHooks.DriverKey);

    // bs-local.com:45454 only resolves when the SDK has started the Local tunnel
    // (browserstackLocal: true in browserstack.yml).
    [Given(@"I navigate to local website")]
    public void GivenINavigateToLocalWebsite()
    {
        Driver.Navigate().GoToUrl("http://bs-local.com:45454/");
    }

    [Then(@"I should see title (.*)")]
    public void ThenIShouldSeeTitle(string title)
    {
        Assert.That(Driver.Title, Does.Contain(title));
    }
}
