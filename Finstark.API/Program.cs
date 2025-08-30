
using Finstark.API.Data;
using Finstark.API.Interface.Comment_Interface;
using Finstark.API.Interface.Stock_Interface;
using Finstark.API.Respository;
using Microsoft.EntityFrameworkCore;

namespace Finstark.API
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);
            var connected = builder.Configuration.GetConnectionString("DbConnect");

            builder.Services.AddDbContext<ApplicationDbContext>(options => options.UseSqlServer(connected));
            builder.Services.AddScoped<ICommentRepository, CommentRepository>();
            builder.Services.AddScoped<IStockRepository, StockRepository>();
            // Add services to the container.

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

            app.UseHttpsRedirection();

            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }
    }
}
