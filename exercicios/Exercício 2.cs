//exercicio 2

int num1;
int rem1;

Console.Write("Escreva um nº inteiro: ");
num1 = Convert.ToInt32(Console.ReadLine());

rem1 = num1 % 2;

if (rem1 == 0)
{
    Console.WriteLine("É inteiro par.\n", num1);
}
else
{
    Console.WriteLine("É inteiro ímpar.\n", num1);
}