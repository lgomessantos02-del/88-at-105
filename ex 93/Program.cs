double total = 0, graos = 1; for (int i = 1; i <= 64; i++) { total += graos; graos += 2; }
Console.WriteLine("Total de graos: " + total);





93





Camila16: 48
double somaIdades = 0;
int qtdMenor170 = 0;
double somaAlturas = 0;
int qtdMaior20 = 0;
for (int i = 1; i <= 45; i++)
{
    Console.Write("Digite a idade: ");
    int idade = int.Parse(Console.ReadLine());
    Console.Write("Digite a altura: ");
    double altura = double.Parse(Console.ReadLine());
    if (altura < 1.70)
    {
        somaIdades += idade;
        qtdMenor170++;
    
    if (idade > 20)
    {
        somaAlturas += altura;
        qtdMaior20++;
    }}
double mediaIdades = 0;
double mediaAlturas = 0;
if (qtdMenor170 > 0)
{
    mediaIdades = somaIdades / qtdMenor170;
}
if (qtdMaior20 > 0)
{
    mediaAlturas = somaAlturas / qtdMaior20;
}
Console.WriteLine("Idade média dos alunos com menos de 1,70m: " + mediaIdades);
Console.WriteLine("Altura média dos alunos com mais de 20 anos: " + mediaAlturas);

