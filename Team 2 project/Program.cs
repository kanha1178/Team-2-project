namespace Team_2_project
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.Services.AddControllersWithViews();

            var app = builder.Build();

            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                app.UseHsts();
            }

            app.UseHttpsRedirection();

            // Serve static files (CSS, JS, images) from wwwroot
            app.UseStaticFiles();

            app.UseRouting();

            app.UseAuthorization();

            // ===== System / Admin Module Routes =====
           app.MapControllerRoute(
                name: "default",
                pattern: "{controller=HomeSystem}/{action=Index}/{id?}"
            );

            // Optionally, fallback route
            app.MapControllerRoute(
                name: "fallback",
                pattern: "{controller=Home}/{action=Index}/{id?}");

            app.Run();
        }
    }
}
