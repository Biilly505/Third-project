//Arash Imani 
Console.Clear();
Console.Write("Enter your salary: ");
var num = Convert.ToDouble(Console.ReadLine());

if (num < 100)
{
    Console.WriteLine("You are not required to pay taxes");
}
if (num >= 100 && num < 200)
{
    var extra = num - 100;
    var tax = extra * 0.05;
    var total = num - tax;
    Console.WriteLine($"Your total salary after taxes being paid is {total}$");
}

if (num >= 200)
{
    var extra1 = num - 200;
    var tax = extra1 * 0.09;
    var total2 = num - tax;
    Console.WriteLine($"Your total salary after taxes being paid is {total2}$");
}