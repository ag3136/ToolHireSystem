using System;
using System.Threading.Tasks;
using Amazon;
using Amazon.S3;
using Amazon.S3.Transfer;
// Legacy FTP protocol (System.Net.FtpWebRequest) has been replaced with Amazon S3 Transfer Acceleration
// for cloud-native, secure, and high-performance file transfers. See S3FileTransferService.cs
using Amazon.SecretsManager;
using Amazon.SecretsManager.Model;
using Newtonsoft.Json.Linq;

namespace ToolHireSystem
{
    class DBConnect
    {
        private static string _connectionString;
        private static readonly object _lock = new object();

        /// <summary>
        /// Gets the database connection string from AWS Secrets Manager.
        /// The connection string is cached after the first retrieval.
        /// </summary>
        public static string oradb
        {
            get
            {
                if (_connectionString == null)
                {
                    lock (_lock)
                    {
                        if (_connectionString == null)
                        {
                            _connectionString = GetConnectionStringFromSecretsManager().GetAwaiter().GetResult();
                        }
                    }
                }
                return _connectionString;
            }
        }

        /// <summary>
        /// Retrieves the database connection string from AWS Secrets Manager.
        /// The secret name and AWS region can be configured via environment variables:
        /// - AWS_SECRET_NAME: Name of the secret in AWS Secrets Manager (default: "ToolHireSystem/Database")
        /// - AWS_REGION: AWS region where the secret is stored (default: "us-east-1")
        /// </summary>
        private static async Task<string> GetConnectionStringFromSecretsManager()
        {
            // Get configuration from environment variables
            string secretName = Environment.GetEnvironmentVariable("AWS_SECRET_NAME") ?? "ToolHireSystem/Database";
            string region = Environment.GetEnvironmentVariable("AWS_REGION") ?? "us-east-1";

            try
            {
                // Create AWS Secrets Manager client
                // IAM credentials are automatically retrieved from:
                // 1. Environment variables (AWS_ACCESS_KEY_ID, AWS_SECRET_ACCESS_KEY)
                // 2. IAM role attached to EC2 instance, ECS task, or Lambda function
                // 3. AWS credentials file (~/.aws/credentials)
                var config = new AmazonSecretsManagerConfig
                {
                    RegionEndpoint = RegionEndpoint.GetBySystemName(region)
                };

                using (var client = new AmazonSecretsManagerClient(config))
                {
                    var request = new GetSecretValueRequest
                    {
                        SecretId = secretName,
                        VersionStage = "AWSCURRENT" // Get the current version of the secret
                    };

                    GetSecretValueResponse response = await client.GetSecretValueAsync(request);

                    // The secret can be stored as either a string or binary
                    string secretString;
                    if (response.SecretString != null)
                    {
                        secretString = response.SecretString;
                    }
                    else
                    {
                        // If stored as binary, decode it
                        var memoryStream = response.SecretBinary;
                        var reader = new System.IO.StreamReader(memoryStream);
                        secretString = System.Text.Encoding.UTF8.GetString(Convert.FromBase64String(reader.ReadToEnd()));
                    }

                    // Parse the secret JSON to extract the connection string
                    // Expected format: {"connectionString": "Data Source=..."}
                    var secretJson = JObject.Parse(secretString);
                    string connectionString = secretJson["connectionString"]?.ToString();

                    if (string.IsNullOrEmpty(connectionString))
                    {
                        throw new InvalidOperationException(
                            $"Connection string not found in secret '{secretName}'. " +
                            "Expected JSON format: {{\"connectionString\": \"Data Source=...\"}}"
                        );
                    }

                    return connectionString;
                }
            }
            catch (ResourceNotFoundException)
            {
                throw new InvalidOperationException(
                    $"Secret '{secretName}' not found in AWS Secrets Manager in region '{region}'. " +
                    "Please create the secret with the database connection string."
                );
            }
            catch (InvalidRequestException ex)
            {
                throw new InvalidOperationException(
                    $"Invalid request to AWS Secrets Manager: {ex.Message}",
                    ex
                );
            }
            catch (InvalidParameterException ex)
            {
                throw new InvalidOperationException(
                    $"Invalid parameter in AWS Secrets Manager request: {ex.Message}",
                    ex
                );
            }
            catch (DecryptionFailureException ex)
            {
                throw new InvalidOperationException(
                    $"Failed to decrypt secret '{secretName}'. Check KMS key permissions: {ex.Message}",
                    ex
                );
            }
            catch (InternalServiceErrorException ex)
            {
                throw new InvalidOperationException(
                    $"AWS Secrets Manager internal error: {ex.Message}",
                    ex
                );
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException(
                    $"Failed to retrieve connection string from AWS Secrets Manager: {ex.Message}",
                    ex
                );
            }
        }
    }
}
