using Scalar.AspNetCore;
using System.Runtime.CompilerServices;
using WebApplication4.Models;
using WebApplication4.Repositories;
using WebApplication4.Repository;
using WebApplication4.Services;
var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddTransient<PersonService>();
builder.Services.AddTransient<AppointmentService>();
builder.Services.AddTransient<LoginServices>();
builder.Services.AddTransient<Staff>();
builder.Services.AddTransient<StaffService>();
builder.Services.AddTransient<Patient>();
builder.Services.AddTransient<PatientService>();
builder.Services.AddTransient<Doctor>();
builder.Services.AddTransient<DoctorService>();
builder.Services.AddTransient<NurseService>();
builder.Services.AddTransient<RoomAssignmentRepository>();
builder.Services.AddTransient<RoomAssignmentService>();
builder.Services.AddTransient<VisitService>();
builder.Services.AddTransient<AdmissionRepository>(
   sp =>
   {
       var dbConfig = sp.GetRequiredService<DatabaseConfig>();
       return new AdmissionRepository(dbConfig);
   }
    );
builder.Services.AddTransient<PatientRepository>(
    sp =>
    {
        var dbConfig = sp.GetRequiredService<DatabaseConfig>();
        return new PatientRepository(dbConfig);
    }
    );
builder.Services.AddTransient<NurseRepository>(
    sp =>
    {
        var dbConfig = sp.GetRequiredService<DatabaseConfig>();
        return new NurseRepository(dbConfig);
    }
    );
builder.Services.AddTransient<DoctorRepository>(
    sp =>
    {
        var dbConfig = sp.GetRequiredService<DatabaseConfig>();
        return new DoctorRepository(dbConfig);
    }
    );
builder.Services.AddTransient<VisitRepository>(
    sp =>
    {
        var dbConfig = sp.GetRequiredService<DatabaseConfig>();
        return new VisitRepository(dbConfig);
    }
    );
builder.Services.AddSingleton<DatabaseConfig>(new DatabaseConfig
{
    ConnectionString = @"Data Source=MR-ANDROID\SQLEXPRESS;Database=HospitalDatabase;Integrated Security=True;Persist Security Info=False;Pooling=False;MultipleActiveResultSets=False;Encrypt=True;TrustServerCertificate=True;Command Timeout=30"
});
builder.Services.AddTransient<LoginRepository>(sp =>
{
    var dbConfig = sp.GetRequiredService<DatabaseConfig>();
    return new LoginRepository(dbConfig);
});
builder.Services.AddTransient<StaffRepository>(sp =>
{
    var dbConfig = sp.GetRequiredService<DatabaseConfig>();
    return new StaffRepository(dbConfig);
});
builder.Services.AddTransient<AppointmentRepository>(ap =>
{
    var dbConfig = ap.GetRequiredService<DatabaseConfig>();
    return new AppointmentRepository(dbConfig);
});
builder.Services.AddTransient<UserAccount>();
builder.Services.AddTransient<UserAccountService>();
builder.Services.AddTransient<AppointmentService>();


builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend",
        policy => policy
            .AllowAnyOrigin()
            .AllowAnyMethod()
            .AllowAnyHeader());
});



var app = builder.Build();


// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

//app.UseHttpsRedirection();
app.UseCors("AllowFrontend");

app.UseAuthorization();

app.MapControllers();

app.Run();
