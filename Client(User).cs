using System;
using System.Net.Sockets;
using System.Text;
using System.Threading;

namespace RealTimeChatClient
{
    class User
    {
        static void Main(string[] args)
        {
            const string SERVER_IP = "127.0.0.1"; // same computer
            const int PORT = 5000;

            try
            {
                TcpClient client = new TcpClient(SERVER_IP, PORT);
                NetworkStream stream = client.GetStream();

                Console.WriteLine("✅ Connected to chat server!");
                Console.WriteLine("Type your messages below. Type '/quit' to exit.\n");

                // Thread for receiving messages
                Thread receiveThread = new Thread(() =>
                {
                    byte[] buffer = new byte[1024];
                    int byteCount;
                    try
                    {
                        while ((byteCount = stream.Read(buffer, 0, buffer.Length)) > 0)
                        {
                            string message = Encoding.UTF8.GetString(buffer, 0, byteCount);
                            Console.WriteLine(message.Trim());
                        }
                    }
                    catch
                    {
                        Console.WriteLine("⚠️  Disconnected from server.");
                    }
                });
                receiveThread.IsBackground = true;
                receiveThread.Start();

                // Sending messages
                while (true)
                {
                    string? msg = Console.ReadLine();
                    if (string.IsNullOrEmpty(msg)) continue;

                    if (msg.Equals("/quit", StringComparison.OrdinalIgnoreCase))
                        break;

                    byte[] buffer = Encoding.UTF8.GetBytes(msg);
                    stream.Write(buffer, 0, buffer.Length);
                }

                client.Close();
                Console.WriteLine("❎ You disconnected from chat.");
            }
            catch (SocketException)
            {
                Console.WriteLine("❌ Could not connect to server. Make sure it's running.");
            }
        }
    }
}
