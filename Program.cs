using EventEase.Components;
using EventEase.Services;
using EventEase.State;

var builder = WebApplication.CreateBuilder(args);


// =============================
// SERVICES
// =============================

// Sesión por usuario
builder.Services.AddScoped<UserSessionService>();

// Datos compartidos globalmente
builder.Services.AddSingleton<AttendanceService>();

builder.Services.AddSingleton<EventService>();


// =============================
// LOGGING
// =============================

builder.Logging.ClearProviders();

builder.Logging.AddConsole();


// =============================
// BLAZOR SERVICES
// =============================

builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();


// =============================
// BUILD APP
// =============================

var app = builder.Build();


// =============================
// ERROR HANDLING
// =============================

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error",
        createScopeForErrors: true);

    app.UseHsts();
}


// =============================
// STATUS CODES
// =============================

app.UseStatusCodePagesWithReExecute(
    "/not-found",
    createScopeForStatusCodePages: true);


// =============================
// MIDDLEWARE
// =============================

app.UseHttpsRedirection();

app.UseAntiforgery();


// =============================
// STATIC FILES + COMPONENTS
// =============================

app.MapStaticAssets();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();


// =============================
// RUN APP
// =============================

app.Run();