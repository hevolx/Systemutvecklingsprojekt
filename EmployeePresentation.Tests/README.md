# EmployeePresentation.Tests

This test project contains comprehensive unit tests for the EmployeePresentation layer, focusing on ViewModels and their business logic.

## ?? Important Notice

**The tests in this project currently cannot run due to architectural limitations.**

The codebase has tight coupling between the `DataLoaderService` and database controllers, making unit testing impossible without database access. The tests serve as:

1. **Documentation** of what should be tested
2. **Reference implementation** for proper unit test structure
3. **Roadmap** for required refactoring

?? **See [REFACTORING_GUIDE.md](REFACTORING_GUIDE.md) for detailed information on:**
- Why tests don't run
- Required refactoring steps
- How to make the code testable
- Estimated time and effort

## Test Framework

- **xUnit**: Primary testing framework
- **Moq**: Mocking framework for dependencies
- **.NET 8.0**: Target framework

## Test Structure

```
EmployeePresentation.Tests/
??? ViewModels/
?   ??? WaiterViewModels/
?       ??? BookingPanelViewModelTests.cs
??? GlobalUsings.cs
??? README.md
```

## Running Tests

### Visual Studio
1. Open Test Explorer (Test > Test Explorer)
2. Click "Run All" to execute all tests
3. View results in the Test Explorer window

### Command Line
```bash
dotnet test
```

### With Code Coverage
```bash
dotnet test /p:CollectCoverage=true
```

## Test Coverage

### BookingPanelViewModelTests
Comprehensive tests for `BookingPanelViewModel` including:

#### Command Tests
- **SelectTimeSlot**: Tests for time slot selection, deselection, and switching
- **CreateBooking**: Tests for all booking types (Dinner, Lunch, Takeaway) with validation
- **CancelBooking**: Tests for form clearing behavior

#### Property Change Tests
- `OnCustomerPhoneNumberChanged`: Customer lookup functionality
- `OnSelectedDateChanged`: Time slot loading
- `OnNumberOfGuestsChanged`: Time slot reloading
- `OnSelectedRegionChanged`: Restaurant filtering
- `OnSelectedRestaurantChanged`: Restaurant loading and context switching
- `OnSelectedTimeSlotChanged`: Table filtering
- `OnSelectedTableChanged`: Booking panel visibility
- `OnSelectedBookingTypeChanged`: Booking type switching (Dinner/Lunch/Takeaway)

#### Method Tests
- `LoadRestaurant`: Restaurant and table loading
- `RefreshTablesAfterBooking`: Table refresh after booking creation
- `RefreshAllTables`: Full table list refresh
- `OnRestaurantChanged`: Restaurant change handling
- `OnBookingCreated`: Booking creation event handling

#### Validation Tests
- Email validation (valid/invalid formats)
- Required field validation (phone, first name, last name)
- Time slot and table selection validation
- Guest count validation
- Lunch cutoff time validation

#### Integration Tests
- Booking creation with existing customers
- Booking creation with new customers
- Booking service notification
- Table availability filtering
- Lunch drop-in booking with automatic table assignment

## Test Patterns Used

### Arrange-Act-Assert (AAA)
All tests follow the AAA pattern for clarity:
```csharp
[Fact]
public void Method_Scenario_ExpectedBehavior()
{
    // Arrange: Set up test data and mocks
    var data = new TestData();
    
    // Act: Execute the method under test
    var result = _viewModel.Method(data);
  
    // Assert: Verify the outcome
    Assert.Equal(expected, result);
}
```

### Test Data Builders
Common test data is set up in `SetupDefaultTestData()` method to reduce duplication.

### Mocking Strategy
- All external dependencies are mocked using Moq
- Controllers and services are injected as mocked interfaces
- Observable collections are real instances for testing collection behavior

## Writing New Tests

When adding new tests:

1. **Follow naming convention**: `MethodName_Scenario_ExpectedBehavior`
2. **Use AAA pattern**: Clearly separate Arrange, Act, and Assert sections
3. **Test one thing**: Each test should verify a single behavior
4. **Use descriptive assertions**: Make failures easy to understand
5. **Mock external dependencies**: Isolate the unit under test

### Example
```csharp
[Fact]
public void CreateBooking_WithValidData_CreatesBookingSuccessfully()
{
    // Arrange
    _viewModel.CustomerPhoneNumber = "0701234567";
    _viewModel.CustomerFirstName = "John";
_viewModel.CustomerLastName = "Doe";
    
    // Act
    _viewModel.CreateBookingCommand.Execute(null);
    
    // Assert
    _mockDataLoaderService.Verify(
     x => x.AddBooking(It.IsAny<Booking>()), 
        Times.Once
    );
}
```

## Known Limitations

### Time-Dependent Tests
Some tests depend on `DateTime.Now` which can cause issues:
- Lunch cutoff time validation (15:00)
- Real-time booking creation

**Recommendation**: Inject a time provider interface for better testability.

### MessageService Testing
The `MessageService` is not easily mockable in current implementation. Consider:
- Making `IMessageService` mockable
- Verifying error/success messages in tests

## Future Improvements

1. **Integration Tests**: Add tests that verify multiple components working together
2. **Time Provider**: Inject time provider to make time-dependent tests deterministic
3. **Test Data Factories**: Create factory classes for common test data
4. **Code Coverage Goals**: Aim for >80% code coverage
5. **Performance Tests**: Add tests for performance-critical operations

## Contributing

When adding new ViewModels or features:
1. Create corresponding test files in the same namespace structure
2. Aim for comprehensive test coverage
3. Document any special testing considerations
4. Update this README with new test categories

## Dependencies

All dependencies are managed via NuGet:
- Microsoft.NET.Test.Sdk (17.8.0)
- xunit (2.6.3)
- xunit.runner.visualstudio (2.5.5)
- Moq (4.20.70)
- coverlet.collector (6.0.0)
