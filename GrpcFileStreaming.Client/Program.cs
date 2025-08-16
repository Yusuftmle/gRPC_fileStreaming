using Grpc.Net.Client;
using Grpc.Core;
using grpcFileTransportClient;
using Google.Protobuf;
using System.IO;

var channel = GrpcChannel.ForAddress("http://localhost:5026");
var client = new FileService.FileServiceClient(channel);

string file = "C:\\Users\\hucks\\Videos\\Dying Light 2 Stay Human\\Dying Light 2 Stay Human 2024.10.22 - 21.52.27.04.mp4"; // I added a file extension

using FileStream fileStream = new FileStream(file, FileMode.Open, FileAccess.Read);

var upload = client.FileUpload();

byte[] buffer = new byte[2048]; // 2 KB buffer
int bytesRead;

while ((bytesRead = await fileStream.ReadAsync(buffer, 0, buffer.Length)) > 0)
{
    var content = new BytesContent
    {
        FileSize = fileStream.Length,
        Buffer = ByteString.CopyFrom(buffer, 0, bytesRead),
        ReadedByte = bytesRead,
        Info = new grpcFileTransportClient.FileInfo
        {
            FileName = Path.GetFileNameWithoutExtension(file),
            FileExtension = Path.GetExtension(file)
        }
    };
    
    await upload.RequestStream.WriteAsync(content);
}

await upload.RequestStream.CompleteAsync();
var response = await upload;

Console.WriteLine("Upload completed!");