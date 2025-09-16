using InboundOutboundServerSide.Data;
using InboundOutboundServerSide.Service;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.Configure<TwilioSettings>(builder.Configuration.GetSection("Twilio"));
builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddSingleton<CallService>();

// Simple in-memory log buffer for quick diagnostics (not for production)
var logBuffer = new System.Collections.Concurrent.ConcurrentQueue<string>();
builder.Logging.AddProvider(new BufferingLoggerProvider(logBuffer));

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// NOTE: Disabled automatic HTTPS redirection so ngrok HTTP (port 5030) requests
// are not redirected to https://localhost:7186 which external clients cannot reach.
// Re-enable in production or tunnel the HTTPS port directly.
// app.UseHttpsRedirection();

// Serve files from wwwroot (e.g., webrtc-test.html)
app.UseStaticFiles();

app.UseAuthorization();

app.MapControllers();

app.MapGet("/internal/logs", () => Results.Json(logBuffer.ToArray()))
    .WithDescription("Recent in-memory logs (dev only)");

app.Run();

// Logger provider capturing log messages
public class BufferingLoggerProvider : ILoggerProvider
{
    private readonly System.Collections.Concurrent.ConcurrentQueue<string> _buffer;
    public BufferingLoggerProvider(System.Collections.Concurrent.ConcurrentQueue<string> buffer) => _buffer = buffer;
    public ILogger CreateLogger(string categoryName) => new BufferingLogger(_buffer, categoryName);
    public void Dispose() { }
}

public class BufferingLogger : ILogger
{
    private readonly System.Collections.Concurrent.ConcurrentQueue<string> _buffer;
    private readonly string _category;
    public BufferingLogger(System.Collections.Concurrent.ConcurrentQueue<string> buffer, string category) { _buffer = buffer; _category = category; }
    public IDisposable BeginScope<TState>(TState state) => null!;
    public bool IsEnabled(LogLevel logLevel) => true;
    public void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception exception, Func<TState, Exception, string> formatter)
    {
        var line = $"{DateTime.UtcNow:HH:mm:ss} {logLevel} {_category}: {formatter(state, exception)}";
        if (exception != null) line += " | EX: " + exception.Message;
        _buffer.Enqueue(line);
        while (_buffer.Count > 500 && _buffer.TryDequeue(out _)) { }
    }
}
