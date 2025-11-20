
Console.Write("Введите год: ");
double p1 = Convert.ToDouble(Console.ReadLine());
Console.Write("Введите месяц рождения: ");
double p2 = Convert.ToDouble(Console.ReadLine());
Console.Write("Введите год: ");
double c1 = Convert.ToDouble(Console.ReadLine());
Console.Write("Введите месяц сегодняшние: ");
double c2 = Convert.ToDouble(Console.ReadLine());

double t;
t = c1 - p1;
double c;
c = c2 - p2;
/*double c22;
c22 = n % 12;

double i;
i = c2 % 10;
double z;
z = c2 % 100;

double p = c22 % 10;
double o = c22 % 100;
/*double u;
u = i + p;
double y;
y = z + p;
/*double c222 = b - 1;
double c6;
c6 = t % 10;
double c9 = Math.Round(c6, 0);

if (p1 < c1)
{*/
    Console.WriteLine($"Лет: {t}. Месяцев: {c}.");
/*}
else if (p2 < c2)
{
    Console.WriteLine($"Первый старше.");
}
else if (p3 < c3)
{
    Console.WriteLine($"Первый старший.");
}
else if (p1 == c1)
{
    Console.WriteLine($"Ровесники.");
}
else
{
    Console.WriteLine($"Второй старше.");
}*/