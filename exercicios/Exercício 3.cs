int num;
Console.Write("Escreva um inteiro: ");
num = Convert.ToInt32(Console.ReadLine());

if (num >= 0)
{
    Console.WriteLine("É um nº positivo.\n", num);
}
else
{
    Console.WriteLine("É um nº negativo. \n", num);
}