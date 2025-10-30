using PanaderiaMVC.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// 🔧 Configurar conexión a la base de datos
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// 🔧 Activar sesiones
builder.Services.AddSession();

// 🔧 Agregar servicios MVC
builder.Services.AddControllersWithViews();

var app = builder.Build();

// 🔧 Configurar el pipeline HTTP
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

// 🔐 Activar sesiones
app.UseSession();

app.UseAuthorization();

// 🔄 Ruta inicial: Login
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Cuenta}/{action=Login}/{id?}");

// 👤 Insertar usuario de prueba si no existe
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

    if (!context.Usuarios.Any())
    {
        context.Usuarios.Add(new PanaderiaMVC.Models.Usuario
        {
            Email = "admin@panaderia.com",
            Password = "1234",
            Rol = "Admin"
        });
        context.SaveChanges();
    }
}

app.Run();