var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.MapGet("/oauth/callback", async (HttpContext ctx) =>
{
    var code = ctx.Request.Query["code"].ToString();
    var state = ctx.Request.Query["state"].ToString();
    if (string.IsNullOrEmpty(code)) return Results.BadRequest("Missing code");

    using var http = new HttpClient();
    var form = new FormUrlEncodedContent(new Dictionary<string, string>
    {
        ["grant_type"] = "authorization_code",
        ["code"] = code,
        ["client_id"] = builder.Configuration["Adobe:ClientId"]!,
        ["client_secret"] = builder.Configuration["Adobe:ClientSecret"]!,
        ["redirect_uri"] = builder.Configuration["Adobe:RedirectUri"]!
    });

    var resp = await http.PostAsync("https://api.sg1.adobesign.com/oauth/v2/token", form);
    var body = await resp.Content.ReadAsStringAsync();
    return Results.Text($"Token response:\n{body}", "text/plain");
});

app.Run();
