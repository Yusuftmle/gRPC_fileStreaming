# 📁 gRPC File Streaming System

<div align="center">

![gRPC](https://img.shields.io/badge/gRPC-4285F4?style=for-the-badge&logo=grpc&logoColor=white)
![.NET](https://img.shields.io/badge/.NET-9.0-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)
![C#](https://img.shields.io/badge/C%23-239120?style=for-the-badge&logo=c-sharp&logoColor=white)
![License](https://img.shields.io/badge/License-MIT-yellow.svg?style=for-the-badge)

**A high-performance file transfer system built with .NET 9 and gRPC**

[🚀 Quick Start](#-quick-start) • [📖 Documentation](#-api-reference) • [🤝 Contributing](#-contributing)

</div>

---

## 🚀 Features

- 🔄 **Bidirectional File Transfer**: Upload and download files using gRPC streaming
- 📦 **Chunked Transfer**: Efficient handling of large files through 2KB chunks
- 📊 **Real-time Progress**: Live progress tracking during file operations
- 🌐 **Cross-platform**: Works on Windows, macOS, and Linux
- ⚡ **High Performance**: Built with .NET 9 and modern gRPC implementation
- 🏗️ **Clean Architecture**: Separation between server and client applications

## 🏗️ System Architecture

```mermaid
graph TB
    subgraph "Client Applications"
        UC[Upload Client<br/>Console App]
        DC[Download Client<br/>Console App]
    end
    
    subgraph "gRPC Server"
        GS[FileTransportService]
        FS[wwwroot/files/]
    end
    
    subgraph "Protocol Definition"
        PB[FileTransport.proto]
    end
    
    UC -->|FileUpload Stream| GS
    DC -->|FileDownload Request| GS
    GS -->|Store Files| FS
    GS -->|Stream Files| DC
    PB -.->|Defines Contract| UC
    PB -.->|Defines Contract| DC
    PB -.->|Defines Contract| GS
    
    style UC fill:#e1f5fe
    style DC fill:#e8f5e8
    style GS fill:#fff3e0
    style PB fill:#f3e5f5
```

## 🛠️ Technology Stack

- **.NET 9**: Latest framework with improved performance
- **gRPC**: High-performance RPC framework  
- **Protocol Buffers**: Efficient binary serialization
- **ASP.NET Core**: Web hosting and dependency injection

## 📋 Prerequisites

- [.NET 9 SDK](https://dotnet.microsoft.com/download/dotnet/9.0)
- Visual Studio 2022 or VS Code
- Git

## ⚡ Quick Start

### 1️⃣ Clone Repository
```bash
git clone https://github.com/yourusername/grpc-file-streaming.git
cd grpc-file-streaming
```

### 2️⃣ Start the Server
```bash
cd GrpcFileStreaming.Server
dotnet restore
dotnet run
```
Server will start on `http://localhost:5026`

### 3️⃣ Upload a File
```bash
# Open new terminal
cd GrpcFileStreaming.Client
dotnet restore
dotnet run
```

### 4️⃣ Download a File
```bash
# Open another terminal
cd grpcDownloadClient
dotnet restore
dotnet run
```

## 📊 API Reference

### gRPC Service Definition
```protobuf
service FileService {
  rpc FileDownload (FileInfo) returns (stream BytesContent);
  rpc FileUpload (stream BytesContent) returns (google.protobuf.Empty);
}

message FileInfo {
  string fileName = 1;
  string fileExtension = 2;
}

message BytesContent {
  int64 fileSize = 1;
  bytes buffer = 2;
  int32 readedByte = 3;
  FileInfo info = 4;
}
```

## 📁 Project Structure

```
📦 grpc-file-streaming/
├── 🖥️ GrpcFileStreaming.Server/
│   ├── 📋 Services/
│   │   └── FileTransportService.cs    # Core gRPC service implementation
│   ├── 📡 Protos/
│   │   └── FileTransport.proto        # Protocol buffer definition
│   ├── 🌐 wwwroot/
│   │   └── files/                     # File storage directory
│   ├── ⚙️ Program.cs                   # Server configuration
│   └── 📦 GrpcFileStreaming.Server.csproj
├── 📤 GrpcFileStreaming.Client/
│   ├── 📂 Program.cs                   # Upload client
│   └── 📦 GrpcFileStreaming.Client.csproj
├── 📥 grpcDownloadClient/
│   ├── 📂 Program.cs                   # Download client  
│   └── 📦 grpcDownloadClient.csproj
└── 📄 README.md
```

## 💻 Usage Examples

### Upload Example
```csharp
var upload = client.FileUpload();
byte[] buffer = new byte[2048];
int bytesRead;

while ((bytesRead = await fileStream.ReadAsync(buffer, 0, buffer.Length)) > 0)
{
    var content = new BytesContent
    {
        FileSize = fileStream.Length,
        Buffer = ByteString.CopyFrom(buffer, 0, bytesRead),
        ReadedByte = bytesRead,
        Info = new FileInfo
        {
            FileName = Path.GetFileNameWithoutExtension(file),
            FileExtension = Path.GetExtension(file)
        }
    };
    
    await upload.RequestStream.WriteAsync(content);
    
    // Progress calculation
    var progress = (double)totalUploaded / fileStream.Length * 100;
    Console.WriteLine($"Upload Progress: {progress:F1}%");
}
```

### Download Example
```csharp
var request = client.FileDownload(fileInfo);

while (await request.ResponseStream.MoveNext(token))
{
    var buffer = request.ResponseStream.Current.Buffer.ToByteArray();
    await fileStream.WriteAsync(buffer, 0, buffer.Length);
    
    // Progress tracking
    var percent = Math.Round((double)downloadedBytes / totalSize * 100, 2);
    Console.WriteLine($"Download Progress: {percent}%");
}
```

## 📈 Current Features & Performance

- **Chunk Size**: 2KB for optimal memory usage
- **Streaming**: Real-time data transfer without loading entire files into memory  
- **Progress Tracking**: Percentage-based progress reporting
- **Async Operations**: Non-blocking I/O operations
- **File Storage**: Local file system storage in `wwwroot/files/`

## 🧪 Testing

Run the applications:
```bash
# Test server
cd GrpcFileStreaming.Server
dotnet run

# Test upload client
cd ../GrpcFileStreaming.Client  
dotnet run

# Test download client
cd ../grpcDownloadClient
dotnet run
```

## 🛣️ Future Enhancements (Roadmap)

- [ ] **Authentication & Authorization**: JWT token implementation
- [ ] **Database Integration**: File metadata storage with Entity Framework
- [ ] **Web UI**: Browser-based file management interface
- [ ] **Docker Support**: Containerized deployment
- [ ] **Resumable Uploads**: Support for interrupted transfer recovery
- [ ] **File Compression**: Built-in compression for better performance
- [ ] **Load Balancing**: Multiple server instance support

## 🤝 Contributing

1. Fork the repository
2. Create your feature branch (`git checkout -b feature/AmazingFeature`)
3. Commit your changes (`git commit -m 'Add some AmazingFeature'`)
4. Push to the branch (`git push origin feature/AmazingFeature`)
5. Open a Pull Request

## 📝 License

This project is licensed under the MIT License - see the [LICENSE](LICENSE) file for details.

## 🙏 Acknowledgments

- gRPC Team for the excellent framework
- .NET Team for continuous improvements
- Protocol Buffers for efficient serialization

---

⭐ **Star this repository if you find it helpful!**
