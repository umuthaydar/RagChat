# RagChat

RagChat, **RAG (Retrieval-Augmented Generation)** mimarisi üzerine inşa edilmiş, modern ve ölçeklenebilir bir doküman asistanıdır. Kullanıcıların PDF/Docx belgelerini yükleyip, yapay zeka ile bu belgeler üzerinden sohbet etmesini sağlar.

### 🚀 Öne Çıkan Özellikler

* **🧠 Akıllı RAG Mimarisi:** Vektör veritabanı (pgvector) kullanarak belgelerinizden bağlam toplar.
* **⚡ Gerçek Zamanlı Akış (Streaming):** SignalR ile yapay zeka cevaplarını kelime kelime (token-by-token) canlı izleyin.
* **📚 Kaynak Gösterimi:** Yapay zeka, cevabı belgenin hangi sayfasından aldığını referans olarak gösterir.
* **🏗️ Event-Driven Tasarım:** Ağır iş yükleri (OCR, Embedding) RabbitMQ ve MassTransit ile asenkron işlenir.
* **🛡️ İzole Çalışma Alanları:** Proje bazlı ayrıştırılmış sohbet odaları.

## 🛠 Teknoloji Yığını (Tech Stack)

### Backend (.NET)
* **.NET 10 Web API** (Clean Architecture, CQRS)
* **PostgreSQL** (with `pgvector`)
* **MassTransit & RabbitMQ**
* **SignalR** (Real-time Communication)
* **Redis** (Distributed Caching)
* **MediatR** & **FluentValidation**

### Frontend (Next.js)
* **Framework:** Next.js 16 (App Router)
* **Dil:** TypeScript
* **UI/Styling:** Tailwind CSS 4, Radix UI, Lucide React
* **State Management:** Zustand, React Query (TanStack Query)
* **HTTP Client:** Axios (Interceptor pattern ile)

## ⚙️ Kurulum ve Çalıştırma

Projeyi en kolay şekilde ayağa kaldırmak için Docker Compose kullanmanız önerilir.

### Gereksinimler
*   Docker Desktop
*   Git
*   [Ollama](https://ollama.com/) (Lokal LLM için)

### Adım Adım Kurulum

1.  **Projeyi Klonlayın:**
    ```bash
    git clone <repo-url>
    cd RagChat
    ```

2.  **Çevresel Değişkenleri (Environment Variables) Ayarlayın:**
    Kök dizindeki `.env` dosyasını kontrol edin ve gerekirse düzenleyin. Varsayılan ayarlar geliştirme ortamı için uygundur.

3.  **Docker ile Başlatın:**
    ```bash
    docker-compose up -d --build
    ```
    Bu komut, Backend, Frontend, PostgreSQL, Redis ve RabbitMQ servislerini otomatik olarak derleyip başlatacaktır.

4.  **Uygulamaya Erişin:**
    *   **Frontend (Web UI):** [http://localhost:3000](http://localhost:3000)
    *   **Backend (API Swagger):** [http://localhost:5001/swagger](http://localhost:5001/swagger) (Port ayarlarınıza göre değişebilir)

### Manuel Geliştirme Ortamı (Opsiyonel)

Eğer servisleri Docker dışında lokal makinenizde geliştirmek isterseniz:

*   **.NET Backend:** `RagChat.API` dizininde `dotnet run` komutunu çalıştırın. (Gerekli veritabanı bağlantılarını `appsettings.json` üzerinden yapılandırmayı unutmayın).
*   **Frontend:** `RagChat.Web` dizininde `npm install` ve ardından `npm run dev` komutlarını çalıştırın.

## 🏗 Mimari Bakış

Proje, **Vertical Slice Architecture** prensiplerini benimser. Her özellik (Feature) kendi içinde dikey olarak dilimlenmiştir (Örn: `Features/Workspaces`, `Features/Chat`). Bu sayede özellikler birbirinden izole, bakımı kolay ve ölçeklenebilir hale getirilmiştir.

*   **API Layer:** Dış dünyaya açılan kapı (Controllers).
*   **Application Layer:** İş mantığı, Command/Query handler'ları.
*   **Domain Layer:** Temel varlıklar (Entities) ve kurallar.
*   **Infrastructure Layer:** Veritabanı erişimi, harici servis entegrasyonları.

---
*Geliştirici Notu: Bu proje aktif geliştirme aşamasındadır ve .NET 10 / Next.js 16 gibi en yeni teknolojileri kullanmaktadır.*
