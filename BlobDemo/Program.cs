using System.Text;
using Azure.Storage.Blobs;

Console.WriteLine("starting Blob demo...");

var connectionString = Environment.GetEnvironmentVariable("AZURE_STORAGE_CONNECTION_STRING");

if (string.IsNullOrEmpty(connectionString))
{
    Console.WriteLine("Please set the AZURE_STORAGE_CONNECTION_STRING environment variable.");
    return;
}

var blobServiceClient = new BlobServiceClient(connectionString);

var containerName = "demo";

var containerClient = blobServiceClient.GetBlobContainerClient(containerName);

await containerClient.CreateIfNotExistsAsync();

Console.WriteLine("Container created or already exists.");

var payload = "Hello, Blob Storage!";

var blobName = "sample-blob.txt";

var blobClient = containerClient.GetBlobClient(blobName);

using (var stream = new MemoryStream(Encoding.UTF8.GetBytes(payload)))
{
    await blobClient.UploadAsync(stream, true);
}

Console.WriteLine("Done!");