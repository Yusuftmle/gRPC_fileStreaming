using Grpc.Net.Client;
using Grpc.Core;
using grpcFileTransportDownloadClient;
using Google.Protobuf;
using System.IO;

var channel = GrpcChannel.ForAddress("http://localhost:5026");
var client = new FileService.FileServiceClient(channel);

string downloadPath = @"C:\Users\hucks\OneDrive\Masaüstü\gRPC_fileStreaming\grpcDownloadClient\DownloadFiles";

var fileInfo = new grpcFileTransportDownloadClient.FileInfo
{
    FileName = "Dying Light 2 Stay Human 2024.10.22 - 21.52.27.04",
    FileExtension = ".mp4"
};

FileStream? fileStream = null;

var request = client.FileDownload(fileInfo);

CancellationTokenSource cts = new CancellationTokenSource();
CancellationToken token = cts.Token;

decimal chunkSize = 0;
int count = 0;

while (await request.ResponseStream.MoveNext(token))
{
    if (count++ == 0)
    {
        fileStream = new FileStream($@"{downloadPath}\{request.ResponseStream.Current.Info.FileName}{request.ResponseStream.Current.Info.FileExtension}", FileMode.Create, FileAccess.Write);
        fileStream.SetLength(request.ResponseStream.Current.FileSize);
    }

    var buffer = request.ResponseStream.Current.Buffer.ToByteArray();
    await fileStream!.WriteAsync(buffer, 0, request.ResponseStream.Current.ReadedByte);

    chunkSize += request.ResponseStream.Current.ReadedByte;
    var percent = Math.Round((double)chunkSize / request.ResponseStream.Current.FileSize * 100, 2);
    Console.WriteLine($"{percent}%");
}

Console.WriteLine($"File Downloaded: {request.ResponseStream.Current?.Info.FileName}{request.ResponseStream.Current?.Info.FileExtension}");

fileStream?.Close();