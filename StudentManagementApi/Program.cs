using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using StudentManagementApi.Interfaces;
using StudentManagementApi.Middleware;
using StudentManagementApi.Repositories;
using StudentManagementApi.Services;

var builder = WebApplication.CreateBuilder(args);


// Add services to the container.


//builder.Services.AddControllers();


//builder.Services.AddAuthentication().AddCookie();

builder.Services.AddControllers();

//builder.Services.AddAuthorization();


builder.Services.AddAuthentication(
    CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.Cookie.Name = ".AspNetCore.Cookies";
        options.Cookie.HttpOnly = true;
        options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
        options.ExpireTimeSpan = TimeSpan.FromMinutes(30);
        options.SlidingExpiration = true;
    });

// Require authentication for all endpoints by default
builder.Services.AddAuthorization(options =>
{
    options.FallbackPolicy = new AuthorizationPolicyBuilder()
        .RequireAuthenticatedUser()
        .Build();
});


builder.Services.AddScoped<IAuthenticationCookieService, AuthenticationCookieService>();
builder.Services.AddScoped<IStudentRepository, StudentRepository>();
builder.Services.AddScoped<IAuthRepository, AuthRepository>();
builder.Services.AddScoped<IAuthService, AuthService>();


builder.Services.AddScoped<IStudentService, StudentService>();

// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi






builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddOpenApi();


var app = builder.Build();

app.UseHttpsRedirection();

app.UseSwagger();

app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/openapi/v1.json", "My API V1");
});


app.UseAuthentication();

//app.UseWhen(
//    (context) => context.User.Identity?.IsAuthenticated != true,
//    app => {
//        app.UseMiddleware<CustomAutenticationMiddleware>();
//    });

//small middleware condition
//app.Use((HttpContext context, RequestDelegate next) => 
//{
//    var user = context.User;

//    var herderss = context.Request.Headers;
//    var isauthenticated = user.Identity.IsAuthenticated;


//    return next(context);
//});

app.MapOpenApi();



//app.UseSwaggerUI();

//app.UseSwaggerUI(c =>
//{
//    c.SwaggerEndpoint("./v1/swagger.json", "StudentManagementApi v1");
//});

//app.UseSwaggerUI(options =>
//{
//    options.SwaggerEndpoint(
//        "/swagger/v1/swagger.json",
//        "StudentManagementApi v1"
//    );
//});

//app.Logger.LogInformation("app started");

//app.Logger.LogCritical("critical msg ");

//app.Logger.LogDebug("debug msg");

//app.Logger.LogError("error msg");

//app.Logger.LogWarning("warning msg");

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();


//app.Use((HttpContext context, RequestDelegate next) =>

//{
//    if (context.Request.Headers["username"] == "mahendra")
//    {
//        //return context.Response.WriteAsync("unauthorised user");
//        return next(context);
//    }
//    else
//    {
//         context.Response.StatusCode = 401;
//        return context.Response.WriteAsync("unauthorised user");
//    }
//});

//app.Use((HttpContext context, RequestDelegate next) =>

//{
//    if (context.Request.Headers["password"] == "Mahendra123!")
//    {
//        //return context.Response.WriteAsync("unauthorised user");
//        return next(context);
//    }
//    else
//    {
//        context.Response.StatusCode = 401;
//        return context.Response.WriteAsync("unauthorised user");
//    }
//});

//app.UseMiddleware((HttpContext context, RequestDelegate next) =>

//{
//    if (context.Request.Headers["username"] == "mahendra")
//    {
//        return context(next);
//    }
//    else
//    {
//        return HttpResponse.ok(401);
//    }
//});


// Configure the HTTP request pipeline.
//if (app.Environment.IsDevelopment())
//{
//    app.MapOpenApi();

//https://localhost:7083/swagger/index.html
//}