# Commerce: Feature Flags with Flagsmith (OrderService + PaymentService + BillingService)

.NET 10 ile yazılmış, feature flag'lerin mikroservislerde nasıl kullanıldığını gösteren örnek proje. Flag'ler kendi bilgisayarınızda çalışan [Flagsmith](https://www.flagsmith.com/) ile yönetilir.

- **Kademeli geçiş:** Ödemeler eski servisten (PaymentService) yeni servise (BillingService) müşteri müşteri taşınır.
- **Kill switch:** Sorun çıkarsa flag kapatılır, birkaç saniye içinde deploy olmadan eski akışa dönülür.
- **Segment ve yüzde:** Özellik sadece `pro` müşterilere ya da müşterilerin %20'sine açılabilir.
- **Uzaktan ayar:** Komisyon oranı kod değişmeden panelden değiştirilir.

![Dashboard](docs/dashboard.png)

## Kurulum
Gerekenler: [.NET 10 SDK](https://dotnet.microsoft.com/download), Docker, `jq`. Kullanılan portlar: 5001-5003, 5432, 5433, 8000, 8081.

1. Ayar dosyasını oluşturun, içine kendi belirleyeceğiniz bir e-posta ve parola yazın. `GOOGLE_CLOUD_PROJECT` boş kalabilir.
   ```bash
   cp .env.example .env
   ```
2. Flagsmith'i ve veritabanlarını başlatın.
   ```bash
   docker compose up -d
   ```
3. http://localhost:8000/signup adresinde, `.env` dosyasına yazdığınız e-posta ve parola ile hesap açın.
4. Flag'leri ve segmentleri oluşturun. Script server anahtarını `.env` dosyasına kendisi yazar. Sadece ilk kurulumda, bir kez çalıştırın.
   ```bash
   ./setup-flagsmith.sh
   ```
5. Üç servisi başlatın ve http://localhost:5001 adresini açın.
   ```bash
   ./run-services.sh
   ```

Flagsmith panelinde **Demo → Commerce → Development** altında bir flag'i değiştirin, dashboard birkaç saniye içinde güncellenir. Örnekler için [Denenecek senaryolar](#denenecek-senaryolar) bölümüne bakın.

> `docker-compose.yml` ve `appsettings.json` içindeki parolalar sadece yerel kullanım içindir.

## Adresler
| Parça | Adres |
| --- | --- |
| Flagsmith paneli | http://localhost:8000 (giriş bilgileri `.env` dosyasında) |
| OrderService + dashboard | http://localhost:5001 |
| PaymentService | http://localhost:5002/payments |
| BillingService (yeni) | http://localhost:5003/payments |
| Commerce veritabanı (Adminer) | http://localhost:8081 (Sistem: PostgreSQL, Sunucu: `commerce-db`, kullanıcı / parola / veritabanı: `commerce`) |

## Veritabanı: müşteriler ve siparişler
OrderService müşterileri ve siparişleri PostgreSQL'de tutar (`commerce-db` container'ı, `localhost:5433`). Flagsmith'in kendi veritabanından ayrıdır.

| Tablo | İçerik |
| --- | --- |
| `customers` | 20 müşteri (ad, plan). Her 4. müşteri `pro`. Dashboard müşterileri buradan okur |
| `orders` | Command store: sipariş, kargo, toplam ve sipariş anındaki flag kararları |
| `order_summaries` | Query store: listeleme için düzleştirilmiş görünüm, projection ile dolar |

- Tablolar OrderService ilk açıldığında oluşturulur (`EnsureCreated`), müşteriler eklenir. Gerçek projede EF Core migration kullanılır.
- Kod: `src/OrderService/Infrastructure/Persistence/` (`CommerceDbContext`, `Postgres*Repository`).
- Terminalden bakmak için: `docker exec -it flagsmith-demo-commerce-db-1 psql -U commerce -d commerce -c "select * from orders"`
- PaymentService ve BillingService ödemeleri hâlâ bellekte tutuyor.

## Flag'ler
- `order.new-checkout`: OrderService, `New` / `Legacy` checkout akışı. Eski akışta siparişe 30 ₺ kargo eklenir, yenisinde kargo ücretsizdir; ödeme servisine giden tutar buna göre değişir (`Domain/Orders/ShippingPolicy.cs`)
- `order.use-billing-service`: OrderService, ödemeyi `PaymentService` yerine `BillingService`'e gönderir
- `payment.new-provider`: PaymentService, `NewPay` / `LegacyBank`
- `payment.commission-rate`: Remote config değeri (varsayılan 2.5)

Segmentler: `rollout-20-percent` (müşterilerin %20'si), `pro-plan` (`plan` trait'i `pro` olanlar)

## Servis değiştirme: PaymentService → BillingService
BillingService, PaymentService'in yerini alacak yeni ödeme servisi. İkisi **aynı HTTP sözleşmesini** sunar (`POST /payments`, `GET /payments`, `GET /payments/terms`).

```
                      order.use-billing-service
OrderService ── PaymentServiceRouter ──┬── kapalı → PaymentService (5002)  LegacyBank / NewPay
                                       └── açık   → BillingService (5003)  GlobalPay, %1.9
```
- Karar tek yerde: `OrderService/Infrastructure/Payments/PaymentServiceRouter.cs`. Handler'lar hangi servise gidildiğini bilmez.
- Her sipariş, ödemeyi hangi servisin işlediğini (`PaymentServiceName`) saklar.
- BillingService Flagsmith kullanmaz; kimin oraya gideceğine OrderService karar verir.
- Flag kapatılınca tüm trafik birkaç saniyede PaymentService'e döner (kill switch), deploy gerekmez.

## Gizli bilgiler: Google Secret Manager (isteğe bağlı)
`GOOGLE_CLOUD_PROJECT` tanımlıysa Flagsmith server anahtarı `.env`'den değil, o Google Cloud projesindeki `flagsmith-server-key` secret'ından okunur.
- Servisler açılışta `Infrastructure/Configuration/GoogleSecretManagerConfigurationExtensions.cs` ile secret'ı okuyup `FLAGSMITH_SERVER_KEY` ayarına koyar.
- `GOOGLE_CLOUD_PROJECT` (`.env`) tanımlı değilse secret okunmaz, değer ortam değişkeninden gelir.
- Yerelde kimlik: `gcloud auth application-default login`. Cloud Run'da servisin kendi kimliği kullanılır.
- Anahtarı değiştirmek: `gcloud secrets versions add flagsmith-server-key --data-file=-` (servisler yeniden başlatılınca yeni sürümü okur).

## CQRS yapısı
Her serviste command (yazma) ve query (okuma) tarafı ayrı:

```
Command → CommandHandler → Domain entity → Command store
                                        └→ Event → QueryModelProjection (arka planda) → Query store ← QueryHandler ← Query
```

- **Command store** domain entity'lerini (`Order`, `Payment`) tutar.
- **Query store** düzleştirilmiş query model'leri (`OrderQueryModel`, `PaymentQueryModel`) tutar.
- İkisi arasında event + projection var. Query store kısa bir gecikmeyle güncellenir (eventual consistency). Bu yüzden `POST /orders` 202 Accepted döner.
- OrderService'in command ve query store'u PostgreSQL'de (`orders` ve `order_summaries` tabloları). Event bus ve ödeme servislerinin store'ları bellekte. Gerçekte event bus RabbitMQ / Service Bus olur.
- Mediator kütüphanesi yok: endpoint'ler `ICommandHandler<,>` / `IQueryHandler<,>` handler'larını DI'dan doğrudan alır.

| Servis | Command | Query |
| --- | --- | --- |
| OrderService | `POST /orders` → `PlaceOrderCommand` | `GET /orders` → `GetOrdersQuery`, `GET /orders/{orderId}` → `GetOrderByIdQuery`, `GET /checkout/preview` → `GetCheckoutPreviewQuery` |
| PaymentService | `POST /payments` → `ProcessPaymentCommand` | `GET /payments` → `GetPaymentsQuery`, `GET /payments/terms` → `GetPaymentTermsQuery` |

## İsimlendirme kuralları
| Ne | Kalıp | Örnek |
| --- | --- | --- |
| Command | `<Eylem>Command`, `<Eylem>CommandHandler`, `<Eylem>CommandResult` | `PlaceOrderCommand` |
| Query | `<Eylem>Query`, `<Eylem>QueryHandler`, `<Eylem>QueryResult` | `GetCheckoutPreviewQuery` |
| Query model | `<Varlık>QueryModel` | `OrderQueryModel` |
| Repository | `I<Varlık>CommandRepository`, `I<Varlık>QueryRepository` | `IOrderQueryRepository` |
| Projection | `<Varlık>QueryModelProjection` | `OrderQueryModelProjection` |
| Event | `<Varlık><GeçmişZaman>Event` | `OrderPlacedEvent` |

## Klasör yapısı (üç serviste aynı)
```
Api/                        endpoint'ler, request sözleşmeleri, Dashboard/
Pages/, wwwroot/            dashboard sayfası: Index.cshtml, css, js (sadece OrderService)
Application/
  Abstractions/             Messaging (ICommand, IQuery), Events, FeatureFlags, Persistence, Payments
  Common/                   UserContext
  Orders/
    Commands/<Eylem>/       <Eylem>Command, <Eylem>CommandHandler, <Eylem>CommandResult
    Queries/<Eylem>/        <Eylem>Query, <Eylem>QueryHandler, <Eylem>QueryResult
    Queries/                <Varlık>QueryModel
    Events/
Domain/                     entity'ler ve enum'lar
Infrastructure/             Flagsmith, HTTP client, InMemory<Varlık>Command/QueryRepository,
                            event bus, <Varlık>QueryModelProjection
```
Flagsmith'e sadece `Infrastructure/FeatureFlags/FlagsmithFeatureFlagService.cs` bağımlı. Uygulama katmanı `IFeatureFlagService` ve `FeatureFlagKeys` ile çalışır.

## Denenecek senaryolar
1. **Kill switch:** Panelde `payment.new-provider`'ı açın, sonra kapatın. Değişiklik ~5 sn içinde 20 müşteriye yansır.
2. **Yüzde rollout:** `order.new-checkout` → Segment Overrides → `rollout-20-percent` ekleyip açın. Yaklaşık 4 müşteri yeni checkout görür (kargo ücretsiz, ödenecek tutar 30 ₺ düşer) ve aynı müşteriler sabit kalır.
3. **Segment:** `payment.new-provider` için `pro-plan` override'ı ekleyin. Sadece pro müşteriler (04, 08, 12, 16, 20) NewPay görür.
4. **Remote config:** `payment.commission-rate` değerini 1.9 yapın, komisyon sütunu değişir.
5. **Sipariş anındaki karar:** Flag kapalıyken ve açıkken "Sipariş ver"e basın. Siparişler listesinde her sipariş kendi anındaki akışla görünür.
6. **Flagsmith çökerse:** `docker compose stop flagsmith`. Servisler son indirdikleri kurallarla çalışmaya devam eder.
7. **Servis değiştirme:** `order.use-billing-service`'ı önce `rollout-20-percent` segmentiyle açın: müşterilerin ~%20'sinin ödemesi BillingService'e gider. Sorun yoksa herkese açın. Sorun olursa kapatın, herkes PaymentService'e döner.

## Başlatma / durdurma
```bash
colima start                 # sadece Colima kullanıyorsanız
docker compose up -d         # Flagsmith + PostgreSQL + commerce-db + Adminer
./run-services.sh            # üç .NET servisi (Ctrl+C ile durur)
docker compose down          # Flagsmith'i durdur (veri volume'da kalır)
colima stop                  # sadece Colima kullanıyorsanız
```
