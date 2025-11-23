using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using Store.G02.Domain.Contracts;
using Store.G02.Domain.Entities.Identity;
using Store.G02.persistence;
using Store.G02.persistence.Identity.Contexts;
using Store.G02.Services;
using Store.G02.Shared;
using Store.G02.Shared.ErrorModels;
using Store.G02.Web.Middlewares;
using System.Text;
namespace Store.G02.Web.Extensions
{
    public static class Extensions
    {
        public static IServiceCollection registerallservices(this IServiceCollection services, IConfiguration Configuration)
        {

            services.builtinservices();
            services.swaggerservices();
            services.addidentityservices();

            services.Addinfrastructureservices(Configuration);  // refactoring
            services.addapplicationservice(Configuration);  // refactoring
            services.Configure<JwtOptions>(Configuration.GetSection("JwtOptions"));
            services.AddCors(opt =>
            {
                opt.AddPolicy("AllowAll", policy =>
                {
                    policy.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod();

                });
            });

            var jwtoptions = Configuration.GetSection("JwtOptions").Get<JwtOptions>();

            services.AddAuthentication(opt =>
            {
                opt.DefaultAuthenticateScheme = "Bearer";
                opt.DefaultChallengeScheme = "Bearer";
            }).AddJwtBearer(opt =>
            {
                opt.TokenValidationParameters = new TokenValidationParameters()
                {
                    ValidateIssuer = true,
                    ValidIssuer = jwtoptions.issuer,
                    ValidateAudience = true,
                    ValidAudience = jwtoptions.audience,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtoptions.SecurityKey))
                };
            });

            services.Configure<ApiBehaviorOptions>
                (config =>
                {
                    config.InvalidModelStateResponseFactory = (actionContext) =>
                    {
                        var errors = actionContext.ModelState.Where(m => m.Value.Errors.Any())
                                                .Select(m => new ValidationError()
                                                {
                                                    Field = m.Key,
                                                    Errors = m.Value.Errors.Select(errors => errors.ErrorMessage)
                                                });
                        var response = new ValidationErrorResponse()
                        {
                            Errors = errors
                        };
                        return new BadRequestObjectResult(response);
                    };
                });

            return services;    

        }
        private static IServiceCollection builtinservices(this IServiceCollection services)
        {
            services.AddControllers();           
            return services;    
        }
        private static IServiceCollection swaggerservices(this IServiceCollection services)
        {
            services.AddEndpointsApiExplorer();
            services.AddSwaggerGen();
            return services;    

        }
        private static IServiceCollection addidentityservices(this IServiceCollection services)
        {
            services.AddIdentityCore<AppUser>
                (options =>
                {
                    options.User.RequireUniqueEmail = true;

                }).AddRoles<IdentityRole>()
                  .AddEntityFrameworkStores<IdentityStoreDbContext>();
            return services;    

        }
        public static async Task<WebApplication> configmiddleware(this WebApplication app)
        {
            await app.initializedatabase();
            app.useglobalerrorhandling();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseCors("AllowAll");
            app.UseStaticFiles();
            app.UseHttpsRedirection();
            app.UseAuthentication();
            app.UseAuthorization();
            app.MapControllers();
            return app;
        }
        public static async Task<WebApplication> initializedatabase(this WebApplication app)
        {
            using var scope = app.Services.CreateScope();
            var dbinitializer = scope.ServiceProvider.GetRequiredService<IDinitializer>();
            await dbinitializer.InitializeAsync();
            await dbinitializer.InitializeIdentityAsync();
            
            return app;
        }
        private static WebApplication useglobalerrorhandling(this WebApplication app)
        {
            app.UseMiddleware<GlobalErrorHandlingMiddleware>();
            return app;
        }
    }
}
