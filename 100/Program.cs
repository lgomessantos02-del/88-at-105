int soma = 0, maior = 0, menor = 0;
for (int i = 1; i <= 10; i++)
{ Console.WriteLine("Digite um numero:");
int numero = int.Parse(Console.ReadLine());
if (i == 1)
{ maior = numero; menor = numero;
} if (numero > maior)
{ maior = numero; }
if (numero < menor) 
{ menor = numero; }
soma = soma + numero; }
Console.WriteLine("média: " + soma / 100); 
Console.WriteLine("maior: " + maior);
Console.WriteLine("menor: " + menor);