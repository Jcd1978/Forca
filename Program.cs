Console. Clear();
Console.WriteLine("--- Forca ---\n");

Console.Write("Qual a palavra secreta? ");
Console.ForegroundColor = ConsoleColor.Blue;
string palavraSecreta = Console.ReadLine()!;

Console.ResetColor();
Console.Write("Qual a letra? ");
Console.ForegroundColor = ConsoleColor.Blue;
string letra = Console.ReadLine()!
    .Trim()
    .Substring(0, 1)
    .ToLower();

bool letraExiste = palavraSecreta
    .ToLower()
    .Contains(letra);

Console.ResetColor();
Console.WriteLine($"\nA letra \"{letra}\" existe na palavra secreta => {letraExiste}");
Console.WriteLine();