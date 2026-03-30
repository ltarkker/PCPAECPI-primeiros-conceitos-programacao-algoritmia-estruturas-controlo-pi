float PerHeight;
Console.Write("Insira a altura da pessoa (em centímetros): ");
PerHeight = Convert.ToInt32(Console.ReadLine());

if (PerHeight < 150.0)
{
    Console.Write("A pessoa é anã.\n\n");
}
else if ((PerHeight >= 150.0) && (PerHeight <= 165.0))
{
    Console.Write("A pessoa tem uma altura média.\n\n");
}
else if ((PerHeight >= 165.0) && (PerHeight <= 195.0))
{
    Console.Write("A pessoa é alta.\n\n");
}
else
{
    Console.Write("Altura anormal.\n\n");
}