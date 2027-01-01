---
name: unity-topdown-prefab
description: >-
  Rules for building 3/4 Top-Down prefabs (characters, furniture, vending
  machines, puddles, collectibles) in Unity 6.7 URP for "Ucieczka przed Sesja".
  Use whenever creating or updating gameplay prefabs or scene objects.
---

# Unity Top-Down Prefab — „Ucieczka przed Sesją”

## Narzędzia i zakazy
- Buduj i modyfikuj prefaby wyłącznie przez **`Unity CLI` (`com.unity.pipeline`)** lub **`unity-mcp`** (oraz skrypty edytora).
- **Zakaz ręcznej edycji surowego YAML-a** w plikach `.prefab` i `.unity`.
- Zapisuj gotowe prefaby w `Assets/Prefabs/`.

## Obowiązkowa konfiguracja wizualna (3/4 + Y-Sorting + 2D URP)
- `SpriteRenderer.spriteSortPoint = SpriteSortPoint.Pivot` (przy imporcie `Pivot = Bottom (0.5, 0)`).
- Materiał: **`Sprite-Lit-Default`** (`Packages/com.unity.render-pipelines.universal/Runtime/Materials/Sprite-Lit-Default.mat`), aby obiekt reagował na światła `Light 2D` (szczególnie w trybie ciemnym na `Floor_02`).
- `Sorting Layer`:
  - `Ground` — podłoga
  - `Walls` — ściany strukturalne (90°)
  - `Walls_Decor` — plakaty, tablice, tabliczki sal
  - `Puddles` — `CoffeePuddle`
  - `Props` — postacie, meble, automaty z kawą, Notatki, Ściągi, luźne kubki
  - `Effects` — efekty cząsteczkowe
  - `UI_World` — wskaźniki `!`, `?`, `[E]`

## Fizyka 2D i kolidery
- Wszystkie `Rigidbody2D` postaci i przesuwanych mebli (`Furniture_Pushable`):
  - `gravityScale = 0f`
  - `constraints = RigidbodyConstraints2D.FreezeRotation`
  - `interpolation = RigidbodyInterpolation2D.Interpolate` (dla obiektów ruchomych)
- **Kolidery postaci i mebli**: obejmują **wyłącznie dolne 15–20% wysokości grafiki** (stopy / podstawa styku z podłogą), aby postać mogła naturalnie chować się za górną krawędzią mebla i podchodzić blisko od dołu.
- **Trigger-y**: `CoffeePuddle`, Notatki, Ściągi i luźne kubki używają koliderów `Is Trigger = true`.
- **Warstwy fizyki (Layers 6–11)**:
  - `6: Player`, `7: Obstacles`, `8: Furniture_Pushable`, `9: Lecturers`, `10: CoffeePuddle`, `11: Collectibles`.

## Oświetlenie ciemnego poziomu (`Floor_02`)
- Ściany blokujące światło wymagają `Shadow Caster 2D`.
- Latarki wykładowców: `Light 2D` (Spot z cieniami) zsynchronizowany z kątem i zasięgiem `VisionCone2D`.
- Osobiste światło Studenta: `Light 2D` (Spot 360°, zasięg kilku metrów).

## Weryfikacja
- Przeciągnij prefab do `Assets/Scenes/Sandbox_Mechanics.unity` i sprawdź w Play Mode Y-Sorting (podejście od góry i od dołu), brak kolizji „w powietrzu”, reakcję na `Light 2D` oraz `0` błędów w konsoli Unity.
