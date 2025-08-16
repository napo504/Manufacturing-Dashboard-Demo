var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Add CORS for demo purposes
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors();
app.UseAuthorization();
app.MapControllers();

Console.WriteLine(" ACME Manufacturing Demo API");
Console.WriteLine(" Company: ACME Corporation");
Console.WriteLine("  Process: PLT (Plastic Line Technology)");
Console.WriteLine(" Location: Factory-1, USA");
Console.WriteLine(" Swagger: http://localhost:5000/swagger");
Console.WriteLine(" Dashboard: http://localhost:5000/api/manufacturing/dashboard");

app.Run();
