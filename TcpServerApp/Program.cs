using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Threading;

class Program
{
    static Dictionary<string, List<Dictionary<string, int>>> serverCollection = new Dictionary<string, List<Dictionary<string, int>>>
    {
        {"SetA", new List<Dictionary<string,int>> { new Dictionary<string,int> { {"One",1}, {"Two",2} } }},
        {"SetB", new List<Dictionary<string,int>> { new Dictionary<string,int> { {"Three",3}, {"Four",4} } }},
        {"SetC", new List<Dictionary<string,int>> { new Dictionary<string,int> { {"Five",5}, {"Six",6} } }},
        {"SetD", new List<Dictionary<string,int>> { new Dictionary<string,int> { {"Seven",7}, {"Eight",8} } }},
        {"SetE", new List<Dictionary<string,int>> { new Dictionary<string,int> { {"Nine",9}, {"Ten",10} } }}
    };

    static string secretKey = "MySecretKey123!";
    static EncryptionUtils crypto = new EncryptionUtils(secretKey);

    static void Main()
    {
        TcpListener server = new TcpListener(IPAddress.Any, 12345);
        server.Start();
        Console.WriteLine("[SERVER STARTED] Listening on port 12345");

        while (true)
        {
            TcpClient client = server.AcceptTcpClient();
            Console.WriteLine("[NEW CONNECTION] " + client.Client.RemoteEndPoint);

            Thread t = new Thread(() => HandleClient(client));
            t.Start();
        }
    }

    static void HandleClient(TcpClient client)
    {
        using NetworkStream stream = client.GetStream();
        using StreamReader reader = new StreamReader(stream);
        using StreamWriter writer = new StreamWriter(stream) { AutoFlush = true };

        try
        {
            while (true)
            {
                string encryptedMessage = reader.ReadLine();
                if (encryptedMessage == null) break;

                string message = crypto.Decrypt(encryptedMessage);
                Console.WriteLine("[RECEIVED] " + message);

                string[] parts = message.Split('-');
                string encryptedCount, encryptedResponse;

                if (parts.Length == 2 && serverCollection.ContainsKey(parts[0]))
                {
                    var subset = serverCollection[parts[0]][0];
                    if (subset.ContainsKey(parts[1]))
                    {
                        int times = subset[parts[1]];

                        encryptedCount = crypto.Encrypt(times.ToString());
                        writer.WriteLine(encryptedCount);

                        for (int i = 0; i < times; i++)
                        {
                            string response = DateTime.Now.ToString("dd-MM-yyyy HH:mm:ss");
                            encryptedResponse = crypto.Encrypt(response);
                            writer.WriteLine(encryptedResponse);
                            Thread.Sleep(1000);
                        }
                        continue;
                    }
                }

                encryptedCount = crypto.Encrypt("0");
                writer.WriteLine(encryptedCount);
                encryptedResponse = crypto.Encrypt("EMPTY");
                writer.WriteLine(encryptedResponse);
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("[ERROR] " + ex.Message);
        }
        finally
        {
            client.Close();
            Console.WriteLine("[DISCONNECTED] Client disconnected");
        }
    }
}
