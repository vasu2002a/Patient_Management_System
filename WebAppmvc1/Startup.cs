namespace WebAppmvc1
{
    public class Startup
    {
        public void ConfigureServices(IServiceCollection services)
        {
            services.AddMvc();
           

        }
        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {
            app.UseRouting();
            app.UseStaticFiles();
           
            app.UseEndpoints(endpoints => endpoints.MapControllerRoute("default", "{Controller=Patients}/{action=CreatePatient}/{id?}"));
        




        }
    }
}
