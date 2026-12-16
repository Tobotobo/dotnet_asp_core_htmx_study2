var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorPages();

var app = builder.Build();

app.MapStaticAssets();
app.MapRazorPages();

app.MapGet("/hello", () => Results.Content(
    $"""
    <div class="alert alert-success mb-0" role="alert">
        <i class="bi bi-dice-5 me-2"></i>
        Random number: {Random.Shared.Next(1, 101)}
    </div>
    """,
    "text/html"));

app.Run();