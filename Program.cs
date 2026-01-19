var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorPages();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapRazorPages();

// Add the /browser endpoint
app.MapGet("/browser", (HttpRequest request) =>
{
    var userAgent = request.Headers.UserAgent.ToString();

    // Browser detection
    string browser = "Other";
    if (userAgent.Contains("Chrome") && !userAgent.Contains("Edg")) browser = "Chrome";
    else if (userAgent.Contains("Firefox")) browser = "Firefox";
    else if (userAgent.Contains("Safari") && !userAgent.Contains("Chrome")) browser = "Safari";
    else if (userAgent.Contains("Edg")) browser = "Edge";

    // Device detection
    string device = "Desktop";
    var mobilePatterns = new[] { "Mobile", "Android", "iPhone", "iPad", "iPod", "Windows Phone", "BlackBerry", "Opera Mini", "IEMobile", "Mobi" };
    var botPatterns = new[] { "bot", "crawl", "spider", "slurp", "facebookexternalhit", "twitterbot", "linkedinbot", "embedly", "pinterest", "whatsapp", "telegram", "discordbot", "skypeuripreviewer" };

    bool isMobile = mobilePatterns.Any(p => userAgent.Contains(p, StringComparison.OrdinalIgnoreCase));
    bool isBot = botPatterns.Any(p => userAgent.Contains(p, StringComparison.OrdinalIgnoreCase));

    device = isBot ? "Bot" : isMobile ? "Mobile" : "Desktop";

    // OS detection
    string os = "Unknown";
    if (userAgent.Contains("Windows NT")) os = "Windows";
    else if (userAgent.Contains("Mac OS X")) os = "macOS";
    else if (userAgent.Contains("Linux")) os = "Linux";
    else if (userAgent.Contains("iPhone") || userAgent.Contains("iPad") || userAgent.Contains("iPod")) os = "iOS";
    else if (userAgent.Contains("Android")) os = "Android";

    return Results.Ok(new { Type = browser, Device = device, OperatingSystem = os });
});

app.Run();
