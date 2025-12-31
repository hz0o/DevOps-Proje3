using Npgsql;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

// Veritabanı Test Endpoint'i (Server_ID eklenmiş hali)
app.MapGet("/db", async (IConfiguration config) =>
{
    // Docker ortam değişkeninden bağlantı adresini al
    var connectionString = Environment.GetEnvironmentVariable("ConnectionStrings__DefaultConnection") 
                           ?? "Host=localhost;Database=proje3db;Username=berk;Password=sifre123";
    
    using var conn = new NpgsqlConnection(connectionString);
    try
    {
        await conn.OpenAsync();
        
        // Hangi konteynerin cevap verdiğini öğrenmek için:
        var serverName = System.Net.Dns.GetHostName(); 

        return Results.Ok(new { 
            Status = "Basarili", 
            Message = "PostgreSQL Baglantisi Saglandi!", 
            Server_ID = serverName, // <--- Kimlik Kartımız
            Time = DateTime.UtcNow 
        });
    }
    catch (Exception ex)
    {
        return Results.Problem("Veritabani Hatasi: " + ex.Message);
    }
});

app.Run();
