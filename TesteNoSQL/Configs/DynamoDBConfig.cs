using Amazon.DynamoDBv2;
using Amazon.Runtime;

namespace TesteNoSQL.Configs
{
    public static class DynamoDBConfig
    {

        private static BasicAWSCredentials GenerateCredencials(string awsAccessKey, string awsSecretKey)
        {
            var credentials = new BasicAWSCredentials(
               awsAccessKey,
                awsSecretKey);
            return credentials;
        }
        public static AmazonDynamoDBClient GetDynamoDBClient(string awsAccessKey, string awsSecretKey, string dynamoEndPoint)
        {
            var credentials = GenerateCredencials(awsAccessKey, awsSecretKey);
            var config = new AmazonDynamoDBConfig
            {
                ServiceURL = dynamoEndPoint
            };
            return new AmazonDynamoDBClient(credentials, config);
        }
    }
}
