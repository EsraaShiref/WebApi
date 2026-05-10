using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using WebApi.Configuration;
using WebApi.Context;
using WebApi.DTOs;
using WebApi.Middleware;
using WebApi.Models;
using WebApi.Repositry;

namespace WebApi
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // ===================== DB Context =====================
            builder.Services.AddDbContext<ApiContext>(options =>
            {
                options.UseSqlServer(
                    builder.Configuration.GetConnectionString("DefaultConnection"),
                    sqlOptions => sqlOptions.EnableRetryOnFailure(
                        maxRetryCount: 5,
                        maxRetryDelay: TimeSpan.FromSeconds(10),
                        errorNumbersToAdd: null
                    )
                );
            });

            // ===================== Controllers =====================
            builder.Services.AddControllers(options =>
            {
                options.Filters.Add<Filters.HandelExpAttribute>();
            });

            // ===================== Repositories =====================
            builder.Services.AddScoped<Repositry.IRepositry<Models.Student>, Repositry.StudentRepositry>();
            builder.Services.AddScoped<IRepositry<DepartmentWithEmpsDTO>, Repositry.DepartmentDtoRepo>();

            // ===================== Identity =====================
            builder.Services.AddIdentity<ApplicationUser, IdentityRole>(op =>
            {
                op.Password.RequireDigit = false;
                op.Password.RequireLowercase = false;
                op.Password.RequireNonAlphanumeric = false;
                op.Password.RequireUppercase = false;
                op.Password.RequiredLength = 4;
                op.Password.RequiredUniqueChars = 0;
            })
            .AddEntityFrameworkStores<ApiContext>()
            .AddDefaultTokenProviders();

            // ===================== JWT Authentication =====================
            builder.Services.AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultScheme = JwtBearerDefaults.AuthenticationScheme;
            })
            .AddJwtBearer(options =>
            {
                options.SaveToken = true;
                options.RequireHttpsMetadata = false;

                options.TokenValidationParameters = new TokenValidationParameters()
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidAudience = builder.Configuration["JWT:ValidAudience"],
                    ValidIssuer = builder.Configuration["JWT:ValidIssuer"],
                    IssuerSigningKey = new SymmetricSecurityKey(
                        Encoding.UTF8.GetBytes(builder.Configuration["JWT:Secret"]!)
                    )
                };
            });

            // ===================== CORS =====================
            builder.Services.AddCors(options =>
                options.AddPolicy("AllowAll", policy =>
                {
                    policy.AllowAnyOrigin()
                          .AllowAnyMethod()
                          .AllowAnyHeader();
                }));

            // ===================== Swagger =====================
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            // ===================== Mapster =====================
            MapsterConf.Register();

            var app = builder.Build();

            // ===================== Pipeline =====================

            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHandelExpection();

            app.Use(async (context, next) =>
            {
                if (context.Request.Path == "/error")
                {
                    throw new Exception("This is a test exception.");
                }
                await next();
            });

            app.UseCors("AllowAll");

            // app.UseHttpsRedirection(); // optional (keep disabled if HTTPS issues exist)

            app.UseAuthentication();
            app.UseAuthorization();

            app.MapControllers();
            using (var scope = app.Services.CreateScope())
            {
                var db = scope.ServiceProvider.GetRequiredService<ApiContext>();
                db.Database.Migrate();
            }
            app.Run();
        }
    }
}