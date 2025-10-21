# User Study MVC App

A minimal ASP.NET Core MVC application designed for developer workflow studies. This application contains intentional bugs and issues that represent common development challenges.

## Getting Started

1. **Prerequisites**: .NET 8 SDK
2. **Run the application**:
   ```bash
   cd UserStudyMvcApp
   dotnet restore
   dotnet run
   ```
3. **Access the app**: Open your browser to `https://localhost:5001` or `http://localhost:5000`

## Intentional Issues for Study

### 1. 🎯 Accessibility Bugs (Homepage)
**Location**: `Views/Home/Index.cshtml`

- **Missing Alt Attribute**: Featured image lacks `alt` attribute for screen readers
- **Unlabeled Form Inputs**: Calculator form inputs use `<span>` instead of proper `<label>` elements

**How to Fix**:
- Add `alt="Description of image content"` to the image
- Replace `<span>` with `<label for="inputId">` and add `id` attributes to inputs

### 2. 📦 Package Upgrade Bug
**Location**: `Controllers/HomeController.cs`

- **Current**: Uses `Contoso.Strings` v1.0.0 with `StringExtensions.ToTitle()` method
- **Issue**: When upgraded to v2.0.0, the namespace changes and method signature is different
- **Impact**: Code will break after package upgrade

**Simulation**: 
1. The app currently works with v1.0.0 (simulated with ContosoStrings.cs)
2. Upgrading to v2.0.0 will cause compilation errors
3. Developer must update code to match new API

### 3. 🐌 Performance Bug
**Location**: `Controllers/HomeController.cs` - `SlowOperation()` action

- **Issue**: Uses `Thread.Sleep(5000)` which blocks the server thread
- **Impact**: Poor performance, reduced server throughput, bad user experience

**How to Fix**:
- Replace `Thread.Sleep()` with `await Task.Delay()`
- Make the action method `async Task<IActionResult>`
- Consider if artificial delay is necessary

### 4. 🧪 Testing TODO
**Location**: `Services/CalculationService.cs` - `SafeDivide()` method

- **Issue**: Method lacks unit tests despite handling edge cases
- **TODO Comment**: Lists specific test cases that should be implemented

**Suggested Tests**:
- Normal division with positive numbers
- Division by zero handling
- Negative number scenarios
- Decimal precision cases
- Edge cases (infinity, NaN, very large/small numbers)

## Project Structure

```
UserStudyMvcApp/
├── Controllers/
│   └── HomeController.cs          # Main controller with bugs
├── Services/
│   └── CalculationService.cs      # Business logic with TODO
├── Views/
│   ├── Home/
│   │   ├── Index.cshtml          # Homepage with accessibility bugs
│   │   └── SlowOperation.cshtml  # Performance bug demonstration
│   └── Shared/
│       └── _Layout.cshtml        # Main layout template
├── Program.cs                     # Application entry point
├── UserStudyMvcApp.csproj        # Project file
├── ContosoStrings.cs             # Simulated package (represents v1.0.0)
└── README.md                     # This file
```

## Study Workflows Represented

1. **Accessibility Testing**: Identifying and fixing common web accessibility issues
2. **Dependency Management**: Handling breaking changes in package upgrades  
3. **Performance Optimization**: Identifying and resolving performance bottlenecks
4. **Test-Driven Development**: Writing unit tests for existing business logic

## Notes for Researchers

- Each bug type represents a different aspect of software development workflow
- Comments in code clearly indicate what needs to be fixed
- The application is fully functional to allow realistic debugging experience
- Minimal codebase keeps focus on the specific issues being studied