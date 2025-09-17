using dotnet_smk_telkom_2025.Infrastructure.Databases;
using dotnet_smk_telkom_2025.Services;
using dotnet_smk_telkom_2025.Repositories;
using dotnet_smk_telkom_2025.Infrastructure.Middlewares;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddSingleton<InMemoryDbContext>();
builder.Services.AddDbContext<SQLServerDBContext>(options =>
{
    options.UseSqlServer(builder.Configuration["DB:SQLServer:ConnectionString"]);
});

builder.Services.AddHttpContextAccessor(); // -> So controllers and utils can access HttpContext


/* ------------------------------ Repositories ------------------------------ */
builder.Services.AddScoped<AuthorStoreRepository>();
builder.Services.AddScoped<BookStoreRepository>();
builder.Services.AddScoped<CustomerStoreRepository>();
builder.Services.AddScoped<AuthorQueryRepository>();
builder.Services.AddScoped<BookQueryRepository>();
builder.Services.AddScoped<CustomerQueryRepository>();

/* -------------------------------- Services -------------------------------- */
builder.Services.AddScoped<AuthService>();
builder.Services.AddScoped<BookService>();
builder.Services.AddScoped<CustomerService>();
builder.Services.AddScoped<AuthorService>();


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

app.UseMiddleware<ExceptionHandler>();
app.UseMiddleware<AuthorizationMiddleware>();

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
