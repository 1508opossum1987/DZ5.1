namespace DZ5._1
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.Services.AddControllersWithViews();

            var app = builder.Build();

            app.MapControllerRoute("Pattern", "{controller=Home}/{action=Index}/{id?}");

            //app.MapGet("/", () => "Hello World!");

            app.Run();
        }
    }
}
