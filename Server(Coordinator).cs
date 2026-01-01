using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;

namespace RealTimeChatServer
{
    class Coordinator
    {
        private static readonly List<TcpClient> clients = new List<TcpClient>();
        private static readonly object lockObj = new object();

        static void Main(string[] args)
        {
            const int PORT = 5000;
            TcpListener listener = new TcpListener(IPAddress.Any, PORT);
            listener.Start();

            Console.WriteLine($"[Server] Chat server started on port {PORT}.");
            Console.WriteLine("Waiting for users to connect...\n");

            while (true)
            {
                TcpClient client = listener.AcceptTcpClient();
                lock (lockObj)
                {
                    clients.Add(client);
                }

                Console.WriteLine($"[Server] New user connected ({client.Client.RemoteEndPoint}).");

                Thread clientThread = new Thread(() => HandleClient(client));
                clientThread.Start();
            }
        }

        private static void HandleClient(TcpClient client)
        {
            NetworkStream stream = client.GetStream();
            byte[] buffer = new byte[1024];
            int byteCount;

            string clientName = $"User{new Random().Next(1000, 9999)}";
            Broadcast($"🔔 {clientName} joined the chat!", client);

            try
            {
                while ((byteCount = stream.Read(buffer, 0, buffer.Length)) > 0)
                {
                    string message = Encoding.UTF8.GetString(buffer, 0, byteCount);
                    string fullMessage = $"[{DateTime.Now:HH:mm}] {clientName}: {message}";
                    Console.WriteLine(fullMessage);
                    Broadcast(fullMessage, client);
                }
            }
            catch
            {
                Console.WriteLine($"[Server] {clientName} disconnected.");
            }
            finally
            {
                lock (lockObj)
                {
                    clients.Remove(client);
                }
                client.Close();
                Broadcast($"❌ {clientName} left the chat.", client);
            }
        }

        private static void Broadcast(string message, TcpClient sender)
        {
            byte[] buffer = Encoding.UTF8.GetBytes(message + "\n");

            lock (lockObj)
            {
                foreach (var client in clients)
                {
                    if (client == sender) continue;
                    try
                    {
                        NetworkStream stream = client.GetStream();
                        stream.Write(buffer, 0, buffer.Length);
                    }
                    catch
                    {
                        // Ignore if client is disconnected
                    }
                }
            }
        }
    }
}
