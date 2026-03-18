using Amazon.DynamoDBv2.DataModel;

namespace TesteNoSQL.Database.Tables
{
    [DynamoDBTable("Usuarios")]
    public class Usuario
    {
        [DynamoDBHashKey("id")]
        public string Id { get; set; } = Guid.NewGuid().ToString();

        [DynamoDBProperty("nome")]
        public string Nome { get; set; } = string.Empty;

        [DynamoDBProperty("email")]
        public string Email { get; set; } = string.Empty;

        [DynamoDBProperty("idade")]
        public int Idade { get; set; }

        

        public override string ToString() =>
            $"[{Id}] {Nome} | {Email} | {Idade} anos |";
    }
}
