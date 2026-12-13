
//  EMPLOYEE DATA :

string employeeName = "Mona Adel";
decimal basicSalary = 8000m;
decimal grossSales = 210000m;
decimal returnedProducts = 6000m;
decimal monthlyTarget = 120000m;


//  VALIDATION :

bool isValid = true;
string errorMessage = "";

if (basicSalary < 0)
{
    isValid = false;
    errorMessage = "Error: Basic salary cannot be negative.";
}
else if (grossSales < 0)
{
    isValid = false;
    errorMessage = "Error: Gross sales cannot be negative.";
}
else if (returnedProducts < 0)
{
    isValid = false;
    errorMessage = "Error: Returned products value cannot be negative.";
}
else if (returnedProducts > grossSales)
{
    isValid = false;
    errorMessage = "Error: Returned products value cannot exceed gross sales.";
}
else if (monthlyTarget <= 0)
{
    isValid = false;
    errorMessage = "Error: Monthly target must be greater than zero.";
}


if (isValid)
{
    //  CALCULATIONS :

    decimal netSales = grossSales - returnedProducts;

    decimal achievementPercentage = (netSales / monthlyTarget) * 100;

    decimal commissionRate;

    if (achievementPercentage < 50)
    {
        commissionRate = 0m;
    }
    else if (achievementPercentage < 100)
    {
        commissionRate = 0.02m;
    }
    else if (achievementPercentage < 150)
    {
        commissionRate = 0.05m;
    }
    else
    {
        commissionRate = 0.08m;
    }

    decimal originalCommission = netSales * commissionRate;
    decimal returnRate = grossSales == 0 ? 0m : (returnedProducts / grossSales) * 100;
    decimal deduction = 0m;

    if (returnRate > 10)
    {
        deduction = originalCommission * 0.50m;
    }

    decimal finalCommission = originalCommission - deduction;
    decimal performanceBonus = 0m;

    if (achievementPercentage >= 150 && returnRate <= 5)
    {
        performanceBonus = 2000m;
    }

    decimal finalCompensation = basicSalary + finalCommission + performanceBonus;
    string performanceStatus;

    if (achievementPercentage >= 150)
    {
        performanceStatus = "Outstanding";
    }
    else if (achievementPercentage >= 100)
    {
        performanceStatus = "Target Achieved";
    }
    else if (achievementPercentage >= 50)
    {
        performanceStatus = "Below Target";
    }
    else
    {
        performanceStatus = "Needs Improvement";
    }

    Console.WriteLine("MONTHLY SALES COMPENSATION REPORT");
    Console.WriteLine($"Employee Name: {employeeName}");
    Console.WriteLine($"Basic Salary: {basicSalary:N2} EGP");
    Console.WriteLine($"Gross Sales: {grossSales:N2} EGP");
    Console.WriteLine($"Returned Products: {returnedProducts:N2} EGP");
    Console.WriteLine($"Net Sales: {netSales:N2} EGP");
    Console.WriteLine($"Monthly Target: {monthlyTarget:N2} EGP");
    Console.WriteLine($"Achievement: {achievementPercentage:N2}%");

    Console.WriteLine($"Return Rate: {returnRate:N2}%");
    Console.WriteLine($"Commission Rate: {commissionRate * 100:N2}%");
    Console.WriteLine($"Original Commission: {originalCommission:N2} EGP");
    Console.WriteLine($"Deduction: {deduction:N2} EGP");
    Console.WriteLine($"Final Commission: {finalCommission:N2} EGP");
    Console.WriteLine($"Performance Bonus: {performanceBonus:N2} EGP");

    Console.WriteLine($"Final Monthly Compensation: {finalCompensation:N2} EGP");
    Console.WriteLine($"Performance Status: {performanceStatus}");
}
else
{
    Console.WriteLine(errorMessage);
}
