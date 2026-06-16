Console.WriteLine("Números pares entre 85 e 907:");
int soma = 0;
for (int i = 85; i <= 907; i++)
{ if (i % 2 == 0) 
{ Console.WriteLine(i);        
soma += i; } }
Console.WriteLine($"A soma dos números pares é: {soma}");