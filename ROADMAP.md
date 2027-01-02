# ROADMAP — „Ucieczka przed Sesją”

> **Termin końca semestru:** `26.01.2027` (UJD Częstochowa, *Programowanie gier komputerowych*, mgr Marcin Puchalski)  
> **Zespół:** Patryk Komór, Artur Zatoń — zadania realizowane są **elastycznie** (bez sztywnego przypisania na stałe do nazwisk). Przed podjęciem pracy nad sceną `.unity` lub plikiem `.ldtk` należy wpisać rezerwację w `STATUS.md`.

---

## Faza 0: Inicjalizacja repozytorium, reguł, automatów i GDD
- [x] Utworzyć branch Git `feature/faza-0-inicjalizacja` (z zachowaniem istniejącego `.gitattributes` dla Git LFS).
- [x] Utworzyć `AGENTS.md` oraz identyczną kopię `.agents/rules/project-rules.md` (< 145 linii).
- [x] Utworzyć `ROADMAP.md` oraz `STATUS.md` (max 70 linii, warstwy fizyki 6–11 i Sorting Layers).
- [x] Utworzyć skille w `.agents/skills/`: `pixellab-64`, `unity-topdown-prefab`, `grill-plan`.
- [x] Utworzyć strukturę katalogów w `Assets/` (`Scripts/*`, `Prefabs`, `Art/*`, `Audio/*`, `Scenes`, `LDtk`, `Editor`).
- [x] Napisać i uruchomić `PixelArtAutoImporter.cs` oraz `ProjectSetupUtility.cs` (ForceText, Layers 6–11, Sorting Layers, Y-Sorting `(0, 1, 0)`, scena `Sandbox_Mechanics.unity` z `PixelPerfectCamera` 640x360 PPU=64 i `Global Light 2D`).
- [x] Utworzyć / zaktualizować 6 stron GDD w Nuclino i załączyć `Docs/ArtReference/key_image_style_reference.jpg` na stronie `05 - Art Style & PixelLab`.
- [x] Zweryfikować `0` błędów kompilacji i konsoli w Unity oraz zrobić zrzut kontrolny `Sandbox_Mechanics.unity`.

---

## Faza 1: Greybox Core Loop (`Sandbox_Mechanics.unity`)
- [x] Ruch 8-kierunkowy Studenta (`WASD`/strzałki, New Input System, `Rigidbody2D` z `Gravity Scale = 0`) + celowanie kursorem myszy 360° (niezależne od kierunku biegu).
- [x] Gospodarka Kofeinowa — `ScriptableObject` z parametrami balansu (`maxCoffee = 3`, start z `1` kubkiem, bonus `+50 pkt`/kubek).
- [x] Automatyczne zbieranie luźnych kubków kawy przez kolider `Is Trigger`.
- [x] Interaktywne automaty z kawą (`E`, ograniczony zapas `2–3` kubki na automat, krótki czas wydania).
- [x] Wypicie kawy (`PPM` lub `Spacja`): boost prędkości + taranowanie `Furniture_Pushable` + wzrost paska Stresu i `Cinemachine Impulse` (efekt przedawkowania).
- [x] Rzut kubkiem (`LPM` w stronę kursora): pocisk + rozbicie -> `CoffeePuddle` (strefa zerowego tarcia).
- [ ] AI Wykładowcy — Maszyna Stanów (FSM): `Patrol`, `Investigate`, `Chase`, `Slipping`, `Stunned`, `GradingCooldown`.
- [ ] `VisionCone2D` z raycastem na warstwie `Obstacles` oraz nawigacja `NavMeshPlus` 2D.
- [ ] Fizyka poślizgu wykładowcy na `CoffeePuddle`: utrata przyczepności, wektor pędu, odbicie od ściany/mebla -> ogłuszenie (`Stunned`).
- [ ] System „3 Terminów” (`1. Termin -> Poprawka -> Komis/Game Over`): nietykalność Studenta `2 s` (miganie) + odepchnięcie, cooldown wykładowcy `2.5 s` (`GradingCooldown`), utrata bonusu „Bez poprawki”.
- [ ] Automatyczne zbieranie Notatek i Ściąg (`Is Trigger`) + otwieranie drzwi do Dziekanatu po zebraniu kompletu Notatek.
- [ ] `GameManager` (stany: Menu, Playing, Paused, LevelComplete, GameOver) oraz warunki przegranej (3. Termin lub `CZAS DO USOS == 00:00`).
- [ ] Konfiguracja `Light 2D` dla trybu ciemnego (niskie `Global Light 2D`, osobiste światło Studenta 360°, latarki Spot wykładowców zsynchronizowane z `VisionCone2D`, `Shadow Caster 2D` na ścianach).
- [ ] `DynamicTimerCalculator.cs`: losowanie Notatek z puli punktów spawnu + realne ścieżki `NavMesh.CalculatePath` + dokładny TSP (`N <= 8`) + bufor skradankowy za strefy patroli + mnożnik trudności z `ScriptableObject`.

---

## Faza 2: Fabryka Assetów i Audio
- [x] Uzupełnienie strony `05 - Art Style & PixelLab` w Nuclino o paletę kolorów, listy assetów i karty referencyjne.
- [x] Spójne sprajty 64x64 z PixelLab MCP (wzorzec: `Docs/ArtReference/key_image_style_reference.jpg`, jednolity standard 5 kierunków `5 = 8` dla `Idle`, `Run`/`Walk`, `Throw`, `Slip`):
  - [x] Student (arkusze `*_sheet.png`: `idle`, `run`, `throw`).
  - [x] Wykładowca Patrolujący i Wykładowca Srogi (arkusze `*_sheet.png`: `idle`, `walk`, `slip`).
  - [x] Boss: Dziekan (arkusze `*_sheet.png`: `idle`, `walk`, `slip`).
- [x] Kafelki UJD (podłoga 2×2 `32x32`, dwukafelkowa ściana frontowa 90° `tile_wall_front` + `tile_wall_front_top` `38 px`, smukłe ściany pionowe `20 px`, 4 czyste narożniki `tl/tr/bl/br`, drzwi `40x56`, tablica ogłoszeń `38x30`, `Tileset_UJD_64.png` `640x64` `10x1`).
- [x] Meble i rekwizyty (`Props`) skalibrowane do kotwicy Studenta `H = 48 px` na wzorcu `key_image_style_reference.jpg`: ławka (`64x40`, rys. `62x30`), niebieski automat 3/4 (`48x64`, rys. `40x58`), niebieska szafka 3/4 (`48x64`, rys. `39x55`), kubek/notatki/ściąga (`24x24`, rys. `15–16 px`), plamy kawy (`128x96`, prefab `0.85`).
- [x] Automatyczna budowa `2D Simple Directional Blend Trees` i kontrolerów `Animator` (`Student`, `LecturerPatrol`, `LecturerStrict`, `DeanBoss` + `StudentAnimatorView.cs`).
- [ ] Systemy cząsteczkowe: para znad kawy, rozbryzg kubka, drobiny papieru, efekt przedawkowania/stresu.
- [ ] Efekty dźwiękowe z ElevenLabs MCP (kroki, rzut i tłuczenie kubka, poślizg, alarm wykrycia, wydanie kawy z automatu, wpis oceny, zebranie notatki/ściągi).
- [ ] Dynamiczna muzyka tła reagująca na stan pościgu / presję czasu USOS.

---

## Faza 3: Poziomy LDtk (3 obowiązkowe piętra)
- [ ] Konfiguracja projektu LDtk (siatka 64x64 px, 90°, eksport kolizji, warstwy: `Ground`, `Walls`, `Walls_Decor`, `Puddles`, `Props`).
- [ ] **Poziom 1 (`Floor_01` — Parter: Szatnia i Bufet)**: jasne oświetlenie wprowadzające, nauka sterowania, automatów, zbierania notatek i rzutu kawą.
- [ ] **Poziom 2 (`Floor_02` — 1. Piętro: Laboratoria Komputerowe)**: tryb ciemny / awaria zasilania — niskie `Global Light 2D`, osobiste światło Studenta, wykładowcy z latarkami `Light 2D` zsynchronizowanymi z `VisionCone2D`, `Shadow Caster 2D` na ścianach, wąskie przejścia i meble do barykadowania.
- [ ] **Poziom 3 (`Floor_03` — 2. Piętro: Aula Wykładowa i Gabinet Dziekana)**: rozbudowany układ, doktoranci + Dziekan jako Boss pilnujący wyjścia.
- [ ] Import LDtk (`com.cammin.ldtkunity`) z kolizjami `CompositeCollider2D`, automatycznym wypiekiem `NavMeshPlus`, pulą punktów spawnu Notatek pod `DynamicTimerCalculator` i płynnymi przejściami między scenami.

---

## Faza 4: UI, Ranking i Polish
- [ ] HUD w stylu z briefu (`NOTATKI`, `KAWA`, `STRES`, `TERMINY`, `CZAS DO USOS`, `PUNKTY`) z animacjami `DOTween`.
- [ ] Menu główne, ekran pauzy, ekran ukończenia piętra, Game Over („Komis / Warunek!”) i ekran zwycięstwa.
- [ ] Lokalna „Lista Stypendialna” zapisywana w JSON (nick / nr albumu, punkty za czas, Ściągi, bonus `+50 pkt` za niewykorzystaną kawę oraz bonus „Bez poprawki”).
- [ ] *(Opcjonalnie)* Piętra 4–5 (`Floor_04`, `Floor_05`).
- [ ] *(Opcjonalnie)* Prosty 2D Rigging na portrecie Dziekana w UI, kamerze CCTV lub mechanicznych ramionach Bossa.

---

## Faza 5: QA, Build i Obrona
- [ ] Wizualne testy QA w Play Mode (`cua-driver` + `unity-mcp`): Y-Sorting, oświetlenie 2D na `Floor_02`, czytelność HUD i animacje.
- [ ] Testy automatyczne w Unity Test Framework (w tym testy jednostkowe dla `DynamicTimerCalculator` — ścieżki, dokładny TSP, bufor patroli).
- [ ] Finalny build Windows `.exe` i test działania 100% offline.
- [ ] Wygenerowanie `OBRONA_SCIAGA.md` opisującego architekturę każdego skryptu C# pod pytania prowadzącego na zaliczeniu.
