using System;
using System.Net.Sockets;
using System.Text;

class Client
{
    static void Main()
    {
        try
        {
            TcpClient client = new TcpClient("127.0.0.1", 9000);

            Console.Write("Enter a lowercase string: ");
            string input = Console.ReadLine();

            NetworkStream stream = client.GetStream();

            byte[] data = Encoding.UTF8.GetBytes(input);
            stream.Write(data, 0, data.Length);

            byte[] buffer = new byte[1024];
            int byteCount = stream.Read(buffer, 0, buffer.Length);
            string result = Encoding.UTF8.GetString(buffer, 0, byteCount);

            Console.WriteLine("Received from server (uppercase): " + result);

            client.Close();
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}
