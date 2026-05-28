using WebApp.MiddleComponents;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddTransient<MyCustomMiddleware>();
builder.Services.AddTransient<MyCustomExceptionHandler>();

var app = builder.Build();

app.UseMiddleware<MyCustomExceptionHandler>();

app.Use(async (HttpContext context, RequestDelegate next) =>
{
    await context.Response.WriteAsync("Middleware #1: Before calling next\r\n");

    await next(context);

    await context.Response.WriteAsync("Middleware #1: After calling next\r\n");
});

//app.Use(async (HttpContext context, RequestDelegate next) =>
//{
//    await context.Response.WriteAsync("Middleware #2: Before calling next\r\n");

//    // if we want to create middleware #2 terminal middleware, we just need to comment out next function - request delegate (short-curcuit middleeare
//    await next(context);

//    await context.Response.WriteAsync("Middleware #2: After calling next\r\n");
//});

// always creates terminal middleware
//app.Run(async (context) =>
//{
//    await context.Response.WriteAsync("Middleware #2: Processed\r\n");
//});

// 

app.UseMiddleware<MyCustomMiddleware>();

// app.MapWhen((context) => {

// continue from the calling middleware - rejoinable branch
app.UseWhen((context) => {
    return context.Request.Path.StartsWithSegments("/employees") &&  context.Request.Query.ContainsKey("id");
}, 
(appBuilder) =>
{ 
    appBuilder.Use(async (HttpContext context, RequestDelegate next) =>
    {
        await context.Response.WriteAsync("Middleware #5: Before calling next\r\n");

        await next(context);

        await context.Response.WriteAsync("Middleware #5: After calling next\r\n");
    });

    appBuilder.Use(async (HttpContext context, RequestDelegate next) =>
    {
        await context.Response.WriteAsync("Middleware #6: Before calling next\r\n");

        await next(context);

        await context.Response.WriteAsync("Middleware #6: After calling next\r\n");
    });
});


app.Use(async (context, next) =>
{
    throw new ApplicationException("Exception for testing.");

    await context.Response.WriteAsync("Middleware #2: Before calling next\r\n");

    await next();

    await context.Response.WriteAsync("Middleware #2: After calling next\r\n");
});


app.Use(async (HttpContext context, RequestDelegate next) =>
{
    await context.Response.WriteAsync("Middleware #3: Before calling next\r\n");

    await next(context);

    await context.Response.WriteAsync("Middleware #3: After calling next\r\n");

});

app.Run();
