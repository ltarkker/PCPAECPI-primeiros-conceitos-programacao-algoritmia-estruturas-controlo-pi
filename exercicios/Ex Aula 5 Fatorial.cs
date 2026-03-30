//Exercicio 1
int n = 5;
int resultado = 1;

do
{
    Console.WriteLine(n);
    resultado *= n;
    n = n - 1;
}
while (n >= 1);

Console.WriteLine(resultado);
