using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Management;
using System.Threading.Tasks;
using System.Net;
using System.Net.Sockets;
using System.IO;

namespace ServerExample
{
    class Program
    {
        static void Main(string[] args)
        {
            try
            {
                IPAddress ipAd = IPAddress.Parse("127.0.0.1");// Use local m/c ip address and use the same in the client

                /* Initializes the Listener */
                TcpListener myList = new TcpListener(ipAd, 8001);

                /* Start Listeneting at the specified port */
                myList.Start();

                Console.WriteLine("The server is running at port 8001...");
                Console.WriteLine("Waiting for client messages...");
                while (true)
                {
                    // Accepts the connections
                    Socket s = myList.AcceptSocket();

                    // get the data
                    byte[] b = new byte[1024];
                    int k = s.Receive(b);
                    string clientMsg = Encoding.ASCII.GetString(b, 0, k).Trim();

                    Console.WriteLine("\nClient Command: " + clientMsg);

                    string replyMessage;
                    if (clientMsg.ToLower() == "time")
                    {
                        replyMessage = DateTime.Now.ToString("hh:mm:ss tt");
                        Console.WriteLine("Auto-replied with time: " + replyMessage);
                    }
                    else if (clientMsg.ToLower() == "info")
                    {
                        replyMessage = GetSystemResources();
                        Console.WriteLine("Auto-replied with Server System Resources.");
                    }

                    else
                    {
                        Console.Write("Type reply to send to Client: ");
                        replyMessage = Console.ReadLine();
                    }
                    // Send the Replay back to client
                    ASCIIEncoding asen = new ASCIIEncoding();
                    s.Send(asen.GetBytes(replyMessage));
                    Console.WriteLine("Reply sent");
                    /* clean up */
                    s.Close();
                }
            }

            catch (Exception e)
            {
                Console.WriteLine("Error: " + e.Message);
            }


        }

        static string GetSystemResources()
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("\n--- Server System Resources ---");

            //CPU Resource
            sb.AppendLine("No of CPU: " + Environment.ProcessorCount);

            //Hard Disk Storage Space Resource
            foreach (DriveInfo drive in DriveInfo.GetDrives())
            {
                if (drive.IsReady && drive.DriveType == DriveType.Fixed)
                {
                    double totalGB = drive.TotalSize / (1024.0 * 1024 * 1024);
                    double freeGB = drive.AvailableFreeSpace / (1024.0 * 1024 * 1024);
                    sb.AppendLine(string.Format("Drive {0} Storage - Total: {1:F2} GB | Free: {2:F2} GB", drive.Name, totalGB, freeGB));
                }
            }

            //RAM Resources (Total, Available, Free)
            ManagementObjectSearcher searcher = new ManagementObjectSearcher(
                "SELECT TotalVisibleMemorySize, FreePhysicalMemory FROM Win32_OperatingSystem");

            foreach (ManagementObject obj in searcher.Get())
            {
                double totalRamMB = Convert.ToDouble(obj["TotalVisibleMemorySize"]) / 1024.0;
                double freeRamMB = Convert.ToDouble(obj["FreePhysicalMemory"]) / 1024.0;

                sb.AppendLine(string.Format("Total RAM: {0:F2} MB", totalRamMB));
                sb.AppendLine(string.Format("Available RAM: {0:F2} MB", freeRamMB));
                sb.AppendLine(string.Format("Free RAM: {0:F2} MB", freeRamMB));
            }

            return sb.ToString();
        }
    }
}
    








