# Reqnroll (NUnit + Selenium) with BrowserStack

[Reqnroll](https://reqnroll.net/) BDD sample on the **NUnit** runner, driving the browser with **Selenium WebDriver**, that runs on [BrowserStack Automate](https://automate.browserstack.com/) using the BrowserStack C# SDK.

The SDK needs no test-code changes: it instruments the NUnit runner at `dotnet test` time and reads platforms and credentials from [`browserstack.yml`](browserstack.yml).

## Prerequisites

- A BrowserStack account (sign up for a free trial [here](https://www.browserstack.com/users/sign_up))
- [.NET SDK](https://dotnet.microsoft.com/download) 6.0 or later (8.0 recommended)

## Setup

1. Clone the repo:

   ```sh
   git clone https://github.com/browserstack/reqnroll-nunit-browserstack.git
   cd reqnroll-nunit-browserstack
   ```

2. Set your BrowserStack credentials as environment variables, or put them in `userName` and `accessKey` in `browserstack.yml`. You can find them on your [account settings](https://www.browserstack.com/accounts/settings) page.

   ```sh
   export BROWSERSTACK_USERNAME="YOUR_USERNAME"
   export BROWSERSTACK_ACCESS_KEY="YOUR_ACCESS_KEY"
   ```

3. Restore the BrowserStack SDK tool and the project dependencies:

   ```sh
   dotnet tool restore
   dotnet restore
   ```

## Run Sample Test

Runs the add-to-cart scenario on bstackdemo.com across the platforms listed in `browserstack.yml`:

```sh
dotnet test --filter "Category=sample-test"
```

## Run Local Test

Runs a scenario against `bs-local.com:45454` through BrowserStack Local. The SDK starts and stops the Local tunnel for you because `browserstackLocal: true` is set in `browserstack.yml`:

```sh
dotnet test --filter "Category=sample-local-test"
```

## Notes

- The project targets .NET 6, 8, 9 and 10. To run on one version only, add `--framework net8.0` to the commands above.
- View your test results on the [Automate dashboard](https://automate.browserstack.com/).
- Understand how many parallel sessions you need with the [Parallel Test Calculator](https://www.browserstack.com/automate/parallel-calculator?ref=github).
