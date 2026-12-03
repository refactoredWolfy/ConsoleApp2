# C# Practice – Beginner to Intermediate

## Overview

This project contains three C# programming exercises with
progressively increasing difficulty. The goal is to strengthen
fundamental programming skills, logical thinking, collection
management and object-oriented programming (OOP).

All exercises are implemented in a single `Program.cs` file
without using LINQ.

## Technologies

- C#
- .NET
- Console Application
- Object-Oriented Programming (OOP)

## Exercise 1 – Beginner

### Number Analyser

A console application that accepts an integer and determines
its mathematical properties.

#### Features

- Input validation using `int.TryParse()`
- Repeated input prompts until valid input is provided
- Positive, negative and zero classification
- Even and odd classification

#### Example Output

```text
Enter a number: -7
Negative
Odd
```

## Exercise 2 – Beginner Plus

### Tennis Ranking Analyser

A program that analyses a collection of tennis ranking points
using traditional loops and collection methods.

#### Features

- Calculation of total ranking points
- Calculation of average ranking points
- Identification of the highest ranking value
- Filtering players with at least 300 points
- Sorting qualified players in descending order
- Implementation without LINQ

#### Example Output

```text
Total: 1720
Average: 286.67
Highest: 600
Qualified players: 600, 450, 320
```

## Exercise 3 – Intermediate

### Tennis Court Booking System

An object-oriented booking system that manages tennis court
reservations, cancellations and revenue calculations.

#### Features

- Constructor and parameter validation
- Encapsulation using read-only properties and private setters
- Maximum booking capacity of 12 hours
- Booking and cancellation management
- Revenue calculation
- State preservation during unsuccessful operations
- Protection against integer overflow in capacity checks
- Reusable private validation method

#### Example Output

```text
True
False
True
False
75
```

## Concepts Practised

| Concept | Application |
|---|---|
| Variables and data types | All exercises |
| Conditional statements | Decision-making |
| Loops | Input validation and iteration |
| Collections | Ranking point management |
| Exception handling | Parameter validation |
| Encapsulation | Protecting object state |
| Constructors | Object initialisation |
| Constants | Maximum booking capacity |
| Static methods | Validation and code organisation |
| Sorting | Ascending and descending order |
| State management | Booking and cancellation logic |

## Project Structure

```text
CSharp-Practice/
├── Program.cs
└── README.md
```

## Getting Started

### Prerequisites

- .NET SDK
- Visual Studio, Visual Studio Code or JetBrains Rider

### Running the Application

Create a new console project:

```bash
dotnet new console -n CSharpPractice
cd CSharpPractice
```

Replace the generated `Program.cs` with the solution provided
in this repository.

Run the application:

```bash
dotnet run
```

## Learning Objectives

- Strengthen fundamental C# programming skills
- Develop clean and maintainable code
- Improve logical thinking and problem-solving
- Understand object-oriented design principles
- Handle invalid input and edge cases correctly
- Maintain consistent object state
- Build a strong foundation before progressing to advanced C#
  concepts

## Future Improvements

- Implement collection operations using LINQ
- Introduce unit testing with xUnit
- Manage multiple tennis courts
- Implement date-based reservations
- Introduce interfaces and dependency injection
- Add persistent data storage

## Purpose

This repository is part of my continuous journey towards
becoming a professional C# and .NET developer.

The focus is on consistent improvement, clean code,
problem-solving and a deeper understanding of software
development principles.
