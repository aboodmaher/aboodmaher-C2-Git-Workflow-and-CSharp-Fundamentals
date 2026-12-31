// ============ EMPLOYEE DATA ============
using System.Net.WebSockets;
using System.Globalization;

string employeeName = "Mona Adel";
decimal basicSalary = 8000m;
decimal grossSales = 210000m;
decimal returnedProducts = 6000m;
decimal monthlyTarget = 120000m;

// ============ VALIDATION ============
bool isValid = true;
string errorMessage = "";

if (basicSalary < 0m)
{
    isValid = false;
    Console.WriteLine( errorMessage = "Error: Basic salary cannot be negative.");
}
else if (grossSales < 0m)
{
    isValid = false;
    Console.WriteLine(errorMessage = "Error: Gross sales cannot be negative.");
}
else if (returnedProducts < 0m)
{
    isValid = false;
    Console.WriteLine(errorMessage = "Error: Returned products value cannot be negative.");
}
else if (returnedProducts > grossSales)
{
    isValid = false;
    Console.WriteLine(errorMessage = "Error: Returned products value cannot exceed gross sales.");
}

else if (monthlyTarget <= 0m)
{
    isValid = false;
    Console.WriteLine(errorMessage = "Error: Monthly target must be greater than zero.");
}


if (isValid)
{
    // ============ CALCULATIONS ============
    decimal netSales = grossSales - returnedProducts;

    decimal achievementPct = (netSales / monthlyTarget) * 100m;

    decimal returnRate = grossSales == 0m ? 0m : (returnedProducts / grossSales) * 100m;
    decimal returnRatePct = grossSales == 0m ? 0m : (returnedProducts / grossSales) * 100m;
    
    decimal commissionRatePct;
    if (achievementPct < 50m)
        commissionRatePct = 0m;
    else if (achievementPct < 100m)
        commissionRatePct = 2m;
    else if (achievementPct < 150m)
        commissionRatePct = 5m;
    else
        commissionRatePct = 8m;

    decimal performanceBonus = (achievementPct >= 150m && returnRatePct <= 5m) ? 2000m : 0m;
    decimal originalCommission = netSales * (commissionRatePct / 100m);
    decimal commissionDeduction = returnRate > 10m ? originalCommission * 0.50m : 0m;
    decimal finalCommission = originalCommission - commissionDeduction;
    decimal finalCompensation = basicSalary + finalCommission + performanceBonus;
    string performanceStatus;
    if (achievementPct >= 150m)
        performanceStatus = "Outstanding";
    else if (achievementPct >= 100m)
        performanceStatus = "Target Achieved";
    else if (achievementPct >= 50m)
        performanceStatus = "Below Target";
    else
        performanceStatus = "Needs Improvement";


    // ============ REPORT ============
    var culture = CultureInfo.InvariantCulture;
    Console.WriteLine("MONTHLY SALES COMPENSATION REPORT");
    Console.WriteLine($"Employee Name       : {employeeName}");
    Console.WriteLine($"Basic Salary        : {basicSalary.ToString()} EGP");
    Console.WriteLine($"Gross Sales         : {grossSales.ToString()} EGP");
    Console.WriteLine($"Returned Products   : {returnedProducts.ToString()} EGP");
    Console.WriteLine($"Net Sales           : {netSales.ToString()} EGP");
    Console.WriteLine($"Monthly Target      : {monthlyTarget.ToString()} EGP");
    Console.WriteLine($"Target Achievement  : {achievementPct.ToString()}%");
    Console.WriteLine($"Return Rate         : {returnRatePct.ToString()}%");
    Console.WriteLine($"Commission Rate     : {commissionRatePct:0.##}%");
    Console.WriteLine($"Original Commission : {originalCommission.ToString()} EGP");
    Console.WriteLine($"Commission Deduction: {commissionDeduction.ToString()} EGP");
    Console.WriteLine($"Final Commission    : {finalCommission.ToString()} EGP");
    Console.WriteLine($"Performance Bonus   : {performanceBonus.ToString()} EGP");
    Console.WriteLine($"Final Compensation  : {finalCompensation.ToString()} EGP");
    Console.WriteLine($"Performance Status  : {performanceStatus}");
}
else
{
    Console.WriteLine("Cannot generate report due to validation errors.");
}


Console.WriteLine("press any key to exit...");
Console.ReadKey();
