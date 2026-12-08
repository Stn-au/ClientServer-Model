# C# Client-Server Network Programming 

A TCP/IP socket-based Client-Server console application built in C# (.NET Framework). The client connects to the server over localhost (`127.0.0.1`) on port `8001` to request system resources, current time, or exchange live messages.

## Features

* **`info` Command:** Retrieves and displays the server's hardware resources (CPU core count, fixed hard disk total/free space, and Total/Available/Free RAM via `System.Management`).
* **`time` Command:** Automatically returns the server's current system time.
* **Live Chat:** Supports real-time custom replies typed directly in the server console for general messages (`hi`, `hello`, etc.).
* **`exit` Command:** Immediately terminates the client application (`Environment.Exit(0)`) while keeping the server running and listening for new connections.
  
## Project Structure

* **`Server/Server/ServerExample`:** TCP listener (`TcpListener`) that accepts client connections, parses commands, queries WMI (`Win32_OperatingSystem` and `DriveInfo`), and sends responses.
* **`Client/Client/ClientExample`:** Console TCP client (`TcpClient`) that validates user input, encodes messages in ASCII, transmits commands to `127.0.0.1:8001`, and prints server responses.
