using System;
using System.IO;
using System.Threading.Tasks;
using Azure.Messaging.ServiceBus;

class Program
{
    private const string ConnectionString = "Endpoint=sb://localhost;SharedAccessKeyName=RootManageSharedAccessKey;SharedAccessKey=SAS_KEY_VALUE;UseDevelopmentEmulator=true;";
    static async Task Main(string[] args)
    {
        Console.Write("Entrez le nom du topic : ");
        string? topicName = Console.ReadLine();

        Console.Write("Entrez le nom de la souscription : ");
        string? subscriptionName = Console.ReadLine();

        if (string.IsNullOrWhiteSpace(topicName) || string.IsNullOrWhiteSpace(subscriptionName))
        {
            Console.WriteLine("Le nom du topic et de la souscription sont requis.");
            return;
        }

        // Créer un client Service Bus
        await using var client = new ServiceBusClient(ConnectionString);

        // Créer un processeur pour la subscription
        var processor = client.CreateProcessor(topicName, subscriptionName, new ServiceBusProcessorOptions());

        // Gestion des messages
        processor.ProcessMessageAsync += async args =>
        {
            string messageBody = args.Message.Body.ToString();
            Console.WriteLine($"Message reçu : {messageBody}");

            // Enregistrer le message localement
            string filePath = "message.txt";
            await File.WriteAllTextAsync(filePath, messageBody);
            Console.WriteLine($"Message enregistré dans le fichier : {filePath}");

            // Compléter le message
            await args.CompleteMessageAsync(args.Message);
        };

        // Gestion des erreurs
        processor.ProcessErrorAsync += args =>
        {
            Console.WriteLine($"Erreur : {args.Exception.Message}");
            return Task.CompletedTask;
        };

        // Démarrer le processeur
        await processor.StartProcessingAsync();
        Console.WriteLine("En attente des messages... Appuyez sur une touche pour arrêter.");
        Console.ReadKey();

        // Arrêter le processeur
        await processor.StopProcessingAsync();
    }
}
