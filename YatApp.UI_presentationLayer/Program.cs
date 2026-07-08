using ApiConsume;
using YatApp.UI_PresentaionLayer.ApiConsume;

namespace YatApp.UI_presentationLayer
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddControllersWithViews();

            // Session state (login stores MemberId / Username / RoleId here)
            builder.Services.AddDistributedMemoryCache();
            builder.Services.AddSession(options =>
            {
                options.IdleTimeout = TimeSpan.FromMinutes(30);
                options.Cookie.HttpOnly = true;
                options.Cookie.IsEssential = true;
            });

            // The UI is a pure API consumer: all data access goes through IApiCall.
            // Typed HttpClient (avoids socket exhaustion from new HttpClient() per request).
            builder.Services.AddHttpClient<IApiCall, ApiCall>((sp, client) =>
            {
                var baseUrl = builder.Configuration.GetSection("api")["baseUrl"]
                    ?? throw new InvalidOperationException("Missing configuration: api:baseUrl");
                client.BaseAddress = new Uri(baseUrl);
            });

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                app.UseHsts();
            }

            app.UseStaticFiles();

            app.UseRouting();

            app.UseSession();

            app.UseAuthorization();

            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}");

            app.Run();
        }
    }
}
