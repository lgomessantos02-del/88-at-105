int A, B,modulo, N; 
Console.Write("Digite o valor de N: ");
N = int.Parse(Console.ReadLine());
for (int i = 1; i <= N; i++)
{ Console.Write("Digite A: ");
A = int.Parse(Console.ReadLine()); 
Console.Write("Digite B: ");
B = int.Parse(Console.ReadLine());
modulo = A % B; 
Console.WriteLine("Módulo = " + modulo); }