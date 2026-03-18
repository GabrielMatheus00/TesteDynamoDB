using Amazon.DynamoDBv2.DataModel;
using TesteNoSQL.Configs;
using TesteNoSQL.Database;
using TesteNoSQL.Mapping;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
var accessKey = builder.Configuration["AWS:AccessKey"];
var secretKey = builder.Configuration["AWS:SecretKey"];
var dynamoEndPoint = builder.Configuration["AWS:DynamoEndPoint"];

var dynamoClient = DynamoDBConfig.GetDynamoDBClient(accessKey, secretKey, dynamoEndPoint);
var context = new DynamoDBContextBuilder()
    .WithDynamoDBClient(() => dynamoClient)
    .ConfigureContext(config =>
    {
        config.DisableFetchingTableMetadata = true;
        config.IgnoreNullValues = true;
    })
    .Build();
builder.Services.AddScoped(_ => context);
builder.Services.AddSingleton(dynamoClient);
builder.Services.AddMapping();
var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

await IniatializeDB.CreateTableUsuario(dynamoClient);
app.MapControllers();
app.Run();
