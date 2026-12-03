using DSWI_T2_HURTADO_LUIS.Data;

using DSWI_T2_HURTADO_LUIS.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllersWithViews();
builder.Services.AddDbContext<AcademicaContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("Academica")));
builder.Services.AddScoped<IMatriculaService, MatriculaService>();
builder.Services.AddScoped<ICursoService, CursoService>();
var app = builder.Build();
app.UseStaticFiles();
app.MapControllers();
app.MapControllerRoute("default", "{controller=Matricula}/{action=Index}/{id?}");
app.Run();
