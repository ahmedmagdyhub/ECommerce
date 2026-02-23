
using ECommerce.Presistance.Data.DataSeed;
using ECommerce.Presistance.Data.DBContexts;
using ECommerce.Presistance.IdentityData.DataSeed;
using ECommerce.Presistance.IdentityData.Dbcontext;
using ECommerce.Presistance.Repository;
using ECommercee.Domain.Contracts;
using ECommercee.Domain.Entity.IdentityModule;
using ECommercee.Service;
using ECommercee.Service.MappingProfiles;
using ECommercee.ServiceAbstraction;
using ECommerceWep.CustomMiddleWare;
using ECommerceWep.Extentions;
using ECommerceWep.Factory;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using StackExchange.Redis;
using System.Text;
using System.Threading.Tasks;

namespace ECommerceWep
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            builder.Services.AddControllers();
            builder.Services.AddControllers()
    .AddApplicationPart(typeof(ECommerce.Presentation.Controllers.ProductsController).Assembly);


            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();
            builder.Services.AddDbContext<StoreDbContext>(option =>
            {
                option.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
            });

            builder.Services.AddKeyedScoped<IDataInitializer, DataInitializer>("Default");
            builder.Services.AddKeyedScoped<IDataInitializer, IdentityDataInitializer>("Identity");

            builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
            //builder.Services.AddAutoMapper(x => x.AddProfile<ProductProfile>());
            //builder.Services.AddTransient<ProductPictureURLResolver>();
            builder.Services.AddAutoMapper(typeof(ServiceAssemblyRefrence).Assembly);
            builder.Services.AddSingleton<IConnectionMultiplexer>(s =>
            {
                return ConnectionMultiplexer.Connect(builder.Configuration.GetConnectionString("Redisconnection")!);
            });

            builder.Services.AddScoped<IProductService, ProductService>();
            builder .Services.AddScoped<IBasketRepository, BasketRepository>();
            builder .Services.AddScoped<IBasketService, BasketService>();   
            builder.Services.AddScoped<ICacheRepository, CacheRepository>();
            builder .Services.AddScoped<IcacheService,cacheService>();
            builder .Services .AddScoped <IPaymentService,PaymentService>();    
            builder.Services.Configure<ApiBehaviorOptions>(option =>
            {
                option.InvalidModelStateResponseFactory = ApiResponseFactory.GenerateApiValidateReponse;
            });
            builder.Services.AddDbContext<StoreIdentityDbContext>(options =>
            {
                options.UseSqlServer(builder.Configuration.GetConnectionString("Identityconnection"));
            });
            builder.Services.AddScoped<IAuthenticationService, AuthenticationService>();
            builder .Services .AddScoped<IOrderService, OrderService>();
            builder.Services.AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;

            }).AddJwtBearer(options =>
            {
                options.SaveToken = true;
                options.TokenValidationParameters = new Microsoft.IdentityModel.Tokens.TokenValidationParameters()
                {
                    ValidateAudience = true,
                    ValidateIssuer = true,
                    ValidateLifetime = true,
                    ValidIssuer = builder.Configuration["JwtOptions:Issure"],
                    ValidAudience = builder.Configuration["JwtOptions:Audience"],
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["JwtOptions:SecretKey"]))
                };
            });

            builder.Services.AddIdentityCore<ApplicationUser>().AddRoles<IdentityRole>().
                AddEntityFrameworkStores<StoreIdentityDbContext>();

            var app = builder.Build();
            #region DataSeed
          await  app.MigrationDataAsync();
            await app.MigrationIdentityDataAsync();
          await  app.SeedDataAsync();
            await app.SeedIdentityDataAsync();
            #endregion

            app.UseMiddleware<ExeptionHandlerMiddleWare>();
            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();

            app.UseAuthorization();
            app.UseStaticFiles();

            app.MapControllers();

            app.Run();
        }
    }
}
