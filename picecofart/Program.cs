using Microsoft.EntityFrameworkCore;
using picecofart.Data;
using picecofart.RAEPO.category;
using picecofart.RAEPO.customer;
using picecofart.RAEPO.picecofart;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var connectionString = builder.Configuration.GetConnectionString("connection");
builder.Services.AddDbContext<AppDbContext>(x => x.UseSqlServer(connectionString));


builder.Services.AddScoped<IRepocustomer,Repocustomer>();
builder.Services.AddScoped<IRepopicecofart, Repopiceceofart>();
builder.Services.AddScoped<IRepocategory, Repocategory>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
