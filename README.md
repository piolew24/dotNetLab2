# dotNetlab2 - VIES VAT Validator

Aplikacja konsolowa w C# (.NET 8) do weryfikacji numerów VAT firm europejskich z wykorzystaniem API VIES (VIES - System Wymiany Informacji o VAT Komisji Europejskiej).

## Opis

Program pobiera dane o firmach na podstawie numeru VAT z publicznego API VIES, weryfikuje ich poprawność i przechowuje je w lokalnej bazie danych SQLite. Przy kolejnych zapytaniach dla tej samej firmy dane pobierane są z bazy danych zamiast z API.

### Funkcjonalności

-  Weryfikacja numerów VAT firm europejskich
-  Pobieranie danych firmowych z API VIES
-  Zapisywanie danych w lokalnej bazie SQLite
-  Buforowanie danych - automatyczne zwracanie danych z bazy przy powtórnym zapytaniu
-  Obsługa wielu krajów europejskich
-  Obsługa błędów i komunikatów użytkownika

## ️ Architektura

### Struktura projektu

```
dotNetlab2/
├── Models/
│   ├── ViesCompany.cs      # Model firmy z danymi z API VIES
│   └── Country.cs          # Model kraju
├── Data/
│   └── ViesDbContext.cs    # DbContext Entity Framework Core
└── Program.cs              # Punkt wejścia aplikacji
```

### Modele danych

#### ViesCompany
```csharp
- Id                     // Identyfikator (PK)
- IsValid                // Czy numer VAT jest prawidłowy
- Name                   // Nazwa firmy
- Address                // Adres firmy
- OrginalVatNumber       // Numer VAT
- CountryId              // Klucz obcy do Country
- Country                // Nawigacja do kraju
```

#### Country
```csharp
- Id                     // Identyfikator (PK)
- Code                   // Kod kraju (np. "PL", "DE")
- Companies              // Kolekcja firm z danego kraju
```

## Technologie

- **Framework:** .NET 8.0
- **Baza danych:** SQLite
- **ORM:** Entity Framework Core 8.0.3
- **Serializacja:** System.Text.Json
- **API:** VIES REST API (European Commission)

## Wymagania

- .NET 8.0 SDK lub nowszy
- Dostęp do Internetu (dla API VIES)

### Uruchomienie aplikacji
```bash
dotnet run
```

## Baza danych

Program automatycznie tworzy bazę danych SQLite `ViesData.db` w katalogu bin/Debug/net8.0.

### Schemat bazy

**Tabela Countries**
- Id (int, PK)
- Code (string, max 4 znaków)

**Tabela Companies**
- Id (int, PK)
- IsValid (bool)
- Name (string, max 200 znaków)
- Address (string, max 500 znaków)
- OrginalVatNumber (string, max 32 znaki)
- CountryId (int, FK)

## API VIES

Program wykorzystuje publiczne API VIES:
```
POST https://ec.europa.eu/taxation_customs/vies/rest-api/check-vat-number
```

### Format żądania
```json
{
  "countryCode": "PL",
  "vatNumber": "8960005851"
}
```

### Format odpowiedzi
```json
{
  "valid": true,
  "name": "...",
  "address": "...",
  "vatNumber": "..."
}
```

## Konfiguracja bazy danych

String połączenia znajduje się w `ViesDbContext.cs`:

```csharp
protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
{
    optionsBuilder.UseSqlite("Data Source=ViesData.db");
}
```
