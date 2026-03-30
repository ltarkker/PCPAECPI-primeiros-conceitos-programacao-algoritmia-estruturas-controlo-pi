int chk_year;
Console.Write("Escreva um ano: ");
chk_year = Convert.ToInt32(Console.ReadLine());

if ((chk_year % 400) == 0)
{
    Console.WriteLine("É um ano bissexto.\n", chk_year);
}
else if ((chk_year % 100) == 0)
{
    Console.WriteLine("Não é um ano bissexto.\n", chk_year);
}
else if ((chk_year % 4) == 0)
{
    Console.WriteLine("É um ano bissexto.\n", chk_year);
}
else
{
    Console.WriteLine("Não é um ano bissexto.\n", chk_year);
}