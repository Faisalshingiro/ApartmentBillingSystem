# Testing Guide for Apartment Billing System

This document provides comprehensive guidelines for testing the Apartment Billing System application.

## Test Projects Structure

The solution includes two test projects:

### 1. Unit Tests (`ApartmentBillingSystem.UnitTests`)
- **Framework**: xUnit
- **Purpose**: Test individual components in isolation
- **Location**: `ApartmentBillingSystem.UnitTests/`
- **Dependencies**: Main project reference only

### 2. Integration Tests (`ApartmentBillingSystem.IntegrationTests`)
- **Framework**: xUnit with ASP.NET Core testing utilities
- **Database**: In-memory SQLite
- **Purpose**: Test component interactions and full request pipelines
- **Location**: `ApartmentBillingSystem.IntegrationTests/`
- **Dependencies**: Main project, Entity Framework SQLite, ASP.NET Core MVC Testing

## Running Tests

### Run All Tests
```bash
dotnet test
```

### Run Specific Test Project
```bash
# Unit tests only
dotnet test ApartmentBillingSystem.UnitTests/

# Integration tests only
dotnet test ApartmentBillingSystem.IntegrationTests/
```

### Run Tests with Coverage
```bash
dotnet test --collect:"XPlat Code Coverage"
```

### Run Tests in Verbose Mode
```bash
dotnet test --verbosity normal
```

## Unit Testing Guidelines

### Test Naming Convention
- Use descriptive names: `MethodName_Condition_ExpectedResult`
- Example: `Apartment_CanBeCreated_WithDefaultValues`

### Test Structure (Arrange-Act-Assert)
```csharp
[Fact]
public void Apartment_CanSetProperties()
{
    // Arrange
    var apartment = new Apartment();

    // Act
    apartment.RoomNumber = "A101";

    // Assert
    Assert.Equal("A101", apartment.RoomNumber);
}
```

### What to Test in Unit Tests
- Model property validation and default values
- Business logic calculations
- Data transformations
- Edge cases and boundary conditions

## Integration Testing Guidelines

### Database Setup
Integration tests use an in-memory SQLite database that:
- Is created fresh for each test class
- Ensures test isolation
- Provides fast execution
- Maintains referential integrity

### Test Categories
1. **Controller Tests**: Test HTTP endpoints and responses
2. **Data Access Tests**: Test Entity Framework operations
3. **End-to-End Tests**: Test complete user workflows

### Test Data Management
- Each test creates its own data
- Tests clean up after execution
- No shared state between tests

## Sample Test Commands

### Run Specific Test
```bash
dotnet test --filter "Apartment_CanBeCreated_WithDefaultValues"
```

### Run Tests by Category
```bash
dotnet test --filter "Category=Unit"
dotnet test --filter "Category=Integration"
```

### Run Tests and Generate Report
```bash
dotnet test --logger "trx;LogFileName=test_results.trx"
```

## Best Practices

### Unit Tests
- Keep tests fast and focused
- Mock external dependencies
- Test one thing at a time
- Use Theory attributes for parameterized tests

### Integration Tests
- Test realistic scenarios
- Use actual database operations
- Test error conditions
- Verify data integrity

### General
- Write meaningful assertions
- Keep test code clean and maintainable
- Use descriptive test names
- Regular run tests as part of CI/CD

## Troubleshooting

### Common Issues
1. **Database Connection**: Ensure SQLite package is properly installed
2. **Missing References**: Verify project references are correct
3. **Test Isolation**: Check that tests don't share state

### Debugging Tests
```bash
# Run tests with detailed output
dotnet test --verbosity detailed

# Run a single test in debug mode (in IDE)
# Set breakpoint and run specific test
```

## Adding New Tests

### When Adding a New Model
1. Create corresponding test file in `UnitTests/Models/`
2. Test properties, validation, and business logic
3. Add parameterized tests for edge cases

### When Adding a New Controller
1. Create test file in `IntegrationTests/Controllers/`
2. Test all endpoints (GET, POST, PUT, DELETE)
3. Test success and failure scenarios
4. Verify response formats and status codes

### When Adding Business Logic
1. Create unit tests for the logic
2. Create integration tests for data persistence
3. Test error handling and edge cases

## Test Coverage Goals

- **Models**: 90%+ coverage
- **Controllers**: 80%+ coverage  
- **Business Logic**: 95%+ coverage
- **Data Access**: 85%+ coverage

## Continuous Integration

Configure your CI pipeline to:
1. Run all tests on every commit
2. Fail build if any test fails
3. Generate coverage reports
4. Enforce minimum coverage thresholds
