# Foody API Automation Tests

API automation testing project for the Foody System, developed using C#, NUnit and RestSharp.

## Technologies

- C#
- .NET 10
- NUnit 4.3.2
- RestSharp 114.1.0
- GitHub Actions

## Test Coverage

The project includes automated API tests covering:

- User authentication
- Food API operations
- HTTP status code validation
- Positive and negative test scenarios

## Test Execution

Run the tests locally using:

```bash
dotnet restore
dotnet test
```

## Continuous Integration

The project uses GitHub Actions to automatically restore dependencies, build the project and execute the API tests on pushes and pull requests to the `main` branch.

**Latest CI result:** 8 tests passed, 0 failed.