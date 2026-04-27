# EV Charging Station Management System — Design Spec
Date: 2026-04-28

## Overview
Elektrikli Araç Şarj İstasyonu Yönetim Sistemi. C# Windows Forms uygulaması. Kullanıcılar istasyon görüntüler, rezervasyon yapar, şarj geçmişini takip eder, ödeme yapar. Admin panel ile istasyon ve kullanıcı yönetimi.

## Tech Stack
- Language: C# (.NET 8)
- UI: Windows Forms
- Database: SQL Server LocalDB (`(localdb)\MSSQLLocalDB`)
- Data Access: ADO.NET (raw SQL + Stored Procedures)
- Password: SHA-256 hash

## Project Structure

```
fatih-project/
├── Data/
│   ├── DatabaseHelper.cs
│   ├── UserRepository.cs
│   ├── VehicleRepository.cs
│   ├── StationRepository.cs
│   ├── ReservationRepository.cs
│   ├── ChargingSessionRepository.cs
│   └── PaymentRepository.cs
├── Models/
│   ├── User.cs
│   ├── Vehicle.cs
│   ├── Station.cs
│   ├── Reservation.cs
│   ├── ChargingSession.cs
│   └── Payment.cs
├── Services/
│   ├── AuthService.cs
│   ├── StationService.cs
│   ├── ReservationService.cs
│   └── ReportService.cs
├── Forms/
│   ├── LoginForm.cs
│   ├── RegisterForm.cs
│   ├── MainForm.cs
│   └── AdminForm.cs
├── SQL/
│   ├── CreateTables.sql
│   ├── StoredProcedures.sql
│   └── Triggers.sql
└── Program.cs
```

**Layer rule:** Forms → Services → Repositories → DB. No direct SQL in Forms.

## Database Schema

```sql
Users (UserID PK, Name, Email, PasswordHash, PhoneNumber, Role)
  Role: 'user' | 'admin'

Vehicles (VehicleID PK, UserID FK, Brand, Model, BatteryCapacity)

Stations (StationID PK, StationName, Location, ChargerType, TotalSlots, AvailableSlots, PricePerKWh)

Reservations (ReservationID PK, UserID FK, StationID FK, ReservationDate, Status)
  Status: 'pending' | 'active' | 'cancelled' | 'completed'

ChargingSessions (SessionID PK, UserID FK, StationID FK, StartTime, EndTime, EnergyConsumed, TotalCost)

Payments (PaymentID PK, SessionID FK, Amount, PaymentDate, PaymentMethod)
```

## Stored Procedures

| Name | Purpose |
|------|---------|
| sp_CreateReservation | Rezervasyon ekle + slot azalt (transaction) |
| sp_CancelReservation | İptal et + slot geri yükle |
| sp_GetUserHistory | Kullanıcı şarj geçmişi + toplam maliyet |
| sp_GetRevenueReport | Tarih aralığına göre gelir raporu |
| sp_GetStationStats | İstasyon bazlı doluluk istatistiği |

## Triggers

| Name | Event | Action |
|------|-------|--------|
| trg_AfterReservation | AFTER INSERT ON Reservations | AvailableSlots-- |
| trg_AfterCancelReservation | AFTER UPDATE (Status='cancelled') | AvailableSlots++ |
| trg_AfterPayment | AFTER INSERT ON Payments | ChargingSession.TotalCost güncelle |

## Forms & UI

### LoginForm
Email + Password alanları, Giriş butonu, Kayıt Ol linki.

### RegisterForm
Name, Email, Password, PhoneNumber, Kayıt butonu.

### MainForm (TabControl — kullanıcı)
| Sekme | İçerik |
|-------|--------|
| Dashboard | Hoş geldin, aktif rezervasyon özeti, toplam harcama |
| İstasyonlar | DataGridView, filtre (şarj tipi), detay paneli |
| Rezervasyon | İstasyon seç → tarih/saat → onayla; aktif rezervasyonları iptal et |
| Araçlarım | Araç ekle/sil, DataGridView |
| Şarj Geçmişi | DataGridView, toplam enerji + maliyet özeti |
| Ödemeler | Ödeme formu (kart simüle), fatura listesi |

### AdminForm (TabControl — admin)
| Sekme | İçerik |
|-------|--------|
| İstasyon Yönetimi | Ekle / Düzenle / Sil |
| Kullanıcılar | Liste, detay |
| Gelir Raporu | Tarih aralığı → DataGridView + toplam |
| İstatistikler | İstasyon doluluk, en çok kullanılan istasyon |

## Session Management

```csharp
public static class Session
{
    public static User? CurrentUser { get; set; }
    public static bool IsAdmin => CurrentUser?.Role == "admin";
}
```

## Data Flow

### Login
```
LoginForm → AuthService.Login(email, sha256(password))
          → success + admin → AdminForm
          → success + user  → MainForm
          → fail            → error message
```

### Rezervasyon
```
MainForm (Rezervasyon) → StationService.GetAvailable()
                       → ReservationService.Create() → sp_CreateReservation
                       → Trigger: trg_AfterReservation (AvailableSlots--)
                       → UI refresh
```

### Ödeme
```
Ödeme formu → PaymentService.Process(sessionId, amount, method)
            → Payment INSERT
            → Trigger: trg_AfterPayment → TotalCost güncelle
```

## Completion Criteria
- [ ] Tüm tablolar LocalDB'de oluşturulur
- [ ] SP ve Trigger'lar çalışır
- [ ] Login/Register/Logout akışı tamamdır
- [ ] Kullanıcı: istasyon listele, rezervasyon yap/iptal et, ödeme yap, geçmiş görüntüle
- [ ] Admin: istasyon ekle/sil/düzenle, kullanıcı listele, gelir raporu
- [ ] SHA-256 password hashing
- [ ] Tüm DataGridView'lar gerçek veriden beslenir
- [ ] Loading/error/empty durumları handle edilir
