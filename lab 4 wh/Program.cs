Console.WriteLine("введите n");
double n = Convert.ToDouble(Console.ReadLine());
double s = 0;
double p = 1;
double i = 0;
while (i <= n)
{
    if (i % 2 == 0)
    {
        s += i;
        i++;
    }
    else
    {
        p *= i;
        i++;
    }
}
Console.WriteLine(s);
Console.WriteLine(p);