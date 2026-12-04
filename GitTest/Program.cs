var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapGet("/", () => ServePage());
app.MapGet("/hellow.html", () => ServePage());
app.Run();

static IResult ServePage()
{
    var published = Path.Combine(AppContext.BaseDirectory, "hellow.html");
    if (File.Exists(published))
    {
        return Results.File(published, "text/html; charset=utf-8");
    }

    var repoCopy = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "hellow.html"));
    if (File.Exists(repoCopy))
    {
        return Results.File(repoCopy, "text/html; charset=utf-8");
    }

    return Results.NotFound("hellow.html was not found.");
}
