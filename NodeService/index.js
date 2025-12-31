const express = require('express');
const axios = require('axios');
const app = express();
const port = 3000;

app.get('/', async (req, res) => {
  try {
    console.log("İstek geldi, .NET servisine gidiliyor...");
    
    // Docker içindeki .NET servisine istek atıyoruz
    // Servis adı: dotnet_app, Port: 8080 (Docker içi port)
    const response = await axios.get('http://dotnet_app:8080/db');
    
    res.json({
      mesaj: "Node.js başarıyla .NET servisine ulaştı! 🎉",
      dotnet_den_gelen_cevap: response.data
    });

  } catch (error) {
    console.error("Hata oluştu:", error.message);
    res.status(500).json({ error: "Bağlantı hatası: " + error.message });
  }
});

app.listen(port, () => {
  console.log(`Node.js servisi başlatıldı: Port ${port}`);
});
