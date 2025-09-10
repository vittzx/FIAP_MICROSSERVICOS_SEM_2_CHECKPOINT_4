using MongoDB.Driver;
using StackExchange.Redis;
using UserSessionApp.Api.Repositories;
using UserSessionApp.Api.Services;

var builder = WebApplication.CreateBuilder(args);

// --- MongoDB ---
var mongoConn = builder.Configuration.GetConnectionString("Mongo") ?? "mongodb://localhost:27017";
var mongoClient = new MongoClient(mongoConn);
var mongoDatabase = mongoClient.GetDatabase("UserSessionDb");
builder.Services.AddSingleton<IMongoDatabase>(mongoDatabase);
builder.Services.AddSingleton<UserRepository>();

// --- Redis ---
var redisConn = builder.Configuration.GetConnectionString("Redis") ?? "localhost:6379";
var redis = ConnectionMultiplexer.Connect(redisConn);
builder.Services.AddSingleton<IConnectionMultiplexer>(redis);
builder.Services.AddSingleton<CacheService>();

// --- Services ---
builder.Services.AddScoped<UserService>();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();

var app = builder.Build();

app.MapControllers();

app.Run();
