# Meals & Food Diary - Dokumentacja

## 🍽️ **Dania (Meals)**

### Czym jest danie?
Danie to przepis złożony z wielu produktów, który możesz później dodawać do dziennika spożycia jak pojedynczy produkt.

**Przykład:**
- Danie: "Owsianka proteinowa"
- Składniki:
  - Płatki owsiane: 50g
  - Mleko: 200ml
  - Masło orzechowe: 15g
  - Banan: 100g
- Liczba porcji: 1

### Tworzenie dania

**Endpoint:** `POST /api/Meals`

**Request:**
```json
{
  "name": "Owsianka proteinowa",
  "description": "Moja ulubiona owsianka na śniadanie",
  "servingsCount": 1,
  "isPublic": false,
  "ingredients": [
    {
      "productId": "guid-płatki",
      "amount": 50,
      "notes": "suche",
      "order": 1
    },
    {
      "productId": "guid-mleko",
      "amount": 200,
      "order": 2
    },
    {
      "productId": "guid-masło-orzechowe",
      "amount": 15,
      "order": 3
    },
    {
      "productId": "guid-banan",
      "amount": 100,
      "notes": "dojrzały",
      "order": 4
    }
  ]
}
```

**Response:**
```json
"guid-dania"
```

---

## 📔 **Dziennik Spożycia (Food Diary)**

### Czym jest dziennik spożycia?
Rejestr tego, co zjadłeś danego dnia. Możesz dodawać:
- **Pojedyncze produkty** (np. 100g kurczaka)
- **Dania** (np. 1 porcja owsianki proteinowej)

### Dodawanie wpisu - Produkt

**Endpoint:** `POST /api/FoodDiary`

**Request:**
```json
{
  "date": "2025-12-13",
  "mealType": 0,
  "productId": "guid-kurczak",
  "productAmount": 150,
  "notes": "Grillowany"
}
```

**MealType enum:**
- `0` - Breakfast (Śniadanie)
- `1` - Lunch (Obiad)
- `2` - Dinner (Kolacja)
- `3` - Snack (Przekąska)
- `4` - Other (Inne)

### Dodawanie wpisu - Danie

**Request:**
```json
{
  "date": "2025-12-13",
  "mealType": 0,
  "mealId": "guid-owsianka",
  "mealServings": 1,
  "notes": "Z dodatkiem miodu"
}
```

### Pobieranie dziennika na dany dzień

**Endpoint:** `GET /api/FoodDiary/2025-12-13`

**Response:**
```json
{
  "date": "2025-12-13",
  "totalKcal": 2150,
  "totalProtein": 165,
  "totalFat": 75,
  "totalCarbs": 180,
  "breakfast": [
    {
      "id": "guid-1",
      "mealType": 0,
      "mealTypeName": "Breakfast",
      "mealId": "guid-owsianka",
      "mealName": "Owsianka proteinowa",
      "mealServings": 1,
      "kcal": 450,
      "protein": 25,
      "fat": 15,
      "carbs": 55,
      "createdAt": "2025-12-13T07:30:00Z"
    }
  ],
  "lunch": [
    {
      "id": "guid-2",
      "mealType": 1,
      "mealTypeName": "Lunch",
      "productId": "guid-kurczak",
      "productName": "Pierś z kurczaka",
      "productAmount": 150,
      "kcal": 250,
      "protein": 45,
      "fat": 5,
      "carbs": 0,
      "notes": "Grillowany",
      "createdAt": "2025-12-13T13:00:00Z"
    }
  ],
  "dinner": [],
  "snacks": [],
  "other": []
}
```

---

## 🎯 **Przykładowe scenariusze użycia**

### Scenariusz 1: Tworzenie dania i dodanie do dziennika

```
1. Użytkownik tworzy danie "Sałatka grecka"
   POST /api/Meals
   {
     "name": "Sałatka grecka",
     "servingsCount": 2,
     "ingredients": [
       { "productId": "pomidor", "amount": 200 },
       { "productId": "ogórek", "amount": 150 },
       { "productId": "feta", "amount": 100 },
       { "productId": "oliwa", "amount": 20 }
     ]
   }
   
2. System oblicza wartości odżywcze:
   - Pomidor 200g: 40 kcal
   - Ogórek 150g: 20 kcal
   - Feta 100g: 260 kcal
   - Oliwa 20g: 180 kcal
   RAZEM: 500 kcal (całe danie)
   NA PORCJĘ: 250 kcal (500 / 2 porcje)

3. Użytkownik dodaje do dziennika 1.5 porcji na obiad
   POST /api/FoodDiary
   {
     "date": "2025-12-13",
     "mealType": 1,
     "mealId": "guid-sałatka",
     "mealServings": 1.5
   }
   
4. System zapisuje:
   - Kcal: 375 (250 * 1.5)
   - Białko, tłuszcz, węglowodany proporcjonalnie
```

### Scenariusz 2: Szybkie dodanie produktu

```
1. Użytkownik skanuje kod kreskowy jogurtu
   GET /api/Barcode/scan?barcode=5900512345678
   
2. Wybiera ilość: 150g (1 opakowanie)
   
3. Dodaje do dziennika jako przekąskę
   POST /api/FoodDiary
   {
     "date": "2025-12-13",
     "mealType": 3,
     "productId": "guid-jogurt",
     "productAmount": 150
   }
```

### Scenariusz 3: Przeglądanie dziennika

```
1. Użytkownik otwiera dziennik na dzisiaj
   GET /api/FoodDiary/2025-12-13
   
2. Widzi podsumowanie:
   ┌─────────────────────────────────┐
   │ 13 grudnia 2025                 │
   │ ─────────────────────────────   │
   │ Kalorie: 2150 / 2500 kcal      │
   │ Białko: 165g                    │
   │ Tłuszcz: 75g                    │
   │ Węglowodany: 180g               │
   │                                 │
   │ 🌅 Śniadanie (450 kcal)        │
   │ • Owsianka proteinowa (1 porcja)│
   │                                 │
   │ 🍽️ Obiad (800 kcal)            │
   │ • Kurczak (150g)                │
   │ • Ryż (100g)                    │
   │ • Sałatka grecka (1.5 porcji)   │
   │                                 │
   │ 🌙 Kolacja (650 kcal)          │
   │ • Łosoś (120g)                  │
   │                                 │
   │ 🍪 Przekąski (250 kcal)        │
   │ • Jogurt (150g)                 │
   └─────────────────────────────────┘
```

---

## 🔄 **Jak to działa pod maską**

### Tworzenie dania:
```
1. Handler pobiera wszystkie produkty ze składników
2. Dla każdego składnika oblicza wartości odżywcze
3. Sumuje wszystko
4. Zapisuje danie z listą składników
```

### Dodawanie do dziennika:
```
JEŚLI produkt:
  1. Pobierz produkt z bazy
  2. Przelicz wartości dla podanej ilości
  3. Zapisz snapshot wartości
  
JEŚLI danie:
  1. Pobierz danie ze składnikami
  2. Dla każdego składnika przelicz wartości
  3. Zsumuj
  4. Pomnóż przez (liczba_porcji / servingsCount)
  5. Zapisz snapshot wartości
```

**Dlaczego snapshot?**
- Jeśli później zmienisz przepis, stare wpisy w dzienniku pozostaną bez zmian
- Masz historię tego, co faktycznie zjadłeś

---

## 💡 **Best Practices**

1. **Twórz dania dla powtarzalnych posiłków**
   - Oszczędza czas
   - Łatwiejsze śledzenie

2. **Używaj porcji zamiast gram dla dań**
   - Bardziej intuicyjne
   - "1 porcja lasagne" vs "350g lasagne"

3. **Dodawaj notatki**
   - "Ugotowane" vs "surowe"
   - "Z sosem" vs "bez sosu"

4. **Publiczne dania**
   - Możesz udostępniać przepisy innym
   - Społeczność może korzystać z Twoich dań
