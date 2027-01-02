# STATUS — „Ucieczka przed Sesją”

- **Aktualna faza:** Faza 2 — Kalibracja skali i głębia 3/4 (`H = 48 px`, `Walls_Top`, QA 4/4 PASS — scalone do `main`)
- **Branch:** `main` (po merge `fix/faza-2-kalibracja-skali`)
- **Silnik:** Unity `6000.7.1f1` (6.7 LTS, 2D URP `17.7.0`), `com.unity.pipeline` `1.2.0`
- **Ostatnia weryfikacja:** Pass — `0` błędów i `0` ostrzeżeń (`groundTruth`), Play Mode QA 4/4 (`Wall_Pillar` tył/przód, `Wall_Bottom` chowanie nóg za `Walls_Top`, rzuty kawą we wszystkie 4 ściany), `Puddles < Walls < Props < Walls_Top`, 4 narożniki + referencyjne meble 3/4 + zrzuty `cua-driver` w Nuclino (`05`)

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
3. `Puddles` — rozlane plamy kawy (zawsze POD ścianami)
4. `Walls` — ściany strukturalne (poziome, pionowe 90° i narożniki)
5. `Walls_Decor` — plakaty UJD, tablice, tabliczki sal
6. `Props` — postacie, meble, automaty, szafki, znajdźki (Y-Sorting `Custom Axis (0, 1, 0)`)
7. `Walls_Top` — górne nakładki `tile_wall_front_top` (filary, dolne ściany, `Corner_BL/BR`) nad `Props`, bez kolidera na górnym czarnym daszku (chowanie nóg postaci za murem w 3/4)
8. `Effects` — cząsteczki pary, rozbryzgu, papieru, lecący kubek
9. `UI_World` — ikony `!`/`?`, wskaźniki interakcji `[E]`

## Gotowe skrypty, sceny i dokumentacja
- Reguły i plan: `AGENTS.md`, `.agents/rules/project-rules.md`, `ROADMAP.md`, `STATUS.md`
- Skille: `pixellab-64`, `unity-topdown-prefab`, `grill-plan`
- Automaty Edytora: `PixelArtAutoImporter.cs` (auto-slicing `64x64` dla `*_sheet.png`), `ProjectSetupUtility.cs`, `Sprint1AGreyboxBuilder.cs`, `Sprint2BCharactersBuilder.cs` (z `[NoAutoStaticsCleanup]`)
- Dane i wejście: `CoffeeGameplayConfig.cs`, `DefaultCoffeeConfig.asset`, `Assets/Settings/PlayerInputActions.inputactions`
- Skrypty Sprint 1A/2B: `PlayerController.cs`, `StudentAnimatorView.cs`, `CaffeineSystem.cs`, `CoffeeProjectile.cs`, `CoffeePuddle.cs`, `CoffeePickup.cs`, `CoffeeVendingMachine.cs`, `PushableFurniture.cs`, `SandboxDebugHUD.cs`
- Prefaby (`Assets/Prefabs/`): `Student` (nowe sprajty + `Student.controller` + `StudentAnimatorView`), `LecturerPatrol_Visual`, `LecturerStrict_Visual`, `DeanBoss_Visual` (gotowe pod Sprint 1B), `CoffeeProjectile`, `CoffeePuddle` (3 warianty `128x96`), `CoffeePickup`, `CoffeeVendingMachine`, `PushableDesk`
- Assety Sprintu 2A/2B + Kalibracja (`H = 48 px`): `Assets/Art/Environment/` (10 PNG `64x64`: podłoga 2×2 `32x32`, `tile_wall_front`, `tile_wall_front_top` `38 px`, `tile_wall_side` `20 px`, 4 narożniki `tl/tr/bl/br`, drzwi `40x56`, tablica `38x30`), `Assets/Art/Props/` (9 PNG: ławka `62x30`, niebieski automat 3/4 `40x58`, niebieska szafka 3/4 `39x55`, znajdźki `24x24`, plamy `128x96`), `Assets/LDtk/Tileset_UJD_64.png` (`640x64`, `10x1`), `Assets/Art/Characters/` (bez zmian)
- Sceny: `Assets/Scenes/Sandbox_Mechanics.unity` (zapisana, pełne 2-kafelkowe ściany `Wall_Top`/`Wall_Bottom`/`Wall_Pillar`, 4 narożniki, `Locker_Blue`, skalibrowane meble i kolidery)
- GDD Nuclino: 6 stron (`01`–`06`) + `sprint_2_scale_calibration_qa_v2.png` na stronie `05`

## Aktualne rezerwacje scen i zadań
| Kto | Zasób / Scena / Zadanie | Status |
| :--- | :--- | :--- |
| Agent (inicjalizacja) | Faza 0: repo, automaty, `Sandbox_Mechanics.unity`, GDD | Ukończona |
| Agent (Sprint 1A) | `Sandbox_Mechanics.unity`, Student i Gospodarka Kofeinowa (Greybox) | Ukończona |
| Agent (Sprint 2A) | `Sandbox_Mechanics.unity`, Środowisko 64x64, Meble i Rekwizyty | Ukończona |
| Agent (Sprint 2B) | `Sandbox_Mechanics.unity`, `Student.prefab` (Postacie 64x64 5=8 i animacje) | Ukończona |
| Agent (Kalibracja skali) | `SKILL.md`, `Assets/Art/{Environment,Props}`, `Tileset_UJD_64`, prefaby i `Sandbox_Mechanics.unity` | Ukończona |
| — | `Sandbox_Mechanics.unity`, `Student.prefab`, `Floor_01`–`Floor_03` / pliki `.ldtk` | Wolne |

## Znane problemy
- Brak (`0` błędów i `0` ostrzeżeń kompilacji oraz konsoli Unity).
