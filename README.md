# Gemini Structured Output API

Bu proje, Google'ın Gemini AI modellerini kullanarak metin tabanlı girdilerden dinamik ve yapılandırılmış JSON çıktıları üreten bir .NET 8 Web API'sidir. Karmaşık metin verilerini, önceden tanımlanmış bir JSON şemasına göre ayrıştırarak, öngörülebilir ve tutarlı veriler elde etmeyi sağlar.

## ✨ Özellikler

- **Dinamik JSON Şeması**: İstek başına özel JSON şemaları tanımlayarak Gemini'nin çıktısını istediğiniz formata zorlayın.
- **Model Seçimi**: `gemini-2.5-flash` gibi farklı Gemini modelleri arasında seçim yapın.
- **API Test Dosyaları**: `Gemini.Structured.Output.Api.http` ve Postman koleksiyonu ile kolay test imkanı.

## 📂 Proje Yapısı

Proje, SOLID prensiplerine uygun olarak tasarlanmış 4 ana katmandan oluşur:

```
/src
├── Gemini.Structured.Output.Api/         # API endpoint'leri, konfigürasyon ve middleware
├── Gemini.Structured.Output.Application/ # İş mantığı, servisler ve arayüzler
├── Gemini.Structured.Output.Client/      # Gemini API ile iletişim kuran HTTP client
└── Gemini.Structured.Output.Core/        # Temel modeller, DTO'lar ve paylaşılan varlıklar
```

## 🚀 Başlarken

Projeyi yerel makinenizde çalıştırmak için aşağıdaki adımları izleyin.

### Gereksinimler

- [.NET 8.0 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)

### Kurulum ve Konfigürasyon

1. **Projeyi Klonlayın:**

    ```bash
    git clone https://github.com/muhtalipdede/gemini-structured-output.git
    cd gemini-structured-output
    ```

2. **NuGet Paketlerini Geri Yükleyin:**

    ```bash
    dotnet restore
    ```

3. **API Anahtarını Ayarlayın:**
    Google AI Studio'dan aldığınız Gemini API anahtarınızı `src/Gemini.Structured.Output.Api/appsettings.Development.json` dosyasına ekleyin:

    ```json
    {
      // ...
      "GeminiApiKey": "YOUR_GEMINI_API_KEY_HERE"
    }
    ```

### Projeyi Çalıştırma

Projeyi VS Code üzerinden kolayca çalıştırabilirsiniz:

## 🛠️ Kullanım

API, `https://localhost:7000` adresi üzerinden çalışır ve `/api/content/generate` endpoint'ini sunar.

### API Endpoint

- **`POST /api/content/generate`**: Verilen metni (prompt) ve JSON şemasını kullanarak yapılandırılmış bir çıktı üretir.

**İstek Body:**

```json
{
  "prompt": "Metin tabanlı girdi...",
  "schema": { /* JSON şeması... */ },
  "model": "gemini-2.5-flash"
}
```

### Örnek İstekler

Proje içerisinde yer alan `Gemini.Structured.Output.Api.http` dosyası, çeşitli senaryolar için hazır istekler içerir. VS Code'da bu dosyayı açıp "Send Request" linkine tıklayarak API'yi test edebilirsiniz.

**Örnek: Ürün Karşılaştırma Raporu**

```http
POST https://localhost:7000/api/content/generate
Content-Type: application/json

{
  "prompt": "MacBook Pro M3 ve Dell XPS 15'i karşılaştır.",
  "schema": {
    "type": "object",
    "properties": {
      "comparison_table": {
        "type": "array",
        "items": {
          "type": "object",
          "properties": {
            "feature": { "type": "string" },
            "macbook_pro": { "type": "string" },
            "dell_xps": { "type": "string" }
          }
        }
      },
      "summary": { "type": "string" }
    }
  }
}
```

### Postman

Proje kök dizininde bulunan `Gemini.Structured.Output.postman_collection.json` ve `Gemini.Structured.Output.postman_environment.json` dosyalarını Postman'e import ederek tüm örnek istekleri test edebilirsiniz.

## 🤝 Katkıda Bulunma

Katkılarınız projeyi daha iyi hale getirecektir! Lütfen pull request açmaktan veya issue bildirmekten çekinmeyin.

## 📄 Lisans

Bu proje MIT Lisansı ile lisanslanmıştır. Daha fazla bilgi için `LICENSE` dosyasına bakın.
