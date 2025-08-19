
using DomainLayer.Contract;
using DomainLayer.Model.IdentityModule;
using E_Commerce.Web.CustomMiddleWares;
using E_Commerce.Web.Extensions;
using E_Commerce.Web.Factories;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Persistence;
using Persistence.Identity;
using ServiceImplementation;
using ServiceImplementation.MappingProfiles;
using Swashbuckle.AspNetCore.SwaggerUI;
using System.Text.Json;
namespace E_Commerce.Web
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);


            #region Add services to the container.

            builder.Services.AddControllers();

            builder.Services.AddSwagerServices();

            builder.Services.AddInfrastructureService(builder.Configuration);

            builder.Services.AddApplicationService();
            builder.Services.AddJWTService(builder.Configuration);
            builder.Services.AddTransient<PictureUrlResolver>();
            builder.Services.AddWebApplicationService();
         
            #endregion
 
            var app = builder.Build();

            #region Data Seeding

            await app.SeedDataBaseAsync();

            #endregion

            #region  Configure the HTTP request pipeline.

            app.UseCustomExceptionMiddleware();


            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI(options =>
                {
                    options.ConfigObject = new ConfigObject()
                    {
                        DisplayRequestDuration = true,
                    };
                    options.EnableFilter();
                    options.JsonSerializerOptions = new JsonSerializerOptions()
                    {
                        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
                    };
                    options.DocExpansion(DocExpansion.None);
                    options.EnablePersistAuthorization();
                }
                );
            }

            app.UseHttpsRedirection();
            app.UseStaticFiles();
            app.UseAuthentication();
            app.UseAuthorization();
            app.UseAuthorization();


            app.MapControllers();
            #endregion

            app.Run();
        }
    }
}
