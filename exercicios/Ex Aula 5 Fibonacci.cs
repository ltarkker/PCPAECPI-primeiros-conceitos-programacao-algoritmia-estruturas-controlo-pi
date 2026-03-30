using System;

int n = 5;
int result = 0;
int n1 = 0;
int n2 = 0;

Console.WriteLine("Sequência de Fibonacci: ");
    for (int i = 1; i <= n; i++)
    {
    if(i == 1 || i == 2)
    {
        n1 = 1;
        n2 = 1;
    }
    else
    {
        result = n1 + n2;
        n1 = n2;
        n2 = result;
    }
       
    }
    Console.WriteLine("A posição {0} tem o valor de {1}", n, result);