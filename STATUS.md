# STATUS — „Ucieczka przed Sesją”

- **Aktualna faza:** Faza 2 — Sprint 2B: Postacie 64x64 (5=8), Animacje i Podmiana Studenta (ukończony lokalnie, czeka na ocenę)
- **Branch:** `feature/faza-2b-art-characters`
- **Silnik:** Unity `6000.7.1f1` (6.7 LTS, 2D URP `17.7.0`), `com.unity.pipeline` `1.2.0`
- **Ostatnia weryfikacja:** Pass — `0` błędów i `0` ostrzeżeń w konsoli Unity 6.7 LTS (`groundTruth`), wszystkie 12 arkuszy `*_sheet.png` pocięte `64x64` (`20` sprajtów/arkusz, `Pivot Bottom`), test animacji Studenta w Play Mode (lewo `flipX=True`, prawo `flipX=False`, rzut `Throw`) + zrzut `cua-driver` + podglądy w Nuclino (`05`)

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
- Automaty Edytora: `PixelArtAutoImporter.cs` (auto-slicing `64x64` dla `*_sheet.png`), `ProjectSetupUtility.cs`, `Sprint1AGreyboxBuilder.cs`, `Sprint2BCharactersBuilder.cs` (z `[NoAutoStaticsCleanup]`)
- Dane i wejście: `CoffeeGameplayConfig.cs`, `DefaultCoffeeConfig.asset`, `Assets/Settings/PlayerInputActions.inputactions`
- Skrypty Sprint 1A/2B: `PlayerController.cs`, `StudentAnimatorView.cs`, `CaffeineSystem.cs`, `CoffeeProjectile.cs`, `CoffeePuddle.cs`, `CoffeePickup.cs`, `CoffeeVendingMachine.cs`, `PushableFurniture.cs`, `SandboxDebugHUD.cs`
- Prefaby (`Assets/Prefabs/`): `Student` (nowe sprajty + `Student.controller` + `StudentAnimatorView`), `LecturerPatrol_Visual`, `LecturerStrict_Visual`, `DeanBoss_Visual` (gotowe pod Sprint 1B), `CoffeeProjectile`, `CoffeePuddle` (3 warianty `128x96`), `CoffeePickup`, `CoffeeVendingMachine`, `PushableDesk`
- Assety Sprintu 2A/2B: `Assets/Art/Environment/` (5 PNG `64x64`), `Assets/Art/Props/` (9 PNG), `Assets/LDtk/Tileset_UJD_64.png` (`320x64`), `Assets/Art/Characters/{Student,LecturerPatrol,LecturerStrict,DeanBoss}/` (12 arkuszy `*_sheet.png` `256x320`, `20` klatek `64x64`), `Assets/Animations/` (60 klipów `.anim` + 4 `AnimatorController`y 5=8)
- Sceny: `Assets/Scenes/Sandbox_Mechanics.unity` (zapisana, nowy Student 64x64 5=8, kafelki podłogi/ścian, `Decor_Poster_UJD`, `CM_StudentCamera` + `CinemachineImpulseListener`, `SandboxDebugHUD`)
- GDD Nuclino: 6 stron (`01`–`06`) uzupełnionych + załączone `key_image_style_reference.jpg`, `sprint_2a_sandbox_qa_v2.png`, `sprint_2b_characters_lineup.png`, `sprint_2b_sandbox_qa.png` na stronie `05`

## Aktualne rezerwacje scen i zadań
| Kto | Zasób / Scena / Zadanie | Status |
| :--- | :--- | :--- |
| Agent (inicjalizacja) | Faza 0: repo, automaty, `Sandbox_Mechanics.unity`, GDD | Ukończona |
| Agent (Sprint 1A) | `Sandbox_Mechanics.unity`, Student i Gospodarka Kofeinowa (Greybox) | Ukończona |
| Agent (Sprint 2A) | `Sandbox_Mechanics.unity`, Środowisko 64x64, Meble i Rekwizyty | Ukończona |
| Agent (Sprint 2B) | `Sandbox_Mechanics.unity`, `Student.prefab` (Postacie 64x64 5=8 i animacje) | Ukończona |
| — | `Sandbox_Mechanics.unity`, `Student.prefab`, `Floor_01`–`Floor_03` / pliki `.ldtk` | Wolne |

## Znane problemy
- Brak (`0` błędów i `0` ostrzeżeń kompilacji oraz konsoli Unity).
