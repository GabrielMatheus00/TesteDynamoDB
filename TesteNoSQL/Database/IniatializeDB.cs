using Amazon.DynamoDBv2;
using Amazon.DynamoDBv2.DocumentModel;
using Amazon.DynamoDBv2.Model;
using TesteNoSQL.Database.Tables;

namespace TesteNoSQL.Database
{
    public static class IniatializeDB
    {
        public static async Task CreateTableUsuario(AmazonDynamoDBClient client)
        {
            var request = new CreateTableRequest
            {
                
                TableName = "Usuarios",
                KeySchema =
               [
                   new KeySchemaElement("id", KeyType.HASH)
               ],
                AttributeDefinitions =
               [
                   new AttributeDefinition("id", ScalarAttributeType.S)
               ],
                BillingMode = BillingMode.PAY_PER_REQUEST
            };
            try
            {
                await client.DescribeTableAsync(request.TableName);
            }
            catch (ResourceNotFoundException)
            {
                await client.CreateTableAsync(request);
            }
             
        }
           
    }
}
