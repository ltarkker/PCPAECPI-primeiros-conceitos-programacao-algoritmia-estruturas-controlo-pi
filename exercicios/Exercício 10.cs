int p, c, m;

Console.Write("Insira as notas de Física: ");
p = Convert.ToInt32(Console.ReadLine());

Console.Write("Insira as notas de Química: ");
c = Convert.ToInt32(Console.ReadLine());

Console.Write("Insira as notas de Matemática: ");
m = Convert.ToInt32(Console.ReadLine());


Console.Write("Notas finais: {0}\n", m + p + c);
Console.Write("Notas finais de matemática e física: {0}\n", m + p);


if (m >= 65)
    if (p >= 55)
        if (c >= 50)
            if ((m + p + c) >= 180 || (m + p) >= 140)
                Console.Write("Está admitido.");
                else
                    Console.Write("Não está admitido.");
                    else
                        Console.Write("Não está admitido.");
                        else
                            Console.Write("Não está admitido.");
                            else
                                Console.Write("Não está admitido.");