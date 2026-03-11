using System;
using System.Net;
using System.Net.Sockets;
using System.Text;

class Server
{
    static void Main()
    {
        Console.WriteLine("Abdelrahman Hosnie");
        Console.WriteLine("CSYS - Section 1");

        IPEndPoint localEndPoint = new IPEndPoint(IPAddress.Any, 9090);

        Socket serverSocket = new Socket(AddressFamily.InterNetwork, SocketType.Dgram, ProtocolType.Udp);

        serverSocket.Bind(localEndPoint);

        Console.WriteLine("Server is listening on port 9090...");

        string serverMessage = "";
        string clientMessage = "";

        EndPoint clientEndPoint = new IPEndPoint(IPAddress.Any, 0);

        while(serverMessage.ToLower() != "bye" && clientMessage.ToLower() != "bye")
        {
            byte[] receivedData = new byte[1024];
            int receivedBytes = serverSocket.ReceiveFrom(receivedData, ref clientEndPoint);

            clientMessage = Encoding.UTF8.GetString(receivedData, 0, receivedBytes);
            Console.WriteLine("Client said: " + clientMessage);

            Console.WriteLine("Enter message to send to client (type 'bye' to exit): ");
            serverMessage = Console.ReadLine();

            byte[] messageByteArray = Encoding.UTF8.GetBytes(serverMessage);
            serverSocket.SendTo(messageByteArray, clientEndPoint);

            Console.WriteLine("Message sent to client.");
        }
        Console.WriteLine("Convo Ended");
        serverSocket.Shutdown(SocketShutdown.Both);
        serverSocket.Close();
    }
}