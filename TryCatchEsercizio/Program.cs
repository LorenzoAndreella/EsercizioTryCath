using TryCatchEsercizio;

Calcolatrice calcolatrice = new Calcolatrice();

Console.WriteLine("Inserisci il primo numero");
calcolatrice.A = int.Parse(Console.ReadLine());
Console.WriteLine("Inserisci il secondo numero");
calcolatrice.B = int.Parse(Console.ReadLine());

switch (calcolatrice.Dividi())
{
    case -1:
        Console.WriteLine("Divisione per 0 non valida");
        break;
    case -2:
        Console.WriteLine("Numero negativo non accettato");
        break;
    case -3:
        Console.WriteLine("Errore");
        break;
    default:
        Console.WriteLine("Risultato:" + calcolatrice.Dividi());
        break;
}