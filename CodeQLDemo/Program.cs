// Playground per sperimentare CodeQL (C#) su .NET 10.
// Contiene DELIBERATAMENTE alcuni pattern insicuri "da manuale",
// utili per vedere query CodeQL standard (cs/sql-injection,
// cs/command-line-injection, cs/path-injection, cs/hardcoded-credentials,
// cs/weak-crypto-algorithm, ecc.) produrre dei risultati.
// NON usare questo codice come riferimento per codice di produzione.

using System.Diagnostics;
using System.Security.Cryptography;
using Microsoft.Data.SqlClient;
using
Console.WriteLine("CodeQL playground - .NET 10");

if (args.Length == 0)
{
    Console.WriteLine("Uso: CodeQLDemo <userInput>");
    return;
}

string userInput = args[0];

Demo.RunSqlInjectionExample(userInput);
Demo.RunCommandInjectionExample(userInput);
Demo.RunPathTraversalExample(userInput);
Demo.RunWeakHashExample(userInput);
Demo.ShowHardcodedSecret();

static class Demo
{
    // --- 1. SQL Injection (cs/sql-injection) ---
    // La query viene costruita concatenando input non sanificato.
    public static void RunSqlInjectionExample(string userInput)
    {
        string connectionString = "Server=localhost;Database=Demo;Trusted_Connection=True;";
        using var connection = new SqlConnection(connectionString);

        string query = "SELECT * FROM Users WHERE Name = '" + userInput + "'";
        using var command = new SqlCommand(query, connection);

        Console.WriteLine($"[SQLi demo] Query generata: {query}");
        // connection.Open(); command.ExecuteReader(); // non eseguita: niente DB reale nel playground
    }

    // --- 2. Command Injection (cs/command-line-injection) ---
    // L'input dell'utente finisce negli argomenti di un processo di shell.
    public static void RunCommandInjectionExample(string userInput)
    {
        var psi = new ProcessStartInfo
        {
            FileName = "cmd.exe",
            Arguments = "/c echo " + userInput,
            UseShellExecute = false,
            RedirectStandardOutput = true
        };

        Console.WriteLine($"[CmdInjection demo] Argomenti generati: {psi.Arguments}");
        // Process.Start(psi); // non eseguita: solo a scopo dimostrativo
    }

    // --- 3. Path Traversal (cs/path-injection) ---
    // Il percorso del file viene costruito con input utente non validato.
    public static void RunPathTraversalExample(string userInput)
    {
        string baseDirectory = AppContext.BaseDirectory;
        string requestedPath = Path.Combine(baseDirectory, userInput);

        Console.WriteLine($"[PathTraversal demo] Percorso generato: {requestedPath}");
        if (File.Exists(requestedPath))
        {
            // File.ReadAllText(requestedPath); // non eseguita
            Console.WriteLine("[PathTraversal demo] Il file esisterebbe e verrebbe letto senza validazione.");
        }
    }

    // --- 4. Algoritmo di hashing debole (cs/weak-crypto-algorithm) ---
    public static void RunWeakHashExample(string userInput)
    {
        using var md5 = MD5.Create();
        byte[] hash = md5.ComputeHash(System.Text.Encoding.UTF8.GetBytes(userInput));
        Console.WriteLine($"[WeakHash demo] MD5({userInput}) = {Convert.ToHexString(hash)}");
    }

    // --- 5. Credenziali hardcoded (cs/hardcoded-credentials) ---
    public static void ShowHardcodedSecret()
    {
        const string apiKey = "sk_test_51Hx9FAKEKEYFORCODEQLDEMOONLY000000";
        Console.WriteLine($"[HardcodedSecret demo] apiKey = {apiKey}");
    }
}
