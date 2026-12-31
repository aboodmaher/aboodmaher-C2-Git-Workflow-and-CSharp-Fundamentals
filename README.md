# aboodmaher-C2-Git-Workflow-and-CSharp-Fundamentals


# Retail Sales Commission System

.NET 10 C# console application that  applies the company's compensation policy correctly , calculates sales achievement, tiered commission rates, 
return-rate penalties, performance bonuses, and final compensation using `decimal` precision.

## Features

- **Input Validation:** Validates inputs and reports errors through a centralized `errorMessage` output block.
- **Zero-Sales Guard:** Returns a `0%` commission rate when gross sales are `0`.
- **Tiered Commission Rates:** Applies commission tiers based on target achievement percentage.
- **Return-Rate Penalty:** Applies a `50%` commission deduction when the return rate exceeds `10%`.
- **Formatted Report:** Outputs monetary values with `N2` formatting, scaled percentages, and clean section separators.


## How to Run

powershell
dotnet run --project SalesCommission