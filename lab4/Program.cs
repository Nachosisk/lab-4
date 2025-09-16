Console.WriteLine("введите n");
double n = Convert.ToDouble(Console.ReadLine());
double s = 0;
double p = 1;
for(double i = 0; i <= n; i++)
{
    if (i % 2 == 0)
    {
        s += i;
    }
    else
    {
        p *= i;
    }
    }
Console.WriteLine(s);
Console.WriteLine(p);