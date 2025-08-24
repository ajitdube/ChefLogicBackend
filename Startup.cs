using ChefLogic.Data.DataManager;
using ChefLogic.Data.DataManager.Admin.Login;
using ChefLogic.Data.DataManager.Admin.User;
using ChefLogicEntity.Model;
using ChefLogic.HubConfig;
using ChefLogicDal.Data.DataManager;

using ChefLogicDal.Data.Email;
using ChefLogicModelData.Enum;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using System;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;

namespace ChefLogic
{
    public class Startup
    {
        public Startup(IConfiguration configuration)
        {
            Configuration = configuration;
        }

        public IConfiguration Configuration { get; }
        public static string ConnectionString { get; private set; }

        // This method gets called by the runtime. Use this method to add services to the container.
        public void ConfigureServices(IServiceCollection services)
        {
            services.AddMvc().AddJsonOptions(options =>
            {
                options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
            });
            services.AddMvc(options => options.EnableEndpointRouting = false)
            .AddJsonOptions(options =>
            {
                options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
            });
            #region  AddScopedCode
            services.AddScoped<ILoginManager, LoginManager>();
          
            services.AddScoped<IBaseModel, BaseModel>();
            services.AddScoped<IUserManager, UserManager>();
            services.AddScoped<IRoleManager, RoleManager>();
            services.AddScoped<IAreaManager, AreaManager>();
            services.AddScoped<IBranchManager, BranchManager>();
            services.AddScoped<ITableManager, TableManager>();
            services.AddScoped<IItemCategoryManager, ItemCategoryManager>();
            services.AddScoped<ICurrencyManager, CurrencyManager>();
            services.AddScoped<IItemModifierManager, ItemModifierManager>();
            services.AddScoped<IRestaurantManager, RestaurantManager>();
            services.AddScoped<IChargeManager, ChargeManager>();
            services.AddScoped<ICustomerManager, CustomerManager>();
            services.AddScoped<IMenuManager, MenuManager>();
			services.AddScoped<IMenuItemManager, MenuItemManager>();
			services.AddScoped<ITaxManager, TaxManager>();
            services.AddScoped<IModifierGroupManager, ModifierGroupManager>();
            
            services.AddSingleton<IHttpContextAccessor, HttpContextAccessor>();
            services.AddSingleton<IHttpLogResponseModel, HttpLogResponseModel>();
   
            #endregion

            services.AddCors(o => o.AddPolicy("CorsPolicy", builder =>
            {
                builder
                    .AllowAnyMethod()
                    .AllowAnyHeader()
                    .AllowAnyOrigin()
                    .AllowCredentials()
                    .WithOrigins("http://localhost:4200");

            }));

            services.Configure<CookiePolicyOptions>(options =>
            {  // This lambda determines whether user consent for non-essential cookies is needed for a given request.
                options.CheckConsentNeeded = context => true;
                options.MinimumSameSitePolicy = SameSiteMode.None;
            });



            ConnectionString = Configuration["ConnectionStrings:DefaultConnection"];
           // services.AddDbContext<ChefLogicContext>(options =>
             //options.UseSqlServer(ConnectionString, sqlServerOptions =>
             //{
             //    // Enable retries on failure
             //    sqlServerOptions.EnableRetryOnFailure();
             //}));
            services.AddDbContext<ChefLogicContext>(options =>
   options.UseSqlServer(ConnectionString),
   ServiceLifetime.Transient);

             


         

            var emailConfig = Configuration.GetSection("EmailConfiguration").Get<EmailConfiguration>();
            services.AddSingleton(emailConfig);
            services.AddScoped<IEmailSender, EmailSender>();
            services.AddScoped<IEmailConfiguration, EmailConfiguration>();
            
            

            services.Configure<FormOptions>(o =>
            {
                o.ValueLengthLimit = int.MaxValue;
                o.MultipartBodyLengthLimit = int.MaxValue;
                o.MemoryBufferThreshold = int.MaxValue;
            });

           // services.AddMvc().SetCompatibilityVersion(CompatibilityVersion.Version_3_0);

            services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
                .AddJwtBearer(options =>
                {
                    options.RequireHttpsMetadata = false;
                    options.SaveToken = true;
                    options.TokenValidationParameters = new TokenValidationParameters
                    {
                        ValidateIssuerSigningKey = true,
                        IssuerSigningKey = new SymmetricSecurityKey(
            Encoding.ASCII.GetBytes(Configuration["Jwt:Key"])
        ),
                        ValidateIssuer = false,
                        ValidateAudience = false,

                        // important!
                        ClockSkew = TimeSpan.FromMinutes(5) // allow small server-client time drift
                    };

                });

            services.AddSession(options =>
            {
                options.IdleTimeout = TimeSpan.FromMinutes(30);// here you can mention the timings
            });

            services.AddHttpContextAccessor();


            #region Swagger

            services.AddSwaggerGen(swagger =>
            {
                swagger.ResolveConflictingActions(apiDescriptions => apiDescriptions.First());
                swagger.IgnoreObsoleteActions();
                swagger.IgnoreObsoleteProperties();
                swagger.CustomSchemaIds(type => type.FullName);
                //This is to generate the Default UI of Swagger Documentation  
                swagger.SwaggerDoc("v1", new OpenApiInfo
                {
                    Version = "ChefLogic v1",
                    Title = "JWT Token Authentication API",
                    Description = "ASP.NET Core 3.1 Web API"
                });
                // To Enable authorization using Swagger (JWT)  
                swagger.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme()
                {
                    Name = "Authorization",
                    Type = SecuritySchemeType.ApiKey,
                    Scheme = "Bearer",
                    BearerFormat = "JWT",
                    In = ParameterLocation.Header,
                    Description = "Bearer eyJhbGciOiJodHRwOi8vd3d3LnczLm9yZy8yMDAxLzA0L3htbGRzaWctbW9yZSNobWFjLXNoYTI1NiIsInR5cCI6IkpXVCJ9.eyJQYXJ0bmVySWQiOiIzZmE4NWY2NC01NzE3LTQ1NjItYjNmYy0yYzk2M2Y2NmFmYTYiLCJzZWNyZXRLZXkiOiIxMjM0Iiwic2FsdEtleSI6IjQ1NiIsImVuY3J5cHRkZWNyeXB0S2V5IjoiYWJjZCIsIlJPTEUiOiJBRE1JTiIsIm5iZiI6MTYxMzIwMzM3MSwiZXhwIjoxNjE0OTMxMzcxLCJpc3MiOiJodHRwOi8vbG9jYWxob3N0OjUwMDAvIiwiYXVkIjoiaHR0cDovL2xvY2FsaG9zdDo1MDAwLyJ9.nVxtSYO3Erncu-1bZUPIBzYPl9i0THToWS414WYGWCw",
                });
                swagger.AddSecurityRequirement(new OpenApiSecurityRequirement
                {
                    {
                          new OpenApiSecurityScheme
                            {
                                Reference = new OpenApiReference
                                {
                                    Type = ReferenceType.SecurityScheme,
                                    Id = "Bearer"
                                }
                            },
                            new string[] {}

                    }
                });
            });
            #endregion


            //services.AddSignalR();
            //1Tutorial
            services.AddSignalR(options =>
            {
                options.EnableDetailedErrors = true;
            });

            //1Tutorial
            services.AddControllers();
        }


        // This method gets called by the runtime. Use this method to configure the HTTP request pipeline.
        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {
            var builder = new ConfigurationBuilder()
                   .SetBasePath(env.ContentRootPath)
                   .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                   .AddJsonFile($"appsettings.{env.EnvironmentName}.json", optional: true);

            app.UseSwagger();
            app.UseSwaggerUI(c => c.SwaggerEndpoint("/swagger/v1/swagger.json", "ChefLogic v1"));

            //app.UseMiddleware<GlobalException>();
            app.UseMiddleware<MiddleWare>();
            // Code Start by Mohit for JWT
            app.UseAuthentication();

            // Code End by Mohit for JWT
            app.UseHttpsRedirection();
            app.UseStaticFiles();
            app.UseRouting();

            app.UseCors("CorsPolicy");
            app.UseSession();
            app.UseEndpoints(endpoints =>
            {
                endpoints.MapHub<MyHub>("/toastr");
            });


            app.UseMvc();
            app.UseStaticFiles();
            app.UseMvc(routes =>
            {
                routes.MapRoute(
                    name: "default",
                    template: "{controller}/{action}");

            });
            app.UseEndpoints(endpoints =>
            {
                endpoints.MapControllerRoute(
                    name: "default",
                    pattern: "{controller=Home}/{action=Index}/{id?}");
            });
        }
    }
}
