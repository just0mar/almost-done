using Google.Cloud.Storage.V1;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using SportsPlatform.Auth.Core.Interfaces;
using System.IO;

namespace SportsPlatform.Auth.Infrastructure.Services;

public class GoogleCloudStorageService : IFileStorageService
{
    private readonly StorageClient _storageClient;
    private readonly string _bucketName;

    public GoogleCloudStorageService(IConfiguration configuration)
    {
        _bucketName = configuration["Storage:BucketName"] ?? "equipex-media-storage";
        // When running on Google Cloud Compute Engine, StorageClient.Create() automatically
        // uses the attached service account credentials from the metadata server.
        _storageClient = StorageClient.Create();
    }

    public async Task<string> SaveFileAsync(Stream stream, string fileName, string category)
    {
        var objectName = $"{category}/{Guid.NewGuid()}_{fileName}";
        await _storageClient.UploadObjectAsync(_bucketName, objectName, null, stream);
        return $"https://storage.googleapis.com/{_bucketName}/{objectName}";
    }

    public async Task DeleteFileAsync(string fileUrl)
    {
        if (string.IsNullOrEmpty(fileUrl)) return;
        var prefix = $"https://storage.googleapis.com/{_bucketName}/";
        if (fileUrl.StartsWith(prefix))
        {
            var objectName = fileUrl.Substring(prefix.Length);
            try
            {
                await _storageClient.DeleteObjectAsync(_bucketName, objectName);
            }
            catch (Google.GoogleApiException ex) when (ex.HttpStatusCode == System.Net.HttpStatusCode.NotFound)
            {
                // Ignore if not found
            }
        }
    }
}
