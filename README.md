# OOP Class Constructor

C# (.NET 10) console project demonstrating classes, constructors, default values and validation.

## Structure

- `OOP CLASS CONSTRUCTOR/Program.cs` – creates objects of every class and prints the results.
- `OOP CLASS CONSTRUCTOR/Models/` – one file per class:

| Class | Description | Constructor |
|---|---|---|
| `Student` | first name, last name, age, group | property defaults (Elvin Guliyev, 18, D4) |
| `Car` | brand, model, color, year, speed; `Start`, `Stop` | optional parameters (Honda Civic, White, 2022, 0) |
| `Rectangle` | area and perimeter | optional parameters (10 x 4) |
| `Book` | title, author, pages, price | 3 overloads: empty, title only, full |
| `Employee` | salary increase, annual salary | optional parameters (4, Kamran Safarov, 1800, Marketing) |
| `Circle` | area and circumference | optional parameter (radius 5) |
| `BankAccount` | `Deposit`, `Withdraw` with validation | optional parameters (AZ1003, Murad Hasanov, 300) |
| `Product` | `Sell`, `Restock` with validation | optional parameters (4, Mouse, 25, 20) |

## Run

```
dotnet run --project "OOP CLASS CONSTRUCTOR"
```
