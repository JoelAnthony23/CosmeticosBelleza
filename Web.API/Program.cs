using web.API;

const int ambiente = 1;
// 1 = Development
// 2 = Production

string nombreAmbiente = ambiente switch
{
    1 => "Development",
    2 => "Production",
    _ => throw new InvalidOperationException(
        "El ambiente debe ser 1 para Development o 2 para Production."
    )
};

Environment.SetEnvironmentVariable(
    "ASPNETCORE_ENVIRONMENT",
    nombreAmbiente
);

var builder = WebApplication.CreateBuilder(args);

Console.WriteLine(
    $"Ambiente actual: {builder.Environment.EnvironmentName}"
);

var startup = new Startup(
    builder.Configuration,
    builder.Environment
);

startup.ConfigureServices(builder.Services);

var app = builder.Build();

startup.Configure(app, app.Environment);

app.Run();