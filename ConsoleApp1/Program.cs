//Arash Imani 
Console.Clear();
Console.Write("Enter your salary: ");
var num = Convert.ToDouble(Console.ReadLine());
var nut = 0D;
var nut1 = 0D;
var more = nut >= 100;
var more1 = nut1 >= 200;
var tatal = num * 0.95;
var total2 = num * 0.91;
if (num < 100)
    Console.WriteLine("You are not required to pay taxes");
if (num >= 100)
    Console.WriteLine($"Your total salary after taxes being paid is {tatal}$");
if (num >= 200)
    Console.WriteLine($"Your total salary after taxes being paid is {total2}$");