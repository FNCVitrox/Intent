Console.Title = "Intent";

Console.WriteLine("Willkommen bei Intent!");
Console.WriteLine("Version 1.0");
Console.WriteLine("Entwickelt von Vitrox");
Console.WriteLine("");

while (true)
{
    Console.Write("Intent > ");

    string? eingabe = Console.ReadLine();

    if(eingabe == null)
    {
        break;
    }

    if (eingabe.StartsWith("Zeige \"")&& eingabe.EndsWith("\" an."))
    {
        string text = eingabe.Substring(7, eingabe.Length - 12);

        Console.WriteLine(text);
    }
    else
    {
        Console.WriteLine("Ungültige Eingabe.");
    }
}



