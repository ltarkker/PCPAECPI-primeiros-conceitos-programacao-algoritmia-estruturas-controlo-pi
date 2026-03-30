int num1, num2, num3;

Console.Write("Escreva 1st nº: ");
num1 = Convert.ToInt32(Console.ReadLine());

Console.Write("Escreva 2st nº: ");
num2 = Convert.ToInt32(Console.ReadLine());

Console.Write("Escreva 3st nº: ");
num3 = Convert.ToInt32(Console.ReadLine());

if (num1 > num2)
{
    if (num1 > num3)
    {
        Console.Write("O 1º Número é o maior entre três.\n\n");
    }
    else
    {
        Console.Write("O terceiro número é o maior entre três.\n\n");
    }
}
else if (num2 > num3)
{
    Console.Write("O 2º Número é o maior entre três\n\n");
}
else
{
    Console.Write("O terceiro número é o maior entre três\n\n");
}