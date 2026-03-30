class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Número sorteado entre 1 e 100.\n");

        Random random = new Random();
        int numeroSorteado = random.Next(1, 101);
        int tentativas = 0;

        while (true)
        {
            tentativas++;
            Console.Write("Escolha um número: ");
            int escolhaUser = Convert.ToInt32(Console.ReadLine());

            if (escolhaUser < numeroSorteado)
            {
                Console.WriteLine("O número é menor que o número sorteado.");
            }
            else if (escolhaUser > numeroSorteado)
            {
                Console.WriteLine("O número é maior que o número sorteado.");
            }
            else
            {
                Console.WriteLine($"Parabéns! Você acertou o número em {tentativas} tentativas.");
                break;
            }
        }
    }
}