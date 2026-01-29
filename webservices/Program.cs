using Microsoft.EntityFrameworkCore;
using SoapCore;
using webservices.Business;
using webservices.Infra;
using webservices.Repositories;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();


builder.Services.AddSoapCore();
builder.Services.AddScoped<ITest, SoapService>();
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<IUser, UserDao>();

builder.Services.AddDbContext<ApplicationContext>(opt=>opt.UseSqlServer(
    builder.Configuration.GetConnectionString("mycon")
    ));
var app = builder.Build();


// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}
app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();


app.UseEndpoints(abc =>
{
    abc.UseSoapEndpoint<ITest>( "/calc.asmx", new SoapEncoderOptions(), SoapSerializer.XmlSerializer);
    abc.UseSoapEndpoint<IUserService>("/userservice.asmx", new SoapEncoderOptions(), SoapSerializer.XmlSerializer);
});
app.Run();
