
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Store.G02.Domain.Contracts;
using Store.G02.persistence;
using Store.G02.persistence.Data.Contexts;
using Store.G02.Services;
using Store.G02.Services.Abstractions;
using Store.G02.Services.Mapping.Products;
using Store.G02.Shared.ErrorModels;
using Store.G02.Web.Middlewares;
using System.Threading.Tasks;
using Store.G02.Web.Extensions;

namespace Store.G02.Web
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle

            builder.Services.registerallservices(builder.Configuration);


            var app = builder.Build();

            await app.configmiddleware();
            app.Run();
        }
    }
}
