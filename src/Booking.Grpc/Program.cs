using Booking.Grpc.Services;
using Microsoft.AspNetCore.Server.Kestrel.Core;

var builder = WebApplication.CreateBuilder(args);

var runningInContainer =
    Environment.GetEnvironmentVariable("DOTNET_RUNNING_IN_CONTAINER") == "true";

/* =========================
 * Kestrel — gRPC
 * ========================= */
builder.WebHost.ConfigureKestrel(options =>
{
    if (runningInContainer)
    {
        // 🔌 gRPC (Docker)
        options.ListenAnyIP(8081, listen =>
        {
            listen.Protocols = HttpProtocols.Http2;
        });
    }
    else
    {
        // 🔌 gRPC (local)
        options.ListenLocalhost(7001, listen =>
        {
            listen.Protocols = HttpProtocols.Http2;
            listen.UseHttps();
        });
    }
});

/* =========================
 * gRPC
 * ========================= */
builder.Services.AddGrpc();

/* =========================
 * App services (UseCases, DB, etc.)
 * ========================= */

var app = builder.Build();

/* =========================
 * gRPC endpoints
 * ========================= */
app.MapGrpcService<BookingGrpcService>();

app.Run();