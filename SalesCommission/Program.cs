//EMPLOYEE DATA:

string employeeName = "Mona Adel";
decimal basicSalary = 8000m;
decimal grossSales = 210000m;
decimal returnedProducts = 6000m;
decimal monthlyTarget = 120000m;

//VALIDATION :
bool isValid = true;
string errorMessage = "";

if (isValid)
{

    decimal netSales = grossSales - returnedProducts;

    Console.WriteLine($"Employee Name: {employeeName}");
    Console.WriteLine($"Net Sales: {netSales:N2} EGP");
}
else
{
    Console.WriteLine(errorMessage);
}