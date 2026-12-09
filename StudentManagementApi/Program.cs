using StudentManagementApi.Repositories;
using StudentManagementApi.Services;

var builder = WebApplication.CreateBuilder(args);


// Add services to the container.


//builder.Services.AddControllers();

builder.Services.AddControllers();



builder.Services.AddScoped<IStudentRepository, StudentRepository>();

builder.Services.AddScoped<IStudentService, StudentService>();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi




builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddOpenApi();


var app = builder.Build();


app.UseSwagger();

app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/openapi/v1.json", "My API V1");
});


app.Use((HttpContext context, RequestDelegate next) => 
{
    var user = context.User;

    var herderss = context.Request.Headers;
    var isauthenticated = user.Identity.IsAuthenticated;


    return next(context);
});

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