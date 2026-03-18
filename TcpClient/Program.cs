// TCP Client
using System;
using System.Net;
using System.Net.Sockets;
using System.IO;

while (true)
{
    Console.WriteLine("Enter a message to send to the server (or 'exit' to quit):");
    string? message = Console.ReadLine();
    if (message == null) break;
    if (message.ToLower() == "exit") break;
    //create a TCP client and connect to the server on localhost:5000
    TcpClient client = new TcpClient();
    client.Connect(IPAddress.Parse("172.172.15.51"), 5000);

    NetworkStream stream = client.GetStream();
    StreamReader reader = new StreamReader(stream);
    StreamWriter writer = new StreamWriter(stream);


    //send the message to the server
    writer.WriteLine(message);
    writer.Flush();
    var response = reader.ReadLine();
    Console.WriteLine(response);
    client.Close();
}