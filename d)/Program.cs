double sIdade = 0, 
    sAltura = 0;
int qtmenor170 = 0,qtmaior20 = 0, i = 0, idade = 0,altura = 0;
for (i = 1; i <= 45; i++) 
{ Console.WriteLine("Idade:");
int.Parse(Console.ReadLine());
Console.WriteLine("altura:");
int.Parse(Console.ReadLine());
if (altura < 1.70) 
{ sIdade += idade; qtmaior20++; }
if (idade > 20)
{ sAltura += altura; qtmenor170++; } }
Console.WriteLine("Media das idades" + (sIdade / qtmenor170));
Console.WriteLine("Media das alturas" + (sAltura / qtmaior20));