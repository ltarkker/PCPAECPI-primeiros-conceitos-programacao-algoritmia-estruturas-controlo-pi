using System;

class Program
{
    static void Main(string[] args)
    {
        int numDiscos = 3;
        char origem = 'A', destino = 'B', auxiliar = 'C';

        Console.WriteLine($"Movimentos necessários para resolver a Torre de Hanoi com {numDiscos} discos: ");
        MoverDiscos(numDiscos, origem, destino, auxiliar);
    }

    static void MoverDiscos(int numDiscos, char origem, char destino, char auxiliar)
    {
        if (numDiscos == 1)
        {
            Console.WriteLine($"Mover disco 1 de {origem} para {destino}");
            return;
        }

        MoverDiscos(numDiscos - 1, origem, auxiliar, destino);
        Console.WriteLine($"Mover disco {numDiscos} de {origem} para {destino}");
        MoverDiscos(numDiscos - 1, auxiliar, destino, origem);
    }
}