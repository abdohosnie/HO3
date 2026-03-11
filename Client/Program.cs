using System;
using System.Net;
using System.Net.Sockets;
using System.Text;

class Client
{
    static void Main()
    {
        Console.WriteLine("Abdelrahman Hosnie");
        Console.WriteLine("CSYS - Section 1");

        IPAddress host = IPAddress.Parse("127.0.0.1");
        IPEndPoint hostEndPoint = new IPEndPoint(host, 9090);

        Socket clientSocket = new Socket(AddressFamily.InterNetwork, SocketType.Dgram, ProtocolType.Udp);

        string serverMessage = "";
        string clientMessage = "";

        EndPoint serverEndPoint = new IPEndPoint(IPAddress.Any, 0);

        while (serverMessage.ToLower() != "bye" && clientMessage.ToLower() != "bye")
        {
            Console.WriteLine("Enter message to send to server (type 'bye' to exit): ");
            clientMessage = Console.ReadLine();

            byte[] messageByteArray = Encoding.UTF8.GetBytes(clientMessage);
            clientSocket.SendTo(messageByteArray, hostEndPoint);

            Console.WriteLine("Message sent to server.");

            byte[] receivedData = new byte[1024];
            int receivedBytes = clientSocket.ReceiveFrom(receivedData, ref serverEndPoint);

            serverMessage = Encoding.UTF8.GetString(receivedData, 0, receivedBytes);
            Console.WriteLine("Server said: " + serverMessage);
        }
        Console.WriteLine("Convo Ended");
        clientSocket.Shutdown(SocketShutdown.Both);
        clientSocket.Close();
    }
}