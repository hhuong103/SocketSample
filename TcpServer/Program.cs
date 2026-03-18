using System.Net;
using System.Net.Sockets;

TcpListener listener = new(IPAddress.Any, 5000);
listener.Start();
while (true)
{
    // accept a client connection
    var connection = listener.AcceptTcpClient();
    // get the network stream for reading and writing
    NetworkStream stream = connection.GetStream();
    StreamReader reader = new StreamReader(stream);
    StreamWriter writer = new StreamWriter(stream);
    // Read the request from the client
    string? request = reader.ReadLine();
        Console.WriteLine($"Received: {request}");
    string response = """
<html>
<body>
    <h1>Hello from the TCP Server!</h1>
    </body>
    </html> 

""";
    Console.WriteLine("HTTP/1.1 200 OK\r\n");
    writer.WriteLine(response);
    writer.Flush();
    connection.Close();
}