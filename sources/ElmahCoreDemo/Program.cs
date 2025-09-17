using ElmahCore.Mvc;
using ElmahCore.Sql;

namespace DustInTheWind.ElmahCoreDemo;

public static class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        // Add services to the container.
        builder.Services.AddControllers();

        // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
        builder.Services.AddEndpointsApiExplorer();
        builder.Services.AddSwaggerGen();

        builder.Services.AddElmah<SqlErrorLog>(options =>
        {
            options.ConnectionString = "Data Source=localhost; Initial Catalog=ElmahDemo; Integrated Security=true; TrustServerCertificate=True";
        });

        var app = builder.Build();

        // Configure the HTTP request pipeline.
        if (app.Environment.IsDevelopment())
        {
            app.UseSwagger();
            app.UseSwaggerUI();
        }

        app.UseHttpsRedirection();

        app.UseAuthorization();

        app.UseElmah();

        app.MapControllers();

        app.Run();
    }
}
