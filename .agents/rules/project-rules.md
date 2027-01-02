# AGENTS.md — „Ucieczka przed Sesją”

## 1. Kontekst projektu i źródła
- **Tytuł**: „Ucieczka przed Sesją” — zręcznościowa gra akcji 2D Top-Down z elementami skradanki (Action / Stealth-Survival), Singleplayer 100% Offline.
- **Uczelnia / przedmiot**: UJD Częstochowa (WNSPT), *Programowanie gier komputerowych* (`07-1-1-05-IO-PGK-L`), prowadzący: **mgr Marcin Puchalski**, termin końca semestru: **26.01.2027**.
- **Technologia**: **Unity 6.7 LTS (`6000.7.1f1`, szablon 2D URP)**, język **C#**, kod modułowy ze zwięzłymi komentarzami w języku polskim (pod obronę na zaliczeniu, aby każdy członek zespołu rozumiał dowolny skrypt).
- **Źródła poza `Assets/`** (niepodlegające importerowi Unity):
  - `Docs/programowanie_gier_komputerowych_brief.pdf` — oficjalny brief i wizualizacje.
  - `Docs/podsumowanie_konwersacji_o_grze_ups_brief.txt` — ustalenia z prowadzącym.
  - `Docs/ArtReference/key_image_style_reference.jpg` — **obowiązkowy wzorzec stylu Key Image dla PixelLab MCP**.

## 2. Zespół, GitHub Flow i Git LFS
- **Zespół**: **Patryk Komór** i **Artur Zatoń**. Zakresy zadań są elastyczne — każdy może realizować dowolne zadanie z `ROADMAP.md` (assety, mapy LDtk, programowanie C#).
- **GitHub Flow**: praca wyłącznie na branchach `feature/...` -> PR do `main`. Nie rób `git push` bez wyraźnej akceptacji użytkownika.
- **Złota zasada antykonfliktowa**: nigdy nie edytujemy wspólnie tej samej sceny `.unity` ani tego samego pliku `.ldtk` w tym samym czasie. Przed rozpoczęciem pracy nad sceną/mapą wpisujemy rezerwację w `STATUS.md`.
- **Prefaby i sceny**: wszystkie obiekty rozgrywki budujemy jako niezależne **Prefaby** (`Assets/Prefabs/`). Izolowane testy mechanik wykonujemy w `Assets/Scenes/Sandbox_Mechanics.unity`, a docelowe piętra w osobnych scenach (`Floor_01`–`Floor_03`, opcjonalnie `Floor_04`–`Floor_05`).
- **Git LFS (`.gitattributes`)**: repozytorium śledzi pliki binarne (`.png`, `.jpg`, `.wav`, `.ogg`, `.mp3`, `.pdf`, `.ttf`, `.otf` i inne) przez `git-lfs`.
  - Nie modyfikuj ani nie usuwaj istniejących reguł w `.gitattributes`.
  - Przed dodaniem nowego ciężkiego formatu binarnego spoza listy dodaj go przez `git lfs track`.
  - Nie commituj odrzuconych, roboczych iteracji grafik i audio, aby oszczędzać darmowy limit miejsca i transferu Git LFS na GitHubie.
- **GitHub CLI (`gh`) i Releases**: po uzyskaniu wyraźnej akceptacji użytkownika na publikację zmian zawsze używaj `gh` (`git push` -> `gh pr create --fill` -> `gh pr merge --merge --delete-branch` -> powrót na zaktualizowany `main`). Codzienną pracę prowadzimy wyłącznie przez branche i PR; GitHub Releases (`gh release create` z buildem `.zip`) tworzymy dopiero na prośbę użytkownika dla grywalnych kamieni milowych (`v0.9.0-beta` po Fazie 3 oraz finalny `v1.0.0` w Fazie 5).

## 3. Sterowanie, Gospodarka Kofeinowa i warunki przegranej
- **Sterowanie** (New Input System):
  - `WASD` / strzałki — ruch 8-kierunkowy.
  - Kursor myszy — celowanie 360° niezależne od ruchu (rzut za siebie podczas biegu).
  - `LPM` — rzut kubkiem kawy w stronę kursora.
  - `PPM` lub `Spacja` — wypicie kawy.
  - `E` — interakcja z automatem z kawą.
  - Zbieranie **Notatek**, **Ściąg** i **luźnych kubków** odbywa się automatycznie przez kolider `Is Trigger`.
- **Gospodarka Kofeinowa**:
  - Źródła: luźne kubki na mapie oraz interaktywne automaty z kawą (ograniczony zapas `2–3` kubki na automat, krótki czas wydania).
  - Start na piętrze z `1` kubkiem, limit ekwipunku `maxCoffee = 3` (parametr w `ScriptableObject`).
  - Brak kary za niewykorzystaną kawę — na koniec piętra doliczany jest bonus **`+50 pkt` / kubek**.
- **System „3 Terminów”** (`1. Termin -> Poprawka -> Komis / Game Over`, 3 szanse na piętro):
  - Złapanie zabiera `1` Termin oraz bonus **„Bez poprawki”**.
  - Wykładowca wchodzi na **`2.5 s`** w cooldown (`GradingCooldown` — „wpisuje ocenę”).
  - Student otrzymuje lekkie odepchnięcie i **`2 s`** nietykalności (miganie).
  - Utrata 3. Terminu lub dojście zegara `CZAS DO USOS` do `00:00` oznacza natychmiastową przegraną etapu.
- **Dynamiczny limit czasu USOS (`DynamicTimerCalculator.cs`)**:
  - Przy starcie piętra (obsługując losowanie Notatek z puli punktów spawnu) liczy dystans po realnych ścieżkach `NavMeshPlus` (`NavMesh.CalculatePath`).
  - Rozwiązuje dokładny **TSP** (dla `N <= 8`) dla trasy `Start -> Notatki -> Dziekanat`.
  - Dolicza bufor skradankowy za przecięcia trasy ze strefami patroli wykładowców i mnoży wynik przez współczynnik trudności piętra z `ScriptableObject`.

## 4. Standardy techniczne Unity 6
- Wyłącznie **New Input System** (brak `UnityEngine.Input`).
- Wszystkie `Rigidbody2D` postaci i przesuwanych mebli: `Gravity Scale = 0`, zamrożona rotacja `Z`, `Interpolate` dla obiektów ruchomych.
- Parametry balansu, limity i konfiguracje poziomów przechowujemy w **`ScriptableObjects`** (`Assets/Scripts/Data/`).
- Separacja logiki od widoku (komponenty gameplayu niezależne od animacji/UI/audio).
- Buforowanie referencji w `Awake()` — **zakaz `GetComponent` / `Find` w `Update` i `FixedUpdate`**.
- Stałe warstwy fizyki (Layers 6–11): `Player`, `Obstacles`, `Furniture_Pushable`, `Lecturers`, `CoffeePuddle`, `Collectibles`.

## 5. Standardy graficzne 3/4 Top-Down i oświetlenie 2D URP
- **Perspektywa**: widok **3/4 Top-Down** na płaskiej siatce prostokątnej **90°** (zakaz prawdziwej izometrii i ukośnych ścian 45°).
- **Parametry sprajtów**: baza **`64x64 px`**, `Pixels Per Unit = 64`, `Filter Mode = Point (no filter)`, `Compression = None`, `Sprite Pivot = Bottom (0.5, 0)`, `Sprite Sort Point = Pivot`, materiał **`Sprite-Lit-Default`** (reakcja na światła 2D URP).
- **Y-Sorting (2D Renderer URP)**: `Transparency Sort Mode = Custom Axis (0, 1, 0)`.
- **Sorting Layers** (od spodu): `Default`, `Ground`, `Puddles`, `Walls`, `Walls_Decor`, `Props`, `Walls_Top`, `Effects`, `UI_World` (`tile_wall_front` na `Walls`, górne nakładki `tile_wall_front_top` i dolne narożniki na `Walls_Top` bez kolidera na górnym czarnym daszku).
- **Kolidery 3/4**: `BoxCollider2D` / `CapsuleCollider2D` postaci i mebli wyłącznie na **dolnych 15–20% wysokości** (u podstawy/stóp), aby postać mogła chować się za meblami od góry.
- **Ciemny poziom (Poziom 2 — awaria zasilania)**:
  - Niskie `Global Light 2D`.
  - Osobiste światło `Light 2D` (Spot 360°, zasięg kilku metrów) wokół Studenta.
  - Latarki wykładowców jako `Light 2D` (Spot z cieniami) zsynchronizowane z kątem i zasięgiem `VisionCone2D`.
  - `Shadow Caster 2D` na ścianach.
- **Animacje postaci (`5 = 8`)**:
  - Jednolita animacja poklatkowa z **PixelLab MCP** w **5 kierunkach** (`N, NE, E, SE, S` + `SpriteRenderer.flipX = true` w C# dla `W, NW, SW` -> `2D Simple Directional Blend Tree`).
  - Dotyczy wszystkich stanów: `Idle`, `Run`, `Throw`, `Grab/Catch`, `Slip` (arkusze z sufiksem `_sheet.png`).
  - Wzorzec stylu: **`Docs/ArtReference/key_image_style_reference.jpg`**.
  - **Brak siłowego riggingu 2D dla zwykłych sprajtów** (ustalenie z prowadzącym; opcjonalny rigging wyłącznie dla kamery CCTV, ramion Bossa lub portretu UI).

## 6. Reguły użycia narzędzi i debugowania
- **Tryb `/plan`**: tylko analiza przypadków brzegowych, pytania i plan — zero edycji plików lub scen.
- **Operacje Unity**: sceny, prefaby, ustawienia projektu i konsolę obsługuj wyłącznie przez **`Unity CLI` (`com.unity.pipeline`)** oraz **`unity-mcp`**. Zakaz ręcznej edycji surowego YAML-a w `.unity` i `.prefab`.
- **`cua-driver`**: wyłącznie do celowanych wizualnych testów QA (zrzuty Game View, weryfikacja Y-Sortingu, świateł 2D i HUD) lub zewnętrznych okien bez MCP (LDtk, przeglądarka). Jest zgoda na chwilowe przejęcie fokusu okna Unity i krótkie serie testowe w Play Mode.
  - **BEZWZGLĘDNY ZAKAZ** klikania i obsługiwania okna samego Antigravity oraz otwierania nowych konwersacji przez `cua-driver`.
- **Walidacja po każdym zadaniu**: test Pass/Fail (`0` błędów kompilacji i `0` błędów w konsoli Unity) oraz aktualizacja `STATUS.md` i `ROADMAP.md`.
- **Automatyczne QA wizualno-kolizyjne (`Unity CLI` + `cua-driver`)**: przy każdym sprincie zmieniającym scenę, kolizje, warstwy lub mechaniki ruchu agent **MUSI** przed zgłoszeniem gotowości przejść w Play Mode (przez `Unity CLI` lub tymczasowy skrypt testowy usuwany przed commitem) po kluczowych punktach kolizji (wszystkie 4 ściany, przód i tył przeszkód, interakcje), zrobić zrzuty `cua-driver` / `capture game_view` w tych punktach i krytycznie sprawdzić je pod kątem clippingu, sortowania warstw oraz nachodzenia grafik.
- **Debugowanie oparte na faktach**: najpierw odczytaj pełny log z konsoli Unity lub stan obiektu przez `unity-mcp` / `Unity CLI`, postaw jedną konkretną hipotezę, wprowadź minimalną poprawkę i zweryfikuj ponownym testem — zamiast zgadywać i przepisywać całe klasy.
- **Nuclino MCP (tekst i pliki binarne)**: aktualizuj maksymalnie `1` stronę na pojedyncze wywołanie (`update_item` dla pełnej treści/tytułu lub `edit_item_content` dla drobnych poprawek), używając zwięzłego i czystego Markdownu. Do przesyłania lokalnych plików/obrazków z dysku (w tym przyszłych zrzutów QA) **ZAWSZE** używaj oficjalnego 2-etapowego przepływu bez Base64 w JSON: `create_file_upload` -> bezpośredni binarny upload z dysku w terminalu (`curl.exe` lub PowerShell) -> `complete_file_upload`. Narzędzia `upload_file` używaj wyłącznie dla publicznych adresów URL.
- **Unity 6.7 LTS (`NoAutoStaticsCleanup`)**: w klasach posiadających pola statyczne dodawaj atrybut `[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]` (lub unikaj zbędnych pól statycznych), aby utrzymywać `0` ostrzeżeń `UAL0010` / `UAL0013`.
