using grpcFileTransportServer;
using Google.Protobuf.WellKnownTypes;
using Grpc.Core;
using Google.Protobuf;  // ByteString için
using System.IO;        // Path için

namespace GrpcFileStreaming.Server.Services
{
    public class FileTransportService:FileService.FileServiceBase
    {
        readonly IWebHostEnvironment _env;
        /// <summary>
        /// Constructor for FileTransportService
        /// </summary>
        /// <param name="env">Web hosting environment</param>
        public FileTransportService(IWebHostEnvironment env)
        {
            _env = env;
        }


       public override async Task<Empty> FileUpload(IAsyncStreamReader<BytesContent> requestStream, ServerCallContext context)
       {
    string path = Path.Combine(_env.WebRootPath, "files");
    if (!Directory.Exists(path))
        Directory.CreateDirectory(path);

    FileStream fileStream = null;
    long chunkSize = 0;

    try
    {
        int count = 0;
        while (await requestStream.MoveNext())
        {
            if (count++ == 0)
            {
                var fileName = $"{requestStream.Current.Info.FileName}{requestStream.Current.Info.FileExtension}";
                fileStream = new FileStream(Path.Combine(path, fileName), FileMode.CreateNew, FileAccess.Write);
                fileStream.SetLength(requestStream.Current.FileSize);
            }

            var buffer = requestStream.Current.Buffer.ToByteArray();
            await fileStream.WriteAsync(buffer, 0, buffer.Length);

            chunkSize += requestStream.Current.ReadedByte;
            var percent = Math.Round((double)chunkSize / requestStream.Current.FileSize * 100, 2);
            Console.WriteLine($"{percent}%");
        }
    }
    finally
    {
        if (fileStream != null)
            await fileStream.DisposeAsync();
    }

    return new Empty();
}



public override async Task FileDownload(grpcFileTransportServer.FileInfo request, IServerStreamWriter<BytesContent> responseStream, ServerCallContext context)
{
    string path = Path.Combine(_env.WebRootPath, "files");
    using FileStream fileStream = new FileStream($"{path}/{request.FileName}{request.FileExtension}", FileMode.Open, FileAccess.Read);
    byte[] buffer = new byte[2048];
    
    int readBytes = 0;
    while ((readBytes = await fileStream.ReadAsync(buffer, 0, buffer.Length)) > 0)
    {
        BytesContent content = new BytesContent
        {
            FileSize = fileStream.Length,
            Buffer = ByteString.CopyFrom(buffer, 0, readBytes),
            ReadedByte = readBytes,
            Info = new grpcFileTransportServer.FileInfo
            {
                FileName = Path.GetFileNameWithoutExtension(fileStream.Name),
                FileExtension = Path.GetExtension(fileStream.Name)
            }
        };
        
        await responseStream.WriteAsync(content);
        Console.WriteLine($"Sent {readBytes} bytes of {fileStream.Length} bytes.");
    }
}

}
}
