using Local_RAGPoc_Demo1.RAGPoc.Core.Embeddings;
using Local_RAGPoc_Demo1.RAGPoc.Core.Generation;
using Local_RAGPoc_Demo1.RAGPoc.Core.Retrieval;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddHttpClient<IEmbeddingService, OllamaEmbeddingService>(client =>
{
    client.BaseAddress = new Uri("http://localhost:11434");
});
builder.Services.AddSingleton<IVectorStore, InMemoryVectorStore>();
builder.Services.AddHttpClient<IChatCompletionService, OllamaChatCompletionService>(client =>
{
    client.BaseAddress = new Uri("http://localhost:11434");
});
builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseAuthorization();

app.MapControllers();

app.Run();
