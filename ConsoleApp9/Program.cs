int sum = Convert.ToInt32(Console.ReadLine());
if (sum <=1000)
    
{
    Console.WriteLine("The sum is " + sum);
}
else if (sum > 1000 && sum < 5000)
{
    Console.WriteLine(sum - sum  * 5 / 100);
    Console.WriteLine(sum *5 / 100);
}
else if (sum >= 5000 && sum < 10000)
{
    Console.WriteLine(sum - sum  * 10 / 100);
    Console.WriteLine(sum * 10 / 100);
}
else if (sum >= 10000)
{
    Console.WriteLine(sum - sum * 15 / 100);
    Console.WriteLine(sum * 15 / 100);
}
