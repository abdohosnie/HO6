using System;
using System.Net;
using System.Net.Sockets;
using System.Text;

class HttpServer
{
    static void Main()
    {
        IPEndPoint ipEndPoint = new IPEndPoint(IPAddress.Any, 9090);

        Socket serverSocket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);

        serverSocket.Bind(ipEndPoint);
        serverSocket.Listen(10);

        Console.WriteLine("HTTP Server running on http://localhost:9090");

        while (true)
        {
            Socket clientSocket = serverSocket.Accept();

            byte[] buffer = new byte[2048];
            int received = clientSocket.Receive(buffer);

            string request = Encoding.UTF8.GetString(buffer, 0, received);
            Console.WriteLine("Request:\n" + request);

            string method = request.Split(' ')[0];

            string html = "<html><body><h1>Welcome from the HTTP Server!</h1></body></html>";
            string response;

            if (method == "GET")
            {
                response = "HTTP/1.1 200 OK\r\n" + "Content-Type: text/html\r\n" + "Content-Length: " + Encoding.UTF8.GetByteCount(html) + "\r\n" + "\r\n" + html;
            }
            else if (method == "HEAD")
            {
                response = "HTTP/1.1 200 OK\r\n" + "Content-Type: text/html\r\n" + "Content-Length: " + Encoding.UTF8.GetByteCount(html) + "\r\n" + "\r\n";
            }
            else if (method == "POST")
            {
                string postHtml = "<html><body><h1>POST Request Received!</h1></body></html>";

                response = "HTTP/1.1 200 OK\r\n" + "Content-Type: text/html\r\n" + "Content-Length: " + Encoding.UTF8.GetByteCount(postHtml) + "\r\n" + "\r\n" + postHtml;
            }
            else
            {
                response = "HTTP/1.1 405 Method Not Allowed\r\n" + "Content-Type: text/plain\r\n" + "\r\n" + "Method Not Allowed";
            }

            byte[] responseBytes = Encoding.UTF8.GetBytes(response);

            clientSocket.Send(responseBytes);
            clientSocket.Close();
        }
    }
}