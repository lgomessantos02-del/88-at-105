
Console.WriteLine("Digite o valor de N: ");
int n = int.Parse(Console.ReadLine());
double a = n; for 
(int i = 2; i <= n; i++)
{ a += (n - i + 1 / i); }
Console.WriteLine("valor de a : " + a);