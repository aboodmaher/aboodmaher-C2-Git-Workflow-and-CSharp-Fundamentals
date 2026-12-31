// ============ EMPLOYEE DATA ============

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
    errorMessage = "Error: Basic salary cannot be negative.";
}
else if (grossSales < 0m)
{
    isValid = false;
    errorMessage = "Error: Gross sales cannot be negative.";
}
else if (returnedProducts < 0m)
{
    isValid = false;
    errorMessage = "Error: Returned products value cannot be negative.";
}
else if (returnedProducts > grossSales)
{
    isValid = false;
    errorMessage = "Error: Returned products value cannot exceed gross sales.";
}

else if (monthlyTarget <= 0m)
{
    isValid = false;
    errorMessage = "Error: Monthly target must be greater than zero.";
}


if (isValid)
{
    // ============ CALCULATIONS ============
    decimal netSales = grossSales - returnedProducts;

    decimal achievementPct = (netSales / monthlyTarget) * 100m;

    decimal returnRate = grossSales == 0m ? 0m : (returnedProducts / grossSales) * 100m;
   
    
    decimal commissionRatePct;
    if (achievementPct < 50m)
        commissionRatePct = 0m;
    else if (achievementPct < 100m)
        commissionRatePct = 2m;
    else if (achievementPct < 150m)
        commissionRatePct = 5m;
    else
        commissionRatePct = 8m;

    decimal performanceBonus = (achievementPct >= 150m && returnRate <= 5m) ? 2000m : 0m;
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
    
    Console.WriteLine("===========================================================================");
    Console.WriteLine("                MONTHLY SALES COMPENSATION REPORT");
    Console.WriteLine("===========================================================================");
    Console.WriteLine($"Employee Name       : {employeeName}");
    Console.WriteLine($"Basic Salary        : {basicSalary.ToString("N2")} EGP");
    Console.WriteLine();
    Console.WriteLine("------------------------------------------------");
    Console.WriteLine($"Gross Sales         : {grossSales.ToString("N2")} EGP");
    Console.WriteLine($"Returned Products   : {returnedProducts.ToString("N2")} EGP");
    Console.WriteLine($"Net Sales           : {netSales.ToString("N2")} EGP");
    Console.WriteLine($"Monthly Target      : {monthlyTarget.ToString("N2")} EGP");
    Console.WriteLine($"Target Achievement  : {achievementPct.ToString("N2")}%");
    Console.WriteLine($"Return Rate         : {returnRate.ToString("N2")}%");
    Console.WriteLine();
    Console.WriteLine("------------------------------------------------");
    Console.WriteLine($"Commission Rate     : {commissionRatePct:0.##}%");
    Console.WriteLine($"Original Commission : {originalCommission.ToString("N2")} EGP");
    Console.WriteLine($"Commission Deduction: {commissionDeduction.ToString("N2")} EGP");
    Console.WriteLine($"Final Commission    : {finalCommission.ToString("N2")} EGP");
    Console.WriteLine($"Performance Bonus   : {performanceBonus.ToString("N2")} EGP");
    Console.WriteLine();
    Console.WriteLine("------------------------------------------------");
    Console.WriteLine($"Final Compensation  : {finalCompensation.ToString("N2")} EGP");
    Console.WriteLine($"Performance Status  : {performanceStatus}");
}
else
{
    Console.WriteLine($"Error: {errorMessage}");
}


Console.WriteLine("press any key to exit...");
Console.ReadKey();
