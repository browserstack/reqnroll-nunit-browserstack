using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using Reqnroll;

namespace ReqnrollNunitBrowserStack.StepDefinitions;

[Binding]
public class SampleTestSteps
{
    private readonly ScenarioContext _scenarioContext;
    private string? _productOnPage;

    public SampleTestSteps(ScenarioContext scenarioContext)
    {
        _scenarioContext = scenarioContext;
    }

    private IWebDriver Driver => _scenarioContext.Get<IWebDriver>(WebDriverHooks.DriverKey);

    [Given(@"I navigate to website")]
    public void GivenINavigateToWebsite()
    {
        Driver.Navigate().GoToUrl("https://bstackdemo.com/");
    }

    [When(@"I add the first product to the cart")]
    public void WhenIAddTheFirstProductToTheCart()
    {
        var wait = new WebDriverWait(Driver, TimeSpan.FromSeconds(10));
        _productOnPage = wait.Until(d => d.FindElement(By.XPath("//*[@id='1']/p"))).Text;
        Driver.FindElement(By.XPath("//*[@id='1']/div[4]")).Click();
        wait.Until(d => d.FindElement(By.ClassName("float-cart__content")).Displayed);
    }

    [Then(@"I should see the same product in the cart")]
    public void ThenIShouldSeeTheSameProductInTheCart()
    {
        var productInCart = Driver
            .FindElement(By.XPath("//*[@id='__next']/div/div/div[2]/div[2]/div[2]/div/div[3]/p[1]"))
            .Text;
        Assert.That(productInCart, Is.EqualTo(_productOnPage));
    }
}
