
Console.WriteLine("Tempo de download");

double tamanhoArquivo, velocidadeArquivo, tempo;

Console.WriteLine("tamanho do Arquivo em MB");
tamanhoArquivo = Convert.ToDouble(Console.ReadLine());

Console.WriteLine("velocidade do arquivo em MB");
velocidadeArquivo = Convert.ToDouble(Console.ReadLine());


tempo = tamanhoArquivo * 8 / velocidadeArquivo / 60;

Console.WriteLine($"/ tempo estimado de download: {tempo:N1}minutos ");

