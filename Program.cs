Console.WriteLine("Milhas para km");
Console.Write("Informe o valor em milhas: ");
string entrada = Console.ReadLine()!;
double umaMilha = 1.609;
double milhas = double.Parse(entrada);
double resultado = umaMilha * milhas;
Console.WriteLine($"O valor em km é {resultado}");