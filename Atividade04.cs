
Console.Write("Digite o número da tabuada");
int numero = int.Parse(Console.ReadLine()!);

for (int multiplicador = 0; multiplicador <= 10; multiplicador++)
{
    int resultado = numero * multiplicador;
    Console.WriteLine($"{numero} * {multiplicador} = {resultado}");
}