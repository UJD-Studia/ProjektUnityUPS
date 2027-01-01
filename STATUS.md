# STATUS — „Ucieczka przed Sesją”

- **Aktualna faza:** Faza 2 — Sprint 2A: Środowisko 64x64, Meble i Rekwizyty (ukończony)
- **Branch:** `feature/faza-2a-art-env-props`
- **Silnik:** Unity `6000.7.1f1` (6.7 LTS, 2D URP `17.7.0`), `com.unity.pipeline` `1.2.0`
- **Ostatnia weryfikacja:** Pass — `0` błędów w konsoli Unity 6.7 LTS (stare wpisy ostrzeżeń `UAL0010`/`UAL0013` dla `ProjectSetupUtility.cs`, który ma już `[NoAutoStaticsCleanup]`); podmienione prefaby i `Sandbox_Mechanics.unity` zweryfikowane zrzutem kontrolnym `cua-driver` + załączone w Nuclino (`05`)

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
- Automaty Edytora: `PixelArtAutoImporter.cs`, `ProjectSetupUtility.cs`, `Sprint1AGreyboxBuilder.cs` (z `[NoAutoStaticsCleanup]`)
- Dane i wejście: `CoffeeGameplayConfig.cs`, `DefaultCoffeeConfig.asset`, `Assets/Settings/PlayerInputActions.inputactions`
- Skrypty Sprint 1A: `PlayerController.cs`, `CaffeineSystem.cs`, `CoffeeProjectile.cs`, `CoffeePuddle.cs`, `CoffeePickup.cs`, `CoffeeVendingMachine.cs`, `PushableFurniture.cs`, `SandboxDebugHUD.cs`
- Prefaby (`Assets/Prefabs/`): `Student` (placeholder do Sprintu 2B), `CoffeeProjectile`, `CoffeePuddle` (3 warianty `128x96`), `CoffeePickup`, `CoffeeVendingMachine`, `PushableDesk` (wszystkie z finalnymi sprajtami Sprintu 2A, dzieckiem `Visual`, `Sprite-Lit-Default`, Pivot Bottom)
- Assety Sprintu 2A: `Assets/Art/Environment/` (5 PNG `64x64`), `Assets/Art/Props/` (9 PNG: 6× `64x64` + 3× `128x96` plamy kawy), `Assets/LDtk/Tileset_UJD_64.png` (`320x64`)
- Sceny: `Assets/Scenes/Sandbox_Mechanics.unity` (zapisana, nowe kafelki podłogi/ścian, `Decor_Poster_UJD`, `CM_StudentCamera` + `CinemachineImpulseListener`, `SandboxDebugHUD`)
- GDD Nuclino: 6 stron (`01`–`06`) uzupełnionych + załączony `key_image_style_reference.jpg` oraz `sprint_2a_sandbox_qa.png` na stronie `05`

## Aktualne rezerwacje scen i zadań
| Kto | Zasób / Scena / Zadanie | Status |
| :--- | :--- | :--- |
| Agent (inicjalizacja) | Faza 0: repo, automaty, `Sandbox_Mechanics.unity`, GDD | Ukończona |
| Agent (Sprint 1A) | `Sandbox_Mechanics.unity`, Student i Gospodarka Kofeinowa (Greybox) | Ukończona |
| Agent (Sprint 2A) | `Sandbox_Mechanics.unity`, Środowisko 64x64, Meble i Rekwizyty | Ukończona |
| — | `Sandbox_Mechanics.unity`, `Floor_01`–`Floor_03` / pliki `.ldtk` | Wolne |

## Znane problemy
- Brak (`0` błędów i `0` ostrzeżeń kompilacji oraz konsoli Unity).
