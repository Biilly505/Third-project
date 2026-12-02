//Arash Imani 
Console.Clear();
Console.Write("number 1/3: ");
var num1=Convert.ToDouble(Console.ReadLine());
Console.Write("number 2/3: ");
var num2=Convert.ToDouble(Console.ReadLine());
Console.Write("number 3/3: ");
var num3=Convert.ToDouble(Console.ReadLine());
if (num1 > num2 && num1 > num3)
{
    Console.WriteLine($"Number ({num1}) is the biggest");
}
if (num2 > num1 && num2 > num3)
{
    Console.WriteLine($"Number ({num2}) is the biggest");
}
if (num3 > num1 && num3 > num2)
{
    Console.WriteLine($"Number ({num3}) is the biggest");
}