
using Interface;
using Library.Data;
using Microsoft.EntityFrameworkCore;
using Repo;

namespace YatApp
{
    public class Program
    {
        public static void Main(string[] args)
        {
            // Legacy DateTime handling: models use plain DateTime without Kind
            // discipline, so map to 'timestamp without time zone' instead of
            // requiring UTC everywhere.
            AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true);

            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            var con = builder.Configuration.GetConnectionString("con");
            builder.Services.AddDbContext<BookishAppDbContext>(options =>
                options.UseNpgsql(con, npgsql => npgsql.EnableRetryOnFailure()));
            builder.Services.AddTransient<IUnitofWork, UnitOfWork>();

            builder.Services.AddControllers()
                .AddJsonOptions(options =>
                {
                    // Entities have navigation properties (Member.Role, Book.Author, ...);
                    // ignore cycles instead of throwing when EF fix-up links them both ways.
                    options.JsonSerializerOptions.ReferenceHandler =
                        System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles;
                });
            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            var app = builder.Build();

            // Apply pending migrations (creates + seeds the schema on first run,
            // e.g. a fresh Railway Postgres instance).
            using (var scope = app.Services.CreateScope())
            {
                var db = scope.ServiceProvider.GetRequiredService<BookishAppDbContext>();
                db.Database.Migrate();
            }

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseAuthorization();

            app.MapControllers();

            app.Run();
        }
    }
}
