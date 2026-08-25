using Services;

namespace APICLIENTE;
public class Startup
{
    public void ConfigureServices(IServiceCollection services)
    {
        services.AddControllers(); // Registra los controladores
        services.AddScoped<ExcelService>(); // Registra el servicio ExcelService
    }

    public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
    {
        if (env.IsDevelopment())
        {
            app.UseDeveloperExceptionPage();
        }
        else
        {
            app.UseExceptionHandler("/Home/Error");
            app.UseHsts();
        }

        app.UseHttpsRedirection();
        app.UseRouting();
        app.UseAuthorization();

        app.UseEndpoints(endpoints =>
        {
            endpoints.MapControllers(); // Mapea los controladores
        });
    }
}