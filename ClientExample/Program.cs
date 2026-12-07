 using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Net;
using System.Net.Sockets;
using System.IO;
using System.Runtime.InteropServices;
namespace ClientExample
{
    class Program
    {
        [DllImport("msvcrt")]
        static extern int _getch();
        static void Main(string[] args)
        {
            try
            {
                while (true)
                {
                    Console.Write("\nEnter the message (or type 'time'/'info' / 'exit') : ");
                    String str = Console.ReadLine();

                    if (string.IsNullOrWhiteSpace(str)) continue;
                    if (str.Trim().ToLower() == "exit") Environment.Exit(0);

                    TcpClient tcpclnt = new TcpClient();
                    Console.WriteLine("Connecting.....");

                    tcpclnt.Connect("127.0.0.1", 8001); // use the ipaddress as in the server program
                    Console.WriteLine("Connected");

                    // read the contents from console

                    Stream stm = tcpclnt.GetStream();

                    // send it to the server as ASCII Text encoding
                    ASCIIEncoding asen = new ASCIIEncoding();
                    byte[] ba = asen.GetBytes(str);
                    Console.WriteLine("Transmitting.....");

                    stm.Write(ba, 0, ba.Length);

                    // REceive reply from server
                    byte[] bb = new byte[4096];
                    int k = stm.Read(bb, 0, 4096);

                    Console.Write("Server Reply: ");
                    for (int i = 0; i < k; i++)
                        Console.Write(Convert.ToChar(bb[i]));

                    Console.WriteLine();
                    tcpclnt.Close();
                }
            }
            catch (Exception e)
            {
                Console.WriteLine("Error..... " + e.StackTrace);
            }
            _getch();
        }
    }
}
