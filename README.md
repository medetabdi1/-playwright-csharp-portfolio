# Playwright C# QE Portfolio

[![Playwright C# CI](https://github.com/medetabdi1/-playwright-csharp-portfolio/actions/workflows/ci.yml/badge.svg)](https://github.com/medetabdi1/-playwright-csharp-portfolio/actions/workflows/ci.yml)

**Author:** [Medet Abdi](https://linkedin.com/in/medet-abdi1/) — Senior SDET | QA Automation Lead

C# / .NET test automation portfolio demonstrating **Playwright UI + API testing**, **Page Object Model**, and **GitHub Actions CI/CD**. Companion to the [TypeScript Playwright portfolio](https://github.com/medetabdi1/playwright-qe-portfolio).

---

## What this repo demonstrates

| Skill | Implementation |
|-------|----------------|
| **Playwright + C# / .NET 8** | NUnit test framework with Microsoft.Playwright.NUnit |
| **Page Object Model** | Reusable page classes in `/Pages` |
| **UI automation** | Login, cart flows on [Sauce Demo](https://www.saucedemo.com) |
| **API testing** | REST validation via Playwright APIRequestContext (JSONPlaceholder) |
| **CI/CD** | GitHub Actions runs tests on every push |
| **OOP & design patterns** | Base page class, locators, async/await |

---

## Project structure

```
playwright-csharp-portfolio/
├── .github/workflows/ci.yml
├── PlaywrightCSharpPortfolio.sln
└── PlaywrightCSharpPortfolio.Tests/
    ├── Pages/           # Page Object Model (C#)
    │   ├── BasePage.cs
    │   ├── LoginPage.cs
    │   ├── InventoryPage.cs
    │   └── CartPage.cs
    ├── Tests/
    │   ├── Ui/          # Login & cart tests
    │   └── Api/         # REST API tests
    └── Utils/
        └── TestConfig.cs
```

---

## Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/download)
- PowerShell (for Playwright browser install on Windows/macOS/Linux)

---

## Quick start

```bash
git clone https://github.com/medetabdi1/-playwright-csharp-portfolio.git
cd -playwright-csharp-portfolio

dotnet restore
dotnet build

# Install Playwright browsers (first time only)
pwsh PlaywrightCSharpPortfolio.Tests/bin/Debug/net8.0/playwright.ps1 install chromium

# Run all tests
dotnet test
```

Run UI tests only:

```bash
dotnet test --filter "FullyQualifiedName~Tests.Ui"
```

Run API tests only:

```bash
dotnet test --filter "FullyQualifiedName~Tests.Api"
```

---

## Why C# Playwright?

Many enterprise QA teams (including .NET / Azure shops) use **C# with Playwright or Selenium**. This repo shows the same automation patterns as my TypeScript portfolio — POM, CI/CD, UI + API — implemented in **C# with modern async/await and NUnit**.

---

## Related portfolio

- **TypeScript Playwright:** https://github.com/medetabdi1/playwright-qe-portfolio

---

## License

MIT
