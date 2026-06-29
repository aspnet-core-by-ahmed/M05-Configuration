# ASP.NET Core Configuration

A practical ASP.NET Core project demonstrating different ways to configure applications and access configuration values.

## 📚 Modules

### M01 - Configuration Providers
Learn how ASP.NET Core loads configuration from multiple providers, including:
- appsettings.json
- appsettings.{Environment}.json
- Environment Variables
- Command-line Arguments

### M02 - Accessing Configuration
Explore different ways to access configuration values:
- IConfiguration
- Indexer Access
- GetValue<T>()
- Configuration Sections

### M03 - Options Pattern
Learn how to bind configuration to strongly typed classes using:
- IOptions<T>
- IOptionsSnapshot<T>
- IOptionsMonitor<T>

## 🛠 Technologies

- ASP.NET Core
- Minimal APIs
- C#
- Dependency Injection
- Configuration Providers
- Options Pattern

## 🎯 Learning Objectives

- Understand the ASP.NET Core configuration system.
- Work with multiple configuration providers.
- Read configuration values using `IConfiguration`.
- Implement the Options Pattern.
- Follow configuration best practices.

## 📂 Project Structure

```
M05-Configuration
│
├── M01-ConfigurationProviders
├── M02-AccessingConfiguration
└── M03-OptionsPatternsWayToAccessConfiguration
```

## 🚀 Getting Started

```bash
git clone https://github.com/aspnet-core-by-ahmed/M05-Configuration.git
```

Run any module independently using:

```bash
dotnet run
```

## 👨‍💻 Author

Ahmed Elkholy
