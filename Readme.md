# Aplikacja Magazynowa — Dokumentacja projektu

Aplikacja desktopowa (GUI) do zarządzania prostym magazynem: prowadzenie stanów
magazynowych, przyjęć i wydań towaru, alertów o niskich stanach oraz katalogu produktów.

- **Technologia:** C# + .NET MAUI (.NET 9), target Windows
- **Wzorzec:** kod w code-behind (bez MVVM), dane trzymane w pamięci

---

## 1. Do czego służy aplikacja (zastosowanie praktyczne)

Program symuluje pracę magazyniera. Pozwala:

- prowadzić **katalog produktów** (dodawanie i usuwanie pozycji),
- rejestrować **operacje magazynowe** — **Przyjęcie** (towar wchodzi) i **Wydanie** (towar schodzi),
- automatycznie **przeliczać stany** — stan produktu nie jest wpisywany ręcznie,
  tylko wynika z wykonanych operacji,
- pilnować **poziomów minimalnych** — produkty poniżej progu są oznaczane na czerwono
  i trafiają na listę „do zamówienia",
- liczyć **wartość całego magazynu** (suma: stan × cena),
- prowadzić **historię operacji** (co, ile, kiedy).

Zasada przewodnia: **stan magazynu zawsze wynika z operacji**, a nie z ręcznej edycji liczby.

## 2. Struktura plików

```
NetMauiProjekt/
├── App.xaml / App.xaml.cs        → start aplikacji, rozmiar okna
├── AppShell.xaml                 → kontener nawigacji (strona główna)
├── MauiProgram.cs                → konfiguracja MAUI (czcionki, logi)
├── MainPage.xaml / .cs           → ekran główny (stany, operacje, historia)
├── DodajProduktPage.xaml / .cs   → okno dodawania nowego produktu
└── Models/
    ├── Produkt.cs                → towar na magazynie
    ├── Operacja.cs               → ruch magazynowy (przyjęcie/wydanie)
    └── Lokalizacja.cs            → miejsce składowania (regał/półka)
```

---

## 3. Model danych i zależności między klasami

```
        Operacja ──────► Produkt ──────► Lokalizacja
      (przyjęcie/        (towar,          (symbol półki,
       wydanie,          cena, stan,      np. "A-01-1")
       ilość, data)      poziom min.)
```

- **`Operacja`** odwołuje się do konkretnego **`Produkt`** (którego dotyczy ruch).
- **`Produkt`** odwołuje się do **`Lokalizacja`** (gdzie leży).

To są wymagane „zależności między klasami" — jedna klasa przechowuje referencję do drugiej
i z niej korzysta.

### 3.1. Klasa `Produkt` (Models/Produkt.cs)

Reprezentuje jeden towar w magazynie.

**Pola:**
| Pole | Typ | Znaczenie |
|------|-----|-----------|
| `Sku` | string | symbol/kod produktu (np. „P001") |
| `Nazwa` | string | nazwa towaru |
| `Cena` | decimal | cena jednostkowa |
| `Jednostka` | string | „szt", „kg", „m" |
| `PoziomMin` | int | próg, poniżej którego produkt jest „niski" |
| `Lokalizacja` | Lokalizacja | gdzie leży (zależność do innej klasy) |
| `Stan` | int | aktualna ilość (zmieniana przez operacje) |

**Pola wyliczane (logika, nie zwykłe dane):**
| Właściwość | Wzór | Do czego |
|------------|------|----------|
| `Wartosc` | `Stan * Cena` | wartość pozycji |
| `NiskiStan` | `Stan <= PoziomMin` | czy zgłosić alert |
| `KolorStanu` | `NiskiStan ? Red : White` | kolor na liście |
| `Opis` | sklejony tekst „SKU Nazwa — Stan szt (⚠)" | etykieta na liście |

**Mechanizm `INotifyPropertyChanged`:** gdy zmienia się `Stan`, klasa „ogłasza"
tę zmianę, dzięki czemu interfejs od razu przerysowuje wiersz (nowa liczba, kolor).
Szczegóły w rozdziale 7.

### 3.2. Klasa `Operacja` (Models/Operacja.cs)

Pojedynczy ruch magazynowy.

- `enum TypOperacji { Przyjecie, Wydanie }`
- **Pola:** `Typ`, `Produkt` (zależność), `Ilosc`, `Data` (ustawiana na „teraz" w konstruktorze)
- **Pola wyliczane:**
  - `ZnakIlosci` → „+50" dla przyjęcia, „-20" dla wydania
  - `NazwaTypu` → „Przyjęcie" / „Wydanie"
  - `Opis` → wiersz do historii, np. `12:04  Przyjęcie  Śruba M8  +50 szt`

### 3.3. Klasa `Lokalizacja` (Models/Lokalizacja.cs)

Miejsce składowania. **Pola:** `Symbol` (np. „A-01-1" = hala-regał-półka) i `Opis`.
`ToString()` zwraca `Symbol`, dzięki czemu ładnie wyświetla się w listach rozwijanych.

---

## 4. Ekrany i logika działania

### 4.1. Ekran główny — `MainPage`

Podzielony na obszary:
- **Nagłówek** — tytuł, **wartość magazynu** i przycisk „Nowy produkt".
- **Stany magazynowe** (lewa kolumna) — lista produktów; niskie stany na czerwono z „⚠",
  przy każdym przycisk „Usuń".
- **Nowa operacja** (prawa kolumna) — formularz: typ operacji, produkt, ilość, „Zatwierdź".
- **Pasek alertów** — lista produktów do zamówienia.
- **Historia operacji** (dół) — ostatnie ruchy (najnowszy u góry).

**Dane startowe:** 4 przykładowe produkty (w tym 2 celowo poniżej minimum, żeby od razu
widać było działanie alertów).

**Główne metody (`MainPage.xaml.cs`):**

- `ButtonZatwierdz_Clicked` — wykonanie operacji:
  1. sprawdza, czy wybrano produkt i poprawną ilość (> 0),
  2. **Przyjęcie** → zwiększa `Stan`,
  3. **Wydanie** → najpierw sprawdza, czy jest tyle na stanie; jeśli nie — komunikat
     „Brak towaru!"; jeśli tak — zmniejsza `Stan`,
  4. dodaje wpis do historii i przelicza podsumowanie.

- `ButtonUsunProdukt_Clicked` — usuwanie produktu z **regułą biznesową**:
  produktu **nie można usunąć, gdy `Stan > 0`** (nie usuwa się z systemu czegoś,
  co fizycznie leży w magazynie). Gdy stan = 0 — pytanie o potwierdzenie i usunięcie.

- `ButtonNowyProdukt_Clicked` — otwiera okno „Nowy produkt".

- `PrzeliczPodsumowanie` — liczy wartość magazynu (suma `Wartosc`) i buduje listę
  niskich stanów.

- `OnAppearing` — po powrocie z okna dodawania odświeża wartość i alerty.

### 4.2. Okno dodawania — `DodajProduktPage`

Otwierane jako okno modalne. Pola: SKU, nazwa, cena, jednostka, poziom minimalny, lokalizacja.

**Walidacje (`ButtonDodaj_Clicked`):**
- SKU wymagane i **unikalne** (nie może się powtórzyć),
- nazwa wymagana,
- cena poprawna i ≥ 0 (akceptuje przecinek i kropkę),
- poziom minimalny poprawny i ≥ 0,
- jednostka i lokalizacja wybrane.

**Ważne:** nowy produkt powstaje zawsze ze **stanem 0**. Towar „wkłada się" dopiero
operacją **Przyjęcie** na ekranie głównym — co jest zgodne z zasadą „stan wynika z operacji".

**Współdzielenie danych:** okno dostaje w konstruktorze **tę samą** kolekcję produktów,
co ekran główny, więc dodany produkt natychmiast pojawia się na liście.

---

## 5. Przepływy

**A. Przyjęcie towaru**
Typ „Przyjęcie" → produkt „Farba biała 5L" → ilość 20 → Zatwierdź.
Efekt: stan 8 → 28, produkt znika z alertów, kolor z czerwonego na normalny,
rośnie wartość magazynu, w historii pojawia się „+20".

**B. Próba wydania ponad stan**
Typ „Wydanie" → „Klej montażowy" (stan 0) → ilość 5 → Zatwierdź.
Efekt: komunikat „Brak towaru! Na stanie: 0 szt." — operacja zablokowana.

**C. Dodanie produktu**
„Nowy produkt" → SKU P005, „Wkręt 4x40", cena 0,20, szt, poziom min 30, lokalizacja A-01-1 → Dodaj.
Efekt: produkt pojawia się na liście ze stanem 0 i od razu w alertach „do zamówienia".

**D. Reguła usuwania**
„Usuń" przy produkcie ze stanem > 0 → komunikat „najpierw wydaj cały stan".
Po wyzerowaniu stanu → pytanie o potwierdzenie i usunięcie.

---

## 6. Jak działa odświeżanie listy (`INotifyPropertyChanged`)

`INotifyPropertyChanged` to **wbudowany interfejs .NET** (kontrakt), który pozwala
obiektowi „ogłaszać", że coś się w nim zmieniło. MAUI przy bindingu sam nasłuchuje
tego zdarzenia.

Problem: UI czyta pola produktu **raz** — przy pierwszym wyświetleniu. Gdy później
operacja zmienia `Stan`, widok sam się nie odświeży. Dlatego w setterze `Stan`:

```csharp
PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(""));
```

**Pusta nazwa pola** to umowny sygnał „odśwież **wszystkie** powiązane pola tego obiektu".
Dzięki temu po zmianie stanu przeliczają się i pokazują na nowo `Opis`, `KolorStanu`,
`Wartosc` — jedną linijką, bez wymieniania każdego pola osobno.

Listy (`produkty`, `historia`) używają `ObservableCollection`, która sama zgłasza
dodanie/usunięcie elementu — dlatego dodanie produktu czy wpisu historii widać od razu.

---

## 7. Uruchomienie

- **Visual Studio:** target „Windows Machine" → F5.
- **Terminal:**
  ```
  dotnet build NetMauiProjekt/NetMauiProjekt.csproj -t:Run -f net9.0-windows10.0.19041.0
  ```

---
