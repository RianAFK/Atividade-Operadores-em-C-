// 1.
Console.WriteLine("1.");

int nota1, nota2, nota3, resultado;

Console.WriteLine("Coloque a primeira nota");
nota1 = Convert.ToInt16(Console.ReadLine());

Console.WriteLine("Coloque a segunda nota");
nota2 = Convert.ToInt16(Console.ReadLine());

Console.WriteLine("Coloque a terceira nota");
nota3 = Convert.ToInt16(Console.ReadLine());

resultado = nota1 + nota2 + nota3;
Console.WriteLine($"A soma das notas é {resultado}");
resultado = resultado / 3;
Console.WriteLine($"E a média das notas é {resultado}");

// 2.
Console.WriteLine("");
Console.WriteLine("2.");

int Celsius;
double Fahrenheit;

Console.WriteLine("Coloque a temperatura em Celsius, somente o número");
Celsius = Convert.ToInt16(Console.ReadLine());

Fahrenheit = (Celsius * 9 / 5) + 32;
Console.WriteLine($"A temperatura em Fahrenheit é {Fahrenheit}°F");

// 3.
Console.WriteLine("");
Console.WriteLine("3.");

double Lado, AreaQ;

Console.WriteLine("Coloque a medida de um dos lados do quadrado");
Lado = Convert.ToDouble(Console.ReadLine());

AreaQ = Lado * Lado;
Console.WriteLine($"A área do quadrado é {AreaQ}");

// 4.
Console.WriteLine("");
Console.WriteLine("4.");

double Base, Altura, AreaT;

Console.WriteLine("Coloque a base do triângulo");
Base = Convert.ToDouble(Console.ReadLine());

Console.WriteLine("Coloque a altura do triângulo");
Altura = Convert.ToDouble(Console.ReadLine());

AreaT = (Base * Altura) / 2;
Console.WriteLine($"A área do Triângulo é {AreaT}");

// 5.
Console.WriteLine("");
Console.WriteLine("5.");

const double PI = 3.14159;
double raio, AreaC;

Console.WriteLine("Coloque o raio do círculo");
raio = Convert.ToDouble(Console.ReadLine());

AreaC = PI * raio * raio;
Console.WriteLine($"A área do círculo é {AreaC}");

// 6.
Console.WriteLine("");
Console.WriteLine("6.");
double largura, altura, Perimetro;

Console.WriteLine("Coloque a largura do Retângulo");
largura = Convert.ToDouble(Console.ReadLine());

Console.WriteLine("Coloque a altura do Retângulo");
altura = Convert.ToDouble(Console.ReadLine());

Perimetro = 2 * (largura + altura);
Console.WriteLine($"O perímetro do retângulo é {Perimetro}");