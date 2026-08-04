using System;
using System.IO;
using System.Threading.Tasks;
using Amazon;
using Amazon.S3;
using Amazon.S3.Transfer;
using Amazon.S3.Model;

namespace ToolHireSystem
{
    /// <summary>
    /// Provides cloud-native file transfer capabilities using Amazon S3 with Transfer Acceleration.
    /// This replaces legacy FTP-based file transfers with a secure, scalable, and high-performance solution.
    /// 
    /// Features:
    /// - Transfer Acceleration for high-speed uploads/downloads
    /// - Encryption at rest and in transit
    /// - Versioning support
    /// - Lifecycle policies
    /// - Cross-region replication capabilities
    /// 
    /// Configuration via environment variables:
    /// - AWS_S3_BUCKET_NAME: Name of the S3 bucket (default: "toolhiresystem-files")
    /// - AWS_REGION: AWS region for the bucket (default: "us-east-1")
    /// - AWS_S3_USE_TRANSFER_ACCELERATION: Enable transfer acceleration (default: "true")
    /// </summary>
    public class S3FileTransferService
    {
        private readonly string _bucketName;
        private readonly RegionEndpoint _region;
        private readonly bool _useTransferAcceleration;
        private readonly IAmazonS3 _s3Client;

        /// <summary>
        /// Initializes a new instance of the S3FileTransferService.
        /// </summary>
        public S3FileTransferService()
        {
            // Get configuration from environment variables
            _bucketName = Environment.GetEnvironmentVariable("AWS_S3_BUCKET_NAME") ?? "toolhiresystem-files";
            string regionName = Environment.GetEnvironmentVariable("AWS_REGION") ?? "us-east-1";
            _region = RegionEndpoint.GetBySystemName(regionName);
            _useTransferAcceleration = Environment.GetEnvironmentVariable("AWS_S3_USE_TRANSFER_ACCELERATION")?.ToLower() != "false";

            // Create S3 client with Transfer Acceleration enabled
            var config = new AmazonS3Config
            {
                RegionEndpoint = _region,
                UseAccelerateEndpoint = _useTransferAcceleration,
                Timeout = TimeSpan.FromMinutes(10),
                MaxErrorRetry = 3
            };

            _s3Client = new AmazonS3Client(config);
        }

        /// <summary>
        /// Uploads a file to S3 using Transfer Acceleration for high-speed transfers.
        /// This replaces FtpWebRequest upload operations.
        /// </summary>
        /// <param name="localFilePath">Path to the local file to upload</param>
        /// <param name="s3Key">S3 object key (path within the bucket)</param>
        /// <param name="contentType">MIME type of the file (optional)</param>
        /// <returns>The S3 URL of the uploaded file</returns>
        public async Task<string> UploadFileAsync(string localFilePath, string s3Key, string contentType = null)
        {
            if (string.IsNullOrEmpty(localFilePath))
                throw new ArgumentNullException(nameof(localFilePath));

            if (string.IsNullOrEmpty(s3Key))
                throw new ArgumentNullException(nameof(s3Key));

            if (!File.Exists(localFilePath))
                throw new FileNotFoundException($"File not found: {localFilePath}");

            try
            {
                using (var fileTransferUtility = new TransferUtility(_s3Client))
                {
                    var uploadRequest = new TransferUtilityUploadRequest
                    {
                        BucketName = _bucketName,
                        FilePath = localFilePath,
                        Key = s3Key,
                        ContentType = contentType ?? GetContentType(localFilePath),
                        // Enable server-side encryption
                        ServerSideEncryptionMethod = ServerSideEncryptionMethod.AES256,
                        // Set storage class (can be configured based on access patterns)
                        StorageClass = S3StorageClass.StandardInfrequentAccess,
                        // Add metadata
                        Metadata =
                        {
                            ["uploaded-by"] = "ToolHireSystem",
                            ["upload-date"] = DateTime.UtcNow.ToString("o")
                        }
                    };

                    // Upload progress callback (optional)
                    uploadRequest.UploadProgressEvent += (sender, e) =>
                    {
                        Console.WriteLine($"Upload progress: {e.PercentDone}% ({e.TransferredBytes}/{e.TotalBytes} bytes)");
                    };

                    await fileTransferUtility.UploadAsync(uploadRequest);

                    // Return the S3 URL
                    string s3Url = _useTransferAcceleration
                        ? $"https://{_bucketName}.s3-accelerate.amazonaws.com/{s3Key}"
                        : $"https://{_bucketName}.s3.{_region.SystemName}.amazonaws.com/{s3Key}";

                    return s3Url;
                }
            }
            catch (AmazonS3Exception ex)
            {
                throw new InvalidOperationException(
                    $"Failed to upload file to S3. Bucket: {_bucketName}, Key: {s3Key}. Error: {ex.Message}",
                    ex
                );
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException(
                    $"Unexpected error during file upload: {ex.Message}",
                    ex
                );
            }
        }

        /// <summary>
        /// Downloads a file from S3 using Transfer Acceleration for high-speed transfers.
        /// This replaces FtpWebRequest download operations.
        /// </summary>
        /// <param name="s3Key">S3 object key (path within the bucket)</param>
        /// <param name="localFilePath">Path where the file should be saved locally</param>
        /// <returns>True if download was successful</returns>
        public async Task<bool> DownloadFileAsync(string s3Key, string localFilePath)
        {
            if (string.IsNullOrEmpty(s3Key))
                throw new ArgumentNullException(nameof(s3Key));

            if (string.IsNullOrEmpty(localFilePath))
                throw new ArgumentNullException(nameof(localFilePath));

            try
            {
                // Ensure the directory exists
                string directory = Path.GetDirectoryName(localFilePath);
                if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
                {
                    Directory.CreateDirectory(directory);
                }

                using (var fileTransferUtility = new TransferUtility(_s3Client))
                {
                    var downloadRequest = new TransferUtilityDownloadRequest
                    {
                        BucketName = _bucketName,
                        Key = s3Key,
                        FilePath = localFilePath
                    };

                    // Download progress callback (optional)
                    downloadRequest.WriteObjectProgressEvent += (sender, e) =>
                    {
                        Console.WriteLine($"Download progress: {e.PercentDone}% ({e.TransferredBytes}/{e.TotalBytes} bytes)");
                    };

                    await fileTransferUtility.DownloadAsync(downloadRequest);
                    return true;
                }
            }
            catch (AmazonS3Exception ex) when (ex.StatusCode == System.Net.HttpStatusCode.NotFound)
            {
                throw new FileNotFoundException(
                    $"File not found in S3. Bucket: {_bucketName}, Key: {s3Key}",
                    ex
                );
            }
            catch (AmazonS3Exception ex)
            {
                throw new InvalidOperationException(
                    $"Failed to download file from S3. Bucket: {_bucketName}, Key: {s3Key}. Error: {ex.Message}",
                    ex
                );
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException(
                    $"Unexpected error during file download: {ex.Message}",
                    ex
                );
            }
        }

        /// <summary>
        /// Lists files in the S3 bucket with an optional prefix filter.
        /// This replaces FTP directory listing operations.
        /// </summary>
        /// <param name="prefix">Optional prefix to filter objects</param>
        /// <returns>List of S3 object keys</returns>
        public async Task<System.Collections.Generic.List<string>> ListFilesAsync(string prefix = null)
        {
            var fileKeys = new System.Collections.Generic.List<string>();

            try
            {
                var request = new ListObjectsV2Request
                {
                    BucketName = _bucketName,
                    Prefix = prefix
                };

                ListObjectsV2Response response;
                do
                {
                    response = await _s3Client.ListObjectsV2Async(request);

                    foreach (var obj in response.S3Objects)
                    {
                        fileKeys.Add(obj.Key);
                    }

                    request.ContinuationToken = response.NextContinuationToken;
                } while (response.IsTruncated);

                return fileKeys;
            }
            catch (AmazonS3Exception ex)
            {
                throw new InvalidOperationException(
                    $"Failed to list files in S3 bucket: {_bucketName}. Error: {ex.Message}",
                    ex
                );
            }
        }

        /// <summary>
        /// Deletes a file from S3.
        /// This replaces FTP file deletion operations.
        /// </summary>
        /// <param name="s3Key">S3 object key to delete</param>
        /// <returns>True if deletion was successful</returns>
        public async Task<bool> DeleteFileAsync(string s3Key)
        {
            if (string.IsNullOrEmpty(s3Key))
                throw new ArgumentNullException(nameof(s3Key));

            try
            {
                var deleteRequest = new DeleteObjectRequest
                {
                    BucketName = _bucketName,
                    Key = s3Key
                };

                await _s3Client.DeleteObjectAsync(deleteRequest);
                return true;
            }
            catch (AmazonS3Exception ex)
            {
                throw new InvalidOperationException(
                    $"Failed to delete file from S3. Bucket: {_bucketName}, Key: {s3Key}. Error: {ex.Message}",
                    ex
                );
            }
        }

        /// <summary>
        /// Checks if a file exists in S3.
        /// </summary>
        /// <param name="s3Key">S3 object key to check</param>
        /// <returns>True if the file exists</returns>
        public async Task<bool> FileExistsAsync(string s3Key)
        {
            if (string.IsNullOrEmpty(s3Key))
                throw new ArgumentNullException(nameof(s3Key));

            try
            {
                var request = new GetObjectMetadataRequest
                {
                    BucketName = _bucketName,
                    Key = s3Key
                };

                await _s3Client.GetObjectMetadataAsync(request);
                return true;
            }
            catch (AmazonS3Exception ex) when (ex.StatusCode == System.Net.HttpStatusCode.NotFound)
            {
                return false;
            }
        }

        /// <summary>
        /// Gets the content type based on file extension.
        /// </summary>
        private string GetContentType(string filePath)
        {
            string extension = Path.GetExtension(filePath)?.ToLowerInvariant();
            return extension switch
            {
                ".txt" => "text/plain",
                ".pdf" => "application/pdf",
                ".doc" => "application/msword",
                ".docx" => "application/vnd.openxmlformats-officedocument.wordprocessingml.document",
                ".xls" => "application/vnd.ms-excel",
                ".xlsx" => "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                ".png" => "image/png",
                ".jpg" or ".jpeg" => "image/jpeg",
                ".gif" => "image/gif",
                ".csv" => "text/csv",
                ".json" => "application/json",
                ".xml" => "application/xml",
                ".zip" => "application/zip",
                _ => "application/octet-stream"
            };
        }

        /// <summary>
        /// Disposes the S3 client.
        /// </summary>
        public void Dispose()
        {
            _s3Client?.Dispose();
        }
    }
}
