# AWS Secrets Manager Setup for ToolHireSystem

## Overview
The application has been migrated to use AWS Secrets Manager for secure database connection string management. This eliminates hard-coded credentials and enables environment-specific configuration.

## Prerequisites
- AWS Account with appropriate permissions
- AWS CLI installed and configured
- IAM permissions to create and access secrets in AWS Secrets Manager

## Setup Instructions

### 1. Create the Secret in AWS Secrets Manager

#### Using AWS CLI:
```bash
aws secretsmanager create-secret \
    --name ToolHireSystem/Database \
    --description "Database connection string for ToolHireSystem" \
    --secret-string '{"connectionString":"Data Source=(LocalDB)\\MSSQLLocalDB;AttachDbFilename=/path/to/Testing.mdf;Persist Security Info=True;User ID=sa;Password=newpassword"}' \
    --region us-east-1
```

#### Using AWS Console:
1. Navigate to AWS Secrets Manager in the AWS Console
2. Click "Store a new secret"
3. Select "Other type of secret"
4. Add key-value pair:
   - Key: `connectionString`
   - Value: Your database connection string
5. Name the secret: `ToolHireSystem/Database`
6. Complete the wizard with default settings

### 2. Configure Environment Variables

The application uses the following environment variables:

| Variable | Description | Default Value |
|----------|-------------|---------------|
| `AWS_SECRET_NAME` | Name of the secret in AWS Secrets Manager | `ToolHireSystem/Database` |
| `AWS_REGION` | AWS region where the secret is stored | `us-east-1` |

#### Setting Environment Variables:

**Windows:**
```cmd
set AWS_SECRET_NAME=ToolHireSystem/Database
set AWS_REGION=us-east-1
```

**Linux/Mac:**
```bash
export AWS_SECRET_NAME=ToolHireSystem/Database
export AWS_REGION=us-east-1
```

**Docker/Container:**
```yaml
environment:
  - AWS_SECRET_NAME=ToolHireSystem/Database
  - AWS_REGION=us-east-1
```

### 3. Configure AWS Credentials

The application automatically retrieves AWS credentials in the following order:

1. **Environment Variables:**
   ```bash
   export AWS_ACCESS_KEY_ID=your_access_key
   export AWS_SECRET_ACCESS_KEY=your_secret_key
   ```

2. **IAM Role (Recommended for Production):**
   - Attach an IAM role to your EC2 instance, ECS task, or Lambda function
   - The role should have the `secretsmanager:GetSecretValue` permission

3. **AWS Credentials File:**
   - Located at `~/.aws/credentials` (Linux/Mac) or `%USERPROFILE%\.aws\credentials` (Windows)

### 4. IAM Permissions Required

The application requires the following IAM permissions:

```json
{
  "Version": "2012-10-17",
  "Statement": [
    {
      "Effect": "Allow",
      "Action": [
        "secretsmanager:GetSecretValue",
        "secretsmanager:DescribeSecret"
      ],
      "Resource": "arn:aws:secretsmanager:us-east-1:ACCOUNT_ID:secret:ToolHireSystem/Database-*"
    },
    {
      "Effect": "Allow",
      "Action": [
        "kms:Decrypt"
      ],
      "Resource": "arn:aws:kms:us-east-1:ACCOUNT_ID:key/KEY_ID",
      "Condition": {
        "StringEquals": {
          "kms:ViaService": "secretsmanager.us-east-1.amazonaws.com"
        }
      }
    }
  ]
}
```

## Secret Format

The secret must be stored in JSON format with the following structure:

```json
{
  "connectionString": "Data Source=your-server;Initial Catalog=your-database;User ID=your-user;Password=your-password"
}
```

## Environment-Specific Configuration

### Development
```bash
export AWS_SECRET_NAME=ToolHireSystem/Database/Dev
export AWS_REGION=us-east-1
```

### Staging
```bash
export AWS_SECRET_NAME=ToolHireSystem/Database/Staging
export AWS_REGION=us-east-1
```

### Production
```bash
export AWS_SECRET_NAME=ToolHireSystem/Database/Prod
export AWS_REGION=us-east-1
```

## Secret Rotation

AWS Secrets Manager supports automatic secret rotation:

1. Navigate to your secret in AWS Secrets Manager
2. Click "Edit rotation"
3. Enable automatic rotation
4. Configure rotation schedule (e.g., every 30 days)
5. Select or create a Lambda function for rotation

## Troubleshooting

### Error: "Secret not found"
- Verify the secret name matches the `AWS_SECRET_NAME` environment variable
- Verify the secret exists in the correct AWS region
- Check IAM permissions

### Error: "Failed to decrypt secret"
- Verify KMS key permissions
- Ensure the IAM role/user has `kms:Decrypt` permission

### Error: "Connection string not found in secret"
- Verify the secret is stored in the correct JSON format
- Ensure the key is named `connectionString` (case-sensitive)

### Error: "Access Denied"
- Verify IAM permissions include `secretsmanager:GetSecretValue`
- Check that the resource ARN in the IAM policy matches your secret

## Migration Notes

### Previous Implementation
The connection string was hard-coded in `DBConnect.cs`:
```csharp
public const string oradb = "Data Source=(LocalDB)\\MSSQLLocalDB;...";
```

### New Implementation
The connection string is retrieved from AWS Secrets Manager at runtime:
```csharp
public static string oradb { get; }
```

### Benefits
- ✅ No credentials in source code
- ✅ Environment-specific configuration
- ✅ Centralized secret management
- ✅ Automatic secret rotation support
- ✅ Audit trail via AWS CloudTrail
- ✅ Encryption at rest and in transit
- ✅ IAM-based access control

## Additional Resources

- [AWS Secrets Manager Documentation](https://docs.aws.amazon.com/secretsmanager/)
- [AWS SDK for .NET Documentation](https://docs.aws.amazon.com/sdk-for-net/)
- [IAM Best Practices](https://docs.aws.amazon.com/IAM/latest/UserGuide/best-practices.html)
