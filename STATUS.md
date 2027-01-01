# STATUS — „Ucieczka przed Sesją”

- **Aktualna faza:** Faza 0 — Inicjalizacja projektu (ukończona)
- **Branch:** `feature/faza-0-inicjalizacja`
- **Silnik:** Unity `6000.7.1f1` (6.7 LTS, 2D URP `17.7.0`), `com.unity.pipeline` `1.2.0`
- **Ostatnia weryfikacja:** Pass — `0` błędów i `0` ostrzeżeń w konsoli Unity 6.7 LTS; scena `Sandbox_Mechanics.unity` zweryfikowana wizualnie; 6 stron GDD w Nuclino uzupełnionych wraz z wzorcem Key Image

## Warstwy fizyki (`TagManager.asset`)
| Indeks | Nazwa | Przeznaczenie |
| :--- | :--- | :--- |
| 6 | `Player` | Student (kolider u stóp, 15–20% wysokości) |
| 7 | `Obstacles` | Ściany i meble statyczne (blokuje `VisionCone2D`) |
| 8 | `Furniture_Pushable` | Ławki, szafki, krzesła obrotowe do taranowania |
| 9 | `Lecturers` | Wykładowcy, doktoranci i Dziekan (Boss) |
| 10 | `CoffeePuddle` | Plamy kawy (`Is Trigger`, zerowe tarcie) |
| 11 | `Collectibles` | Notatki, Ściągi, luźne kubki (`Is Trigger`) |

## Sorting Layers (od spodu do góry)
1. `Default` (ID `0`)
2. `Ground` — podłoga
3. `Walls` — ściany strukturalne (poziome i pionowe 90°)
4. `Walls_Decor` — plakaty UJD, tablice, tabliczki sal
5. `Puddles` — rozlane plamy kawy
6. `Props` — postacie, meble, automaty, znajdźki (Y-Sorting `Custom Axis (0, 1, 0)`)
7. `Effects` — cząsteczki pary, rozbryzgu, papieru
8. `UI_World` — ikony `!`/`?`, wskaźniki interakcji `[E]`

## Gotowe skrypty, sceny i dokumentacja
- Reguły i plan: `AGENTS.md`, `.agents/rules/project-rules.md`, `ROADMAP.md`, `STATUS.md`
- Skille: `pixellab-64`, `unity-topdown-prefab`, `grill-plan`
- Automaty Edytora: `PixelArtAutoImporter.cs`, `ProjectSetupUtility.cs` (z `[NoAutoStaticsCleanup]`)
- Sceny: `Assets/Scenes/Sandbox_Mechanics.unity` (zapisana, `Main Camera` + `PixelPerfectCamera`, `Global Light 2D`, `Sandbox_Floor`)
- GDD Nuclino: 6 stron (`01`–`06`) uzupełnionych + załączony `key_image_style_reference.jpg` na stronie `05`

## Aktualne rezerwacje scen i zadań
| Kto | Zasób / Scena / Zadanie | Status |
| :--- | :--- | :--- |
| Agent (inicjalizacja) | Faza 0: repo, automaty, `Sandbox_Mechanics.unity`, GDD | Ukończona |
| — | `Sandbox_Mechanics.unity`, `Floor_01`–`Floor_03` / pliki `.ldtk` | Wolne |

## Znane problemy
- Brak (`0` błędów i `0` ostrzeżeń kompilacji oraz konsoli Unity).
