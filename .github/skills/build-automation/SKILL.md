---
name: build-automation
description: "Build Automation Skill: dotnet CLI commands for building, testing, and reporting for C# Blazor projects."
license: MIT
metadata:
  version: 1.0.0
  author: Orchestrator Team
  purpose: "Build and test automation"
---

# Build Automation Skill

## Purpose

Automate C# build, test execution, and coverage reporting using dotnet CLI.

## Common dotnet Commands

### Build

```bash
# ✅ Build solution
dotnet build

# ✅ Build with warnings as errors
dotnet build /p:TreatWarningsAsErrors=true

# ✅ Build specific project
dotnet build src/MyProject.csproj

# ✅ Build in Release mode
dotnet build -c Release
```

### Test

```bash
# ✅ Run all tests
dotnet test

# ✅ Run tests with short output (default for agents — small context)
dotnet test --nologo -v q --logger "console;verbosity=minimal"

# ⚠️ Detailed output — only for a human debugging locally, never in agents
dotnet test --logger="console;verbosity=detailed"

# ✅ Run specific test class
dotnet test --filter "FullyQualifiedName~AuthServiceTests"

# ✅ Run tests with code coverage
dotnet test /p:CollectCoverage=true /p:CoverageFormat=opencover

# ✅ Run tests and generate HTML coverage report
dotnet test /p:CollectCoverage=true /p:CoverageFormat=opencover /p:ExcludeByAttribute="Obsolete,GeneratedCodeAttribute"
```

### Clean & Restore

```bash
# ✅ Clean build artifacts
dotnet clean

# ✅ Restore NuGet packages
dotnet restore

# ✅ Clean + Restore + Build
dotnet clean && dotnet restore && dotnet build
```

## Build + Test Workflow

### Single Slice Test

```bash
#!/bin/bash

# Build
echo "🔨 Building solution..."
if ! dotnet build; then
    echo "❌ Build failed"
    exit 1
fi

# Run tests for specific slice
echo "✅ Build successful"
echo "🧪 Running tests for slice..."
if ! dotnet test --filter "AuthServiceTests"; then
    echo "❌ Tests failed"
    exit 1
fi

echo "✅ All tests passed"
```

### Full Project Test

```bash
#!/bin/bash

# Clean
echo "🧹 Cleaning..."
dotnet clean

# Restore
echo "📦 Restoring packages..."
dotnet restore

# Build
echo "🔨 Building..."
if ! dotnet build; then
    echo "❌ Build failed"
    exit 1
fi

# Test with coverage
echo "🧪 Running all tests..."
if ! dotnet test /p:CollectCoverage=true /p:CoverageFormat=opencover; then
    echo "❌ Tests failed"
    exit 1
fi

# Report
echo "✅ All tests passed"
echo "📊 Coverage report generated"
```

## Build Status Indicators

### Success Indicators

```
✅ Build successful (5.2s)
✅ 12/12 tests passed (3.4s)
✅ Coverage: 87.5% line, 81.2% branch
✅ No compiler warnings
✅ Ready for review
```

### Failure Indicators

```
❌ Build failed:
  CS0246: The type or namespace name 'LoginRequest' could not be found
  
❌ Tests failed:
  2/12 failed
  
  FAILED AuthServiceTests.LoginAsync_WithWrongPassword_ReturnsFalse
  Expected: False
  Actual: True
  
  FAILED TokenServiceTests.GenerateToken_WithExpiredUser_ReturnsNull
  System.InvalidOperationException: User is expired
```

## Diagnostic Commands

### List All Tests

```bash
dotnet test --list-tests
```

### Run Specific Test

```bash
# Run single test method
dotnet test --filter "AuthServiceTests.LoginAsync_WithValidCredentials_ReturnsToken"

# Run all tests in a class
dotnet test --filter "ClassName=AuthServiceTests"

# Run by namespace
dotnet test --filter "FullyQualifiedName~YourNamespace.Services"
```

### Check for Issues

```bash
# Run linting (if StyleCop/Roslyn analyzers configured)
dotnet build /p:TreatWarningsAsErrors=true

# Check for security issues
dotnet list package --vulnerable
```

## CI/CD Integration

### GitHub Actions Example

```yaml
name: Build and Test

on: [push, pull_request]

jobs:
  build:
    runs-on: ubuntu-latest
    
    steps:
    - uses: actions/checkout@v3
    
    - name: Setup .NET
      uses: actions/setup-dotnet@v3
      with:
        dotnet-version: '8.0.x'
    
    - name: Restore
      run: dotnet restore
    
    - name: Build
      run: dotnet build
    
    - name: Test
      run: dotnet test --logger="trx;LogFileName=test-results.trx" /p:CollectCoverage=true
    
    - name: Upload coverage
      uses: codecov/codecov-action@v3
      with:
        files: ./coverage.opencover.xml
```

## Coverage Targets

| Level | Target | Status |
|-------|--------|--------|
| Service layer | > 90% | Strict (most logic here) |
| Repository layer | > 85% | Strict (data access) |
| Component logic | > 70% | Moderate (hard to test UI) |
| Overall project | > 80% | Standard |

## Test Execution Checklist

- [ ] No build errors
- [ ] No compiler warnings (or justified)
- [ ] All unit tests pass
- [ ] Code coverage > 80%
- [ ] No performance regressions
- [ ] All mocks behave correctly
- [ ] Edge cases covered

## Reporting

### Summary Format

```json
{
  "build": {
    "status": "success",
    "duration_ms": 5230,
    "warnings": 0,
    "errors": 0
  },
  "tests": {
    "total": 45,
    "passed": 45,
    "failed": 0,
    "skipped": 0,
    "duration_ms": 8450
  },
  "coverage": {
    "lines": 87.5,
    "branches": 81.2,
    "methods": 92.1
  },
  "status": "✅ READY"
}
```
