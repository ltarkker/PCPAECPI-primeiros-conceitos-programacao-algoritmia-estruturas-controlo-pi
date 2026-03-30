int co1, co2;
Console.Write("Insira o valor de x: ");
co1 = Convert.ToInt32(Console.ReadLine());

Console.Write("Insira o valor de y: ");
co2 = Convert.ToInt32(Console.ReadLine());

if (co1 > 0 && co2 > 0)
    Console.Write("A coordenada é ({0} {1}).", co1, co2);
else if (co1 < 0 && co2 < 0)
    Console.Write("A coordenada é ({0} {1}).", co1, co2);
else if (co1 < 0 && co2 > 0)
    Console.Write("A coordenada é ({0} {1}).", co1, co2);
else if (co1 > 0 && co2 < 0)
    Console.Write("A coordenada é ({0} {1}).", co1, co2);
else if (co1 == 0 && co2 == 0)
    Console.Write("A coordenada é ({0} {1}).", co1, co2);