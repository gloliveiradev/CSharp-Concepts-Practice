# CSharp Concepts Practice

Hands-on C# practice repository with focused console projects that review language basics, object-oriented programming, collections, exceptions, and LINQ/delegates.

## Repository Structure

- `01-Logic-Programming-Recap`: introductory logic and console input/output exercises.
- `02-Classes-Attributes-Methods-StaticMembers`: class modeling and encapsulation exercises.
- `03-Memory-Behavior-Arrays-Lists`: arrays, lists, matrices, nullable types, and memory behavior.
- `04-Special-Topics-CSharp`: small experiments with core string utilities.
- `05-Enumerations-And-Compositions`: enums and composition-based modeling.
- `06-Inheritance-Polymorphism`: inheritance and polymorphism scenarios.
- `07-Using-Exceptions-Custom-Exception`: domain validation and custom exception handling.
- `08-Using-Statement`: resource cleanup using `using` and I/O handling.
- `09-Generics-Set-Dictionary`: generic service patterns and collection concepts.
- `10-Lambda-Delegates-Linq`: delegates, actions, comparison patterns, and lambdas.

## Prerequisites

- .NET SDK installed (projects target `netcoreapp3.1`, `net5.0`, or `net6.0`).
- Optional: Visual Studio or Visual Studio Code.

## Running a Project

From the repository root:

```bash
dotnet run --project "09-Generics-Set-Dictionary/Generics/Generics/Generics.csproj"
```

Or build a full solution:

```bash
dotnet build "05-Enumerations-And-Compositions/Enum/Enum.sln"
```

## Goal

Keep each project small, readable, and focused on one concept at a time while practicing clean naming, clear console output, and safe validation rules.
