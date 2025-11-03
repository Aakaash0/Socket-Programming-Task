using System;
using System.IO;
using System.Net.Sockets;

class Program
{
    static string secretKey = "MySecretKey123!";
    static EncryptionUtils crypto = new EncryptionUtils(secretKey);

    static void Main()
    {
        Console.Write("Enter server IP (e.g., 127.0.0.1): ");
        string serverIp = Console.ReadLine()?.Trim();
        if (string.IsNullOrEmpty(serverIp)) serverIp = "127.0.0.1";

        using TcpClient client = new TcpClient(serverIp, 12345);
        using NetworkStream stream = client.GetStream();
        using StreamReader reader = new StreamReader(stream);
        using StreamWriter writer = new StreamWriter(stream) { AutoFlush = true };

        Console.WriteLine("Connected to server. Type 'exit' to quit.");

        while (true)
        {
            Console.Write("Enter message (e.g., SetA-Two): ");
            string input = Console.ReadLine()?.Trim();
            if (string.IsNullOrEmpty(input) || input.Equals("exit", StringComparison.OrdinalIgnoreCase))
                break;

            string encryptedInput = crypto.Encrypt(input);
            writer.WriteLine(encryptedInput);

            string encryptedCount = reader.ReadLine();
            if (encryptedCount == null) continue;

            int count = int.Parse(crypto.Decrypt(encryptedCount));

            if (count == 0)
            {
                string encryptedResponse = reader.ReadLine();
                string response = crypto.Decrypt(encryptedResponse);
                Console.WriteLine("Received: " + response);
                continue;
            }

            for (int i = 0; i < count; i++)
            {
                string encryptedResponse = reader.ReadLine();
                if (encryptedResponse == null) break;

                string response = crypto.Decrypt(encryptedResponse);
                Console.WriteLine("Received: " + response);
            }
        }

        Console.WriteLine("Client closed.");
    }
}
