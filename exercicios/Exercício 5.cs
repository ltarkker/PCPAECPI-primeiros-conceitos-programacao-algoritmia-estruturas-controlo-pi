int vote_age;
Console.Write("Escreva a idade do candidato: ");
vote_age = Convert.ToInt32(Console.ReadLine());

if (vote_age < 18)
{
    Console.Write("Desculpe, você não está qualificado para votar.\n");
    Console.Write("Você poderá votar após {0} ano.\n\n", 18 - vote_age);
}
else
{
    Console.Write("Parabéns! Você está qualificado para votar.\n\n");
}