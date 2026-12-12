# E-Commerce Payment Processing System

A C# console-based application that simulates an E-Commerce Payment Processing System by handling multiple payment methods through a common payment processing structure.

The application supports Credit Card and PayPal payments and generates payment receipts displaying transaction amounts in Indian Rupees (₹).

## Key Concepts Demonstrated

This project demonstrates the implementation of fundamental Object-Oriented Programming (OOP) concepts:

- **Abstraction:** Defining a common payment processing structure using an abstract class.
- **Inheritance:** Extending the base payment processor for different payment methods.
- **Method Overriding:** Implementing payment-specific processing logic.
- **Runtime Polymorphism:** Processing different payment types through a common base class reference.
- **Collections:** Managing multiple payment transactions using `List<T>`.

## Technologies Used

- C#
- .NET 8
- Visual Studio 2022
- Git and GitHub

## Project Structure

```text
PaymentProcessingSystem/
│
├── PaymentProcessingSystem.csproj
├── Program.cs
├── PaymentProcessor.cs
├── CreditCardProcessor.cs
├── PayPalProcessor.cs
├── README.md
└── .gitignore
```

## Getting Started

### Prerequisites

Before running this project, make sure you have:

- Visual Studio 2022
- .NET 8 SDK
- Git

### Clone the Repository

Open a terminal or command prompt and execute:

```bash
git clone https://github.com/Rahava-Prasanna/E-Commerce-Payment-Processing-System.git
```

Navigate to the project folder:

```bash
cd E-Commerce-Payment-Processing-System
```

### Run the Application

Run the following command:

```bash
dotnet run
```

Alternatively, open `PaymentProcessingSystem.sln` in Visual Studio 2022 and press `Ctrl + F5` to execute the application.

## Project Objective

To understand and implement fundamental C# and Object-Oriented Programming concepts through a practical E-Commerce payment processing scenario.
