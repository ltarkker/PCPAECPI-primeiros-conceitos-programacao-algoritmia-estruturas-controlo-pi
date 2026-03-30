int m, n;
Console.Write("Valor de m:");
m = Convert.ToInt32(Console.ReadLine());

if (m != 0)
{
    if (m > 0)
        n = 1;
    else
        n = -1;
}
else
{
    n = 0;
}
Console.Write("O valor de m = {0} \n", m);
Console.Write("O valor de n = {0} \n\n", n);