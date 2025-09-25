string frasecorreta, frasedislalia;
Console.WriteLine("Escreva um texto: ");
frasecorreta = Console.ReadLine();
frasedislalia = frasecorreta.Replace("r", "l");
Console.WriteLine(frasedislalia);