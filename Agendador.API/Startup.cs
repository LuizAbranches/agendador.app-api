using Agendador.Repository.Repositories;
using Agendador.Services.Services;
using Agendador.Shared.Interfaces.Repositorys;
using Agendador.Shared.Interfaces.Services;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.OpenApi.Models;
using MySql.Data.MySqlClient;
using System;
using System.Data;
using System.IO;
using System.Reflection;

namespace Agendador
{
    public class Startup
    {
        public Startup(IConfiguration configuration, IWebHostEnvironment env)
        {
            Configuration = configuration;
            Environment = env;
        }

        public IConfiguration Configuration { get; }
        public IWebHostEnvironment Environment { get; }

        public void ConfigureServices(IServiceCollection services)
        {
            services.AddCors(options =>
            {
                options.AddPolicy("MyPolicys", builder =>
                {
                    builder
                        .WithOrigins(
                            "http://localhost:3000",
                            "https://www.abranches.net.br",
                            "https://abranches.net.br")
                        .AllowAnyHeader()
                        .AllowAnyMethod();
                });
            });

            services.AddControllers();

            var connStr = Configuration.GetConnectionString("Default")
             ?? Configuration["ConnectionStrings:Default"]; // fallback ao seu uso atual

            // Um connection por request:
            services.AddScoped<IDbConnection>(_ => new MySqlConnection(connStr));

            // Lifetimes ideais:
            services.AddScoped<IEstablishmentRepository, EstablishmentRepository>();
            services.AddScoped<IEstablishmentService, EstablishmentService>();

            services.AddScoped<IProfessionalRepository, ProfessionalRepository>();
            services.AddScoped<IProfessionalService, ProfessionalService>();

            services.AddScoped<IUserRepository, UserRepository>();
            services.AddScoped<IUserService, UserService>();

            services.AddScoped<IServiceRepository, ServiceRepository>();
            services.AddScoped<IServiceService, ServiceService>();

            services.AddScoped<IBookingAvailableRepository, BookingAvailableRepository>();
            services.AddScoped<IBookingAvailableService, BookingAvailableService>();

            services.AddSwaggerGen(c =>
            {
                //services.AddTransient<MySqlConnection>(_ => new MySqlConnection(Configuration["ConnectionStrings:Default"]));
                //services.AddControllers();
                //services.AddSingleton<IEstablishmentService, EstablishmentService>();
                //services.AddSingleton<IEstablishmentRepository, EstablishmentRepository>();

                c.SwaggerDoc("v1", new OpenApiInfo
                {
                    Title = "Agendador.app API",
                    Version = "v1.4",
                    Description = "Swagger/OpenAPI em ASP.NET Core 3.1"
                });

                // (Opcional) Comentários XML
                var xml = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
                var xmlPath = Path.Combine(AppContext.BaseDirectory, xml);
                if (File.Exists(xmlPath))
                    c.IncludeXmlComments(xmlPath, includeControllerXmlComments: true);

                // (Opcional) evita conflito de nomes de schema
                c.CustomSchemaIds(t => t.FullName);
            });
        }

        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {
            if (env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
            }

            // Em 3.1, pode expor Swagger sempre (UI e JSON)
            app.UseSwagger();
            app.UseSwaggerUI(c =>
            {
                c.SwaggerEndpoint("/swagger/v1/swagger.json", "Agendador.app API v1.4");
                c.RoutePrefix = "swagger"; // UI em /swagger
            });

            app.UseCors("MyPolicys");

            app.UseHttpsRedirection();

            app.UseRouting();

            app.UseAuthorization();

            app.UseEndpoints(endpoints =>
            {
                endpoints.MapControllers();
            });
        }
    }
}
