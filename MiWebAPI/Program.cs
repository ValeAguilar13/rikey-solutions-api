using MiWebAPI.Data;

internal class Program
{
    private static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        // =========================================================
        // 1. REGISTRO DE SERVICIOS (Todos van ANTES de builder.Build)
        // =========================================================
        builder.Services.AddControllers();
        builder.Services.AddEndpointsApiExplorer();
        builder.Services.AddSwaggerGen();

        // Registrar capa de datos
        builder.Services.AddSingleton<UsuarioData>();

        // Configuración de CORS
        builder.Services.AddCors(options =>
        {
            options.AddPolicy("PermitirFrontend", policy =>
            {
                policy.AllowAnyOrigin()
                      .AllowAnyHeader()
                      .AllowAnyMethod();
            });
        });

        // =========================================================
        // 2. CONSTRUIR LA APLICACIÓN (Se llama UNA sola vez)
        // =========================================================
        var app = builder.Build();

        // =========================================================
        // 3. MIDDLEWARES Y CONFIGURACIÓN (Todos usan 'app.')
        // =========================================================
        if (app.Environment.IsDevelopment())
        {
            app.UseSwagger();
            app.UseSwaggerUI();
        }

        // Configurar login.html como la página por defecto al abrir la web
        DefaultFilesOptions defaultFiles = new DefaultFilesOptions();
        defaultFiles.DefaultFileNames.Clear();
        defaultFiles.DefaultFileNames.Add("login.html");
        app.UseDefaultFiles(defaultFiles);

        app.UseStaticFiles();

        // Activar CORS (debe ir antes de Authorization y MapControllers)
        app.UseCors("PermitirFrontend");

        app.UseAuthorization();
        app.MapControllers();

        app.Run();
    }
}