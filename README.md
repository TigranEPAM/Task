# ReportPortalAutomationFramework

Professional .NET Test Automation Framework skeleton (Core -> Business -> Tests)

## Structure
- src/Framework.Core - core utilities, driver factory, base classes
- src/Framework.Business - page objects, flows, models
- tests/Framework.Tests - NUnit tests (smoke/regression)
- Config/appsettings.json - configuration

## Tech stack
- .NET 8, C#
- NUnit
- Selenium.WebDriver
- FluentAssertions

## How to use
1. Unzip the project.
2. Open the solution in Visual Studio or run `dotnet restore` in the root.
3. Update `Config/appsettings.json` with real baseUrl and credentials.
4. Run tests:
   - Windows: `.un-tests.ps1`
   - CLI: `dotnet test tests/Framework.Tests/Framework.Tests.csproj`

## To create a GitHub repo and push (example)
```bash
git init
git add .
git commit -m "Initial commit - ReportPortalAutomationFramework"
# create repo on GitHub, then:
git remote add origin https://github.com/<your-username>/ReportPortalAutomationFramework.git
git branch -M main
git push -u origin main
```

I cannot create the GitHub repo for you (no access). Download the zip, verify locally, then push to your GitHub/EPAM Git and copy the repo link for your assignment.
