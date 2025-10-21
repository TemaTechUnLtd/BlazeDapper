using BlazeDapper.DAL;
using NuBlazeDapper.API.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// CORS configuration for Vue frontend
builder.Services.AddCors(options =>
{
    options.AddPolicy("VueApp", policy =>
    {
        policy.WithOrigins("http://localhost:5173", "http://localhost:3000") // Vite default and alternative
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

// Register existing DAL services
builder.Services.AddSingleton<TheDataContext>();
builder.Services.AddSingleton<ITheRepository, TheRepository>();

// Register new API services
builder.Services.AddScoped<EntityMetadataService>();

var app = builder.Build();

// Configure the HTTP request pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseCors("VueApp");

app.UseAuthorization();

app.MapControllers();

app.Run();
