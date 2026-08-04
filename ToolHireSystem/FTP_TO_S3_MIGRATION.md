# FTP to Amazon S3 Migration Guide

## Overview

This application has been migrated from legacy FTP-based file transfers to Amazon S3 with Transfer Acceleration. This migration provides:

- **Higher Performance**: Transfer Acceleration uses Amazon CloudFront's globally distributed edge locations
- **Better Security**: Encryption at rest (AES-256) and in transit (TLS)
- **Scalability**: No connection limits or server capacity constraints
- **Reliability**: 99.999999999% (11 9's) durability
- **Advanced Features**: Versioning, lifecycle policies, cross-region replication

## What Changed

### Before (Legacy FTP)
```csharp
// Old FTP-based code (REMOVED)
using System.Net;

FtpWebRequest request = (FtpWebRequest)WebRequest.Create("ftp://server/file.txt");
request.Method = WebRequestMethods.Ftp.UploadFile;
request.Credentials = new NetworkCredential("username", "password");
// ... upload logic
```

### After (Amazon S3 with Transfer Acceleration)
```csharp
using ToolHireSystem;

var s3Service = new S3FileTransferService();

// Upload a file
string s3Url = await s3Service.UploadFileAsync(
    localFilePath: @"C:\data\file.txt",
    s3Key: "uploads/file.txt"
);

// Download a file
await s3Service.DownloadFileAsync(
    s3Key: "uploads/file.txt",
    localFilePath: @"C:\data\downloaded-file.txt"
);

// List files
var files = await s3Service.ListFilesAsync(prefix: "uploads/");

// Delete a file
await s3Service.DeleteFileAsync("uploads/file.txt");

// Check if file exists
bool exists = await s3Service.FileExistsAsync("uploads/file.txt");
```

## Configuration

### Environment Variables

Set these environment variables to configure the S3 file transfer service:

| Variable | Description | Default |
|----------|-------------|---------|
| `AWS_S3_BUCKET_NAME` | Name of the S3 bucket | `toolhiresystem-files` |
| `AWS_REGION` | AWS region for the bucket | `us-east-1` |
| `AWS_S3_USE_TRANSFER_ACCELERATION` | Enable transfer acceleration | `true` |

### AWS Credentials

The service automatically retrieves AWS credentials from:
1. Environment variables (`AWS_ACCESS_KEY_ID`, `AWS_SECRET_ACCESS_KEY`)
2. IAM role attached to EC2 instance, ECS task, or Lambda function (recommended)
3. AWS credentials file (`~/.aws/credentials`)

## Setup Instructions

### 1. Create S3 Bucket

```bash
# Create the bucket
aws s3 mb s3://toolhiresystem-files --region us-east-1

# Enable versioning (recommended)
aws s3api put-bucket-versioning \
    --bucket toolhiresystem-files \
    --versioning-configuration Status=Enabled

# Enable Transfer Acceleration
aws s3api put-bucket-accelerate-configuration \
    --bucket toolhiresystem-files \
    --accelerate-configuration Status=Enabled

# Enable encryption
aws s3api put-bucket-encryption \
    --bucket toolhiresystem-files \
    --server-side-encryption-configuration '{
        "Rules": [{
            "ApplyServerSideEncryptionByDefault": {
                "SSEAlgorithm": "AES256"
            }
        }]
    }'
```

### 2. Configure IAM Permissions

Create an IAM policy with the following permissions:

```json
{
    "Version": "2012-10-17",
    "Statement": [
        {
            "Effect": "Allow",
            "Action": [
                "s3:PutObject",
                "s3:GetObject",
                "s3:DeleteObject",
                "s3:ListBucket",
                "s3:GetObjectMetadata"
            ],
            "Resource": [
                "arn:aws:s3:::toolhiresystem-files",
                "arn:aws:s3:::toolhiresystem-files/*"
            ]
        }
    ]
}
```

Attach this policy to:
- The IAM role used by your EC2 instance, ECS task, or Lambda function
- Or the IAM user whose credentials are configured

### 3. Set Environment Variables

**For Windows:**
```cmd
setx AWS_S3_BUCKET_NAME "toolhiresystem-files"
setx AWS_REGION "us-east-1"
setx AWS_S3_USE_TRANSFER_ACCELERATION "true"
```

**For Linux/Mac:**
```bash
export AWS_S3_BUCKET_NAME="toolhiresystem-files"
export AWS_REGION="us-east-1"
export AWS_S3_USE_TRANSFER_ACCELERATION="true"
```

**For Docker/Container:**
```yaml
environment:
  - AWS_S3_BUCKET_NAME=toolhiresystem-files
  - AWS_REGION=us-east-1
  - AWS_S3_USE_TRANSFER_ACCELERATION=true
```

## Usage Examples

### Upload a File

```csharp
var s3Service = new S3FileTransferService();

try
{
    string s3Url = await s3Service.UploadFileAsync(
        localFilePath: @"C:\reports\monthly-report.pdf",
        s3Key: "reports/2024/monthly-report.pdf",
        contentType: "application/pdf"
    );
    
    Console.WriteLine($"File uploaded successfully: {s3Url}");
}
catch (Exception ex)
{
    Console.WriteLine($"Upload failed: {ex.Message}");
}
```

### Download a File

```csharp
var s3Service = new S3FileTransferService();

try
{
    bool success = await s3Service.DownloadFileAsync(
        s3Key: "reports/2024/monthly-report.pdf",
        localFilePath: @"C:\downloads\monthly-report.pdf"
    );
    
    if (success)
    {
        Console.WriteLine("File downloaded successfully");
    }
}
catch (FileNotFoundException ex)
{
    Console.WriteLine($"File not found: {ex.Message}");
}
catch (Exception ex)
{
    Console.WriteLine($"Download failed: {ex.Message}");
}
```

### List Files in a Directory

```csharp
var s3Service = new S3FileTransferService();

try
{
    var files = await s3Service.ListFilesAsync(prefix: "reports/2024/");
    
    Console.WriteLine($"Found {files.Count} files:");
    foreach (var file in files)
    {
        Console.WriteLine($"  - {file}");
    }
}
catch (Exception ex)
{
    Console.WriteLine($"List failed: {ex.Message}");
}
```

## Benefits Over FTP

### Performance
- **Transfer Acceleration**: Up to 50-500% faster for long-distance transfers
- **Parallel Uploads**: Automatic multipart upload for large files
- **Edge Locations**: Uses CloudFront's global network

### Security
- **Encryption at Rest**: AES-256 server-side encryption
- **Encryption in Transit**: TLS 1.2+ for all transfers
- **IAM Integration**: Fine-grained access control
- **No Credentials in Code**: Uses IAM roles

### Reliability
- **Durability**: 99.999999999% (11 9's)
- **Availability**: 99.99% SLA
- **Automatic Retries**: Built-in retry logic
- **Versioning**: Keep multiple versions of files

### Scalability
- **No Connection Limits**: Unlimited concurrent transfers
- **No Server Management**: Fully managed service
- **Auto-scaling**: Handles any load automatically

### Cost
- **Pay-per-use**: No server maintenance costs
- **Lifecycle Policies**: Automatic archival to cheaper storage
- **No Bandwidth Limits**: No FTP server bandwidth constraints

## Migration Checklist

- [x] Install AWS SDK for S3 (`AWSSDK.S3` NuGet package)
- [x] Create `S3FileTransferService` class
- [x] Update `DBConnect.cs` to reference S3 instead of FTP
- [x] Remove legacy FTP code and dependencies
- [ ] Create S3 bucket in AWS
- [ ] Enable Transfer Acceleration on bucket
- [ ] Configure IAM permissions
- [ ] Set environment variables
- [ ] Test file upload functionality
- [ ] Test file download functionality
- [ ] Test file listing functionality
- [ ] Update application documentation
- [ ] Train users on new file locations

## Troubleshooting

### Transfer Acceleration Not Working
- Verify Transfer Acceleration is enabled on the bucket
- Check that `AWS_S3_USE_TRANSFER_ACCELERATION` is set to `true`
- Some regions don't support Transfer Acceleration

### Access Denied Errors
- Verify IAM permissions include required S3 actions
- Check bucket policy doesn't deny access
- Ensure AWS credentials are configured correctly

### Slow Transfers
- Enable Transfer Acceleration if not already enabled
- Check network connectivity
- Verify you're using the correct region

### File Not Found
- Verify the S3 key (path) is correct
- Check the bucket name is correct
- Ensure the file was uploaded successfully

## Support

For issues or questions:
1. Check AWS S3 documentation: https://docs.aws.amazon.com/s3/
2. Review CloudWatch logs for detailed error messages
3. Contact your AWS support team

## Additional Resources

- [AWS S3 Transfer Acceleration](https://docs.aws.amazon.com/AmazonS3/latest/userguide/transfer-acceleration.html)
- [AWS SDK for .NET](https://docs.aws.amazon.com/sdk-for-net/)
- [S3 Best Practices](https://docs.aws.amazon.com/AmazonS3/latest/userguide/best-practices.html)
