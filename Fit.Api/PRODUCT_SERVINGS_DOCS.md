# Product Servings & Nutrition Calculation - Dokumentacja

## Przegląd
System umożliwia:
1. **Dodawanie różnych porcji (servings)** do produktów (np. "sztuka", "porcja 30g", "łyżka")
2. **Automatyczne przeliczanie wartości odżywczych** na dowolną ilość produktu lub liczbę porcji

## Przykłady użycia

### 1. Dodawanie nowej porcji do produktu

**Endpoint:** `POST /api/ProductServings`

**Request Body:**
```json
{
  "productId": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
  "name": "porcja",
  "amountInBaseUnits": 30,
  "isDefault": true
}
```

**Przykłady różnych porcji:**
- Chleb: `{ "name": "kromka", "amountInBaseUnits": 40 }`
- Ser: `{ "name": "plaster", "amountInBaseUnits": 20 }`
- Masło orzechowe: `{ "name": "łyżka", "amountInBaseUnits": 15 }`
- Jogurt: `{ "name": "opakowanie", "amountInBaseUnits": 150 }`

### 2. Pobieranie wszystkich porcji produktu

**Endpoint:** `GET /api/ProductServings/product/{productId}`

**Response:**
```json
[
  {
    "id": "guid-1",
    "name": "porcja",
    "amountInBaseUnits": 30,
    "isDefault": true
  },
  {
    "id": "guid-2",
    "name": "łyżka",
    "amountInBaseUnits": 15,
    "isDefault": false
  }
]
```

### 3. Przeliczanie wartości odżywczych

#### 3a. Dla konkretnej ilości gram/ml

**Endpoint:** `GET /api/ProductServings/calculate/base/{productId}?amount=50`

**Przykład:** Jeśli produkt ma bazę 100g z 200 kcal, to dla 50g zwróci:
```json
{
  "amount": 50,
  "unit": "gram",
  "kcal": 100,
  "protein": 5.5,
  "fat": 3.2,
  "carbs": 12.5,
  "fiber": 2.0,
  "micronutrients": {
    "Vitamin C": 15.5,
    "Calcium": 120.0
  }
}
```

#### 3b. Dla liczby porcji (po ID)

**Endpoint:** `GET /api/ProductServings/calculate/serving/{productId}/{servingId}?servingCount=2`

**Przykład:** Jeśli porcja = 30g, servingCount = 2, to przelicza dla 60g:
```json
{
  "amount": 60,
  "unit": "2 x porcja",
  "kcal": 120,
  "protein": 6.6,
  "fat": 3.8,
  "carbs": 15.0
}
```

#### 3c. Dla liczby porcji (po nazwie)

**Endpoint:** `GET /api/ProductServings/calculate/serving-name/{productId}?servingName=łyżka&servingCount=3`

**Przykład:** 3 łyżki masła orzechowego (1 łyżka = 15g):
```json
{
  "amount": 45,
  "unit": "3 x łyżka",
  "kcal": 270,
  "protein": 10.5,
  "fat": 22.5,
  "carbs": 9.0
}
```

## Scenariusze użycia w aplikacji

### Scenariusz 1: Dodawanie produktu z typowymi porcjami
```
1. Użytkownik skanuje kod kreskowy jogurtu
2. System pobiera dane z OpenFoodFacts (baza: 100g)
3. Aplikacja automatycznie dodaje servings:
   - "opakowanie" (150g) - IsDefault: true
   - "łyżka" (20g)
```

### Scenariusz 2: Logowanie posiłku
```
1. Użytkownik wybiera "Masło orzechowe"
2. Wybiera porcję: "2 łyżki"
3. System wywołuje: /calculate/serving-name?servingName=łyżka&servingCount=2
4. Zapisuje przeliczone wartości do dziennika posiłków
```

### Scenariusz 3: Własna ilość
```
1. Użytkownik chce dodać 73g kurczaka
2. System wywołuje: /calculate/base?amount=73
3. Otrzymuje dokładne wartości odżywcze dla 73g
```

## Logika biznesowa

### Przeliczanie
Wzór: `wartość_przeliczona = wartość_bazowa * (ilość / baza)`

Przykład:
- Produkt: Baza 100g, Białko 20g
- Użytkownik: 150g
- Przeliczenie: 20g * (150 / 100) = 30g białka

### Domyślna porcja (IsDefault)
- Tylko jedna porcja może być domyślna
- Przy dodawaniu nowej domyślnej, stare są automatycznie odznaczane
- Używana w UI jako sugerowana opcja

## Integracja z frontendem

### Przykładowy flow React/Vue:
```javascript
// 1. Pobranie porcji produktu
const servings = await fetch(`/api/ProductServings/product/${productId}`);

// 2. Wyświetlenie dropdown z opcjami
<select>
  <option value="base">Własna ilość (g)</option>
  {servings.map(s => 
    <option value={s.id}>{s.name} ({s.amountInBaseUnits}g)</option>
  )}
</select>

// 3. Przeliczenie po wyborze
if (selectedType === 'base') {
  nutrition = await fetch(`/calculate/base/${productId}?amount=${amount}`);
} else {
  nutrition = await fetch(`/calculate/serving/${productId}/${servingId}?servingCount=${count}`);
}
```

## Baza danych

### Tabela ProductServings
```sql
CREATE TABLE ProductServings (
    Id UNIQUEIDENTIFIER PRIMARY KEY,
    ProductId UNIQUEIDENTIFIER NOT NULL,
    Name NVARCHAR(100) NOT NULL,
    AmountInBaseUnits DECIMAL(18,2) NOT NULL,
    IsDefault BIT NOT NULL DEFAULT 0,
    FOREIGN KEY (ProductId) REFERENCES Products(Id)
);
```

## Testy

### Przykładowe przypadki testowe:
1. ✅ Dodanie porcji do produktu
2. ✅ Ustawienie nowej domyślnej porcji (sprawdzenie czy stara została odznaczona)
3. ✅ Przeliczenie dla 0.5 porcji
4. ✅ Przeliczenie dla dużej liczby (np. 1000g)
5. ✅ Obsługa błędów (nieistniejący serving, ujemna ilość)
