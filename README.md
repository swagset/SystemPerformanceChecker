**An application for tracking system load (currently includes All disks, LogicalDisk, PhysicalDisk, and RAM on Windows).**

<img width="376" height="170" alt="изображение" src="https://github.com/user-attachments/assets/eecb4c34-a0da-489c-9a80-f2e73e08a2be" />

## Info
**This project tracks real-time system load and identifies the processes consuming the most resources.**

While writing this project, I focused on **SOLID** principles to keep the code clean and easy to extend. Currently, it runs on Windows via `PerformanceCounter`. 
Monitoring output is printed to the console and saved to a file in the project root with the start date in its name.

The core logic is not tied to Windows and works through abstractions, so support for other operating systems can be added later by implementing the corresponding interfaces. 
`Program.cs` is built for Windows, and a console interface was chosen to demonstrate the core functionality.

**Monitoring output example:**

<img width="434" height="221" alt="изображение" src="https://github.com/user-attachments/assets/e027db67-93c3-448f-ad51-a14fadc6bc41" />

**What each metric measures:**
* **Disk load** (`PhysicalDisk` / `LogicalDisk: % Disk Time`) - disk queue busy percentage (%)
* **Top disk process** (`Process: IO Data Bytes/sec`) - read and write speed (B/s - GB/s)
* **Free RAM** (`Memory: Available MBytes`) - amount of available RAM (B - GB)
* **Top memory process** (`Process: Working Set - Private`) - amount of allocated private memory (B - GB)
