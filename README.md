# C# Client-Server Network Programming 

A TCP/IP socket-based Client-Server console application built in C# (.NET Framework). The client connects to the server over localhost (`127.0.0.1`) on port `8001` to request system resources, current time, or exchange live messages.

## Features
* **`info` Command:** Automatically retrieves and sends the server's hardware resources (CPU core count, fixed hard disk total/free space, and Total/Available/Free RAM via `System.Management`).
* **`time` Command:** Automatically returns the server's current system time.
* **Live Chat:** Supports real-time custom replies typed directly in the server console for general messages (`hi`, `hello`, etc.).

## Project Structure
* **`Server/Server/ServerExample`:** TCP listener (`TcpListener`) that accepts client connections, parses commands, queries WMI (`Win32_OperatingSystem`) and `DriveInfo`, and sends responses.
* **`Client/Client/ClientExample`:** TCP client (`TcpClient`) that sends commands and displays server replies.

## How to Run
1. Open `ServerExample.sln` in **Visual Studio**.
2. Right-click the top **Solution** > **Properties** > **Startup Project** > select **Multiple startup projects**.
3. Set both **`ServerExample`** and **`ClientExample`** to **Start** (`ServerExample` listed first).
4. Press **`F5`** to run both consoles and enter `info`, `time`, or any message in the client window.
