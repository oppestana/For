

Console.Write("Digite o número da tabuada");
int numero = int.Parse(Console.ReadLine()!);

int multiplicador = 0;

while(multiplicador <= 10)
{
    int resultado = numero * multiplicador;
    Console.Write($"{numero} * {multiplicador} = {resultado}");

    multiplicador++;
}