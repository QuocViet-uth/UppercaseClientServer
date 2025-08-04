using System;
using System.Net;
using System.Net.Sockets;
using System.Text;

class Server
{
    static void Main()
    {
        TcpListener server = new TcpListener(IPAddress.Any, 9000);
        server.Start();
        Console.WriteLine("Server started. Waiting for client...");

        while (true)
        {
            TcpClient client = server.AcceptTcpClient();
            Console.WriteLine("Client connected!");

            NetworkStream stream = client.GetStream();

            byte[] buffer = new byte[1024];
            int byteCount = stream.Read(buffer, 0, buffer.Length);
            string input = Encoding.UTF8.GetString(buffer, 0, byteCount);
            Console.WriteLine($"Received: {input}");

            // Convert to uppercase
            string output = input.ToUpper();

            // Send back to client
            byte[] response = Encoding.UTF8.GetBytes(output);
            stream.Write(response, 0, response.Length);

            Console.WriteLine($"Sent: {output}");

            client.Close();
        }
    }
}
