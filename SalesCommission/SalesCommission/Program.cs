// ============ EMPLOYEE DATA ============
string employeeName = "Mona Adel";
decimal basicSalary = 8000m;
decimal grossSales = 210000m;
decimal returnedProducts = 6000m;
decimal monthlyTarget = 120000m;

// ============ VALIDATION ============
bool isValid = true;
string errorMessage = "";

if (isValid)
{
   
}

else
{

}


// ============ CALCULATIONS ============
decimal netSales = grossSales - returnedProducts;

decimal achievementPct = (netSales / monthlyTarget) * 100m;

decimal commissionRatePct;
if (achievementPct < 50m)
    commissionRatePct = 0m;
else if (achievementPct < 100m)
    commissionRatePct = 2m;
else if (achievementPct < 150m)
    commissionRatePct = 5m;
else
    commissionRatePct = 8m;