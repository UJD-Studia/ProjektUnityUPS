---
name: pixellab-64
description: >-
  Guidelines for generating consistent 64x64 3/4 Top-Down Pixel Art sprites and
  animation sheets with PixelLab MCP for "Ucieczka przed Sesja". Use before
  generating any character, prop, tile, or UI sprite asset.
---

# PixelLab 64x64 — „Ucieczka przed Sesją”

## Obowiązkowe sprawdzenie przed generacją
1. Obejrzyj i użyj jako punktu odniesienia **`Docs/ArtReference/key_image_style_reference.jpg`**.
2. Sprawdź stronę **`05 - Art Style & PixelLab (64x64 3/4 Top-Down)`** w workspace Nuclino (`Game Design Document`), aby utrzymać spójność palety i stylu.

## Parametry wizualne i techniczne
- **Rozmiar bazowy kafelka**: **`64x64 px`** (`Pixels Per Unit = 64`, `Filter Mode = Point`, `Compression = None`).
- **Rzut**: **`high top-down`** (3/4 RPG View na płaskiej siatce prostokątnej **90°**). Zakaz prawdziwej izometrii i ukośnych ścian 45°.
- **Styl**: czysty, kontrastowy **cartoon pixel art 16/32-bit** z wyraźnym czarnym konturem **1–2 px** (`outline: single color black outline`, `#141414`), płaskim / 2-tonowym cieniowaniem (`flat/basic shading`).
- **TWARDY ZAKAZ**: brak zaszumionego ditheringu, brak piaskowej/ziarnistej tekstury, brak miękkich gradientów i brak wypalonych długich cieni kierunkowych (sprajty reagują na światła `Light 2D` przez `Sprite-Lit-Default`).

## Twarda tabela skali — Realna Wysokość Rysunku (Bounding Box)
Kotwica skali **`H`** = zmierzona wysokość nieprzezroczystych pikseli Studenta w `Assets/Art/Characters/Student/student_idle_sheet.png` (klatka `S_0`, `bbox = (20, 15, 43, 63)`): **`H = 48 px`** (`23x48 px` wewnątrz klatki `64x64 px`; pozostałe postacie: Wykładowcy `47–48 px`, Dziekan `52 px`).

| Kategoria assetu | Proporcja do `H` (`48 px`) | Docelowy Bounding Box rysunku | Zalecana kanwa PNG | Uwagi |
| :--- | :--- | :--- | :--- | :--- |
| **Postać (kotwica)** | **`1.00 H`** | `~22–24 × 47–48 px` (Dziekan `~52 px`) | `64x64 px` / klatka | Nie zmieniać istniejących arkuszy postaci |
| **Pojedyncza płytka podłogi** | **`~0.67 H`** (`~0.7 H`) | `32x32 px` (siatka `2x2` w kafelku) | `64x64 px` | Postać ma `~1.5` płytki wzrostu (`PPU = 64` bez zmian) |
| **Ściana frontowa (całość)** | **`~1.75–2.0 H`** | `~84–96 px` widocznej wysokości | `2 × 64x64 px` | `tile_wall_front.png` (dół) + `tile_wall_front_top.png` (góra + przekrój `#141414`) |
| **Drzwi (`tile_door_dean`)** | **`~1.17–1.25 H`** | `~40 × 55–58 px` | `64x64 px` | Wyższe od Studenta, oparte o dolną krawędź `tile_wall_front` |
| **Tablica ogłoszeń (`decor_poster_ujd`)** | **`~0.62 H`** | `~38 × 30 px` | `64x64 px` | Wycentrowana na dolnym pasie kremowego tynku ściany |
| **Automat z kawą / Szafka** | **`~1.15–1.25 H`** (`~1.2–1.3 H`) | `~34–42 × 52–58 px` | `48x64 px` | Automat `36–42 × 54–58 px`, szafka `34–40 × 52–56 px` |
| **Ławka drewniana (`prop_desk_wood`)** | **`~0.60–0.67 H`** wys., **`~1.25–1.30 H`** szer. | `~58–62 × 28–32 px` | `64x40 px` | Sięga Studentowi do pasa, nie do brody |
| **Drobne znajdźki** (kubek, notatki, ściąga) | **`~0.27–0.35 H`** | `~13–16 px` wysokości | `24x24 px` | Czytelny kontur `#141414`, proporcjonalne do dłoni Studenta |

> **OBOWIĄZKOWA WERYFIKACJA BOUNDING BOXU**: Po pobraniu każdego PNG z PixelLab **ZAWSZE** zmierz realny bounding box nieprzezroczystych pikseli w Pythonie (`PIL.Image.getbbox()`), a nie sam rozmiar kanwy. Jeśli rysunek wychodzi poza tabelę, wybierz innego kandydata lub popraw asset przed importem do Unity.

## Zasada warstw ścian 3/4 (pod `Sandbox_Mechanics` i mapy LDtk Fazy 3)
- Dolny pas ściany (`tile_wall_front.png`) oraz ściany boczne (`tile_wall_side.png`) umieszczaj na warstwie **`Walls`** (nad `Puddles`, pod `Props`).
- Górne nakładki ścian za którymi postać może stanąć (`tile_wall_front_top.png` dla filarów i dolnych ścian oraz dolne narożniki `tile_wall_corner_bl/br.png`) umieszczaj na warstwie **`Walls_Top`** (nad `Props`), a ich **kolider kończ na linii początku tynku pod cegłą i czarnym przekrojem** (bez kolidera na górnym czarnym daszku) — dzięki temu postać podchodząca od północy realistycznie chowa nogi i dolną część tułowia za górną krawędzią muru, a stojąc z przodu nie ma ucinanej głowy.

## Oficjalna paleta HEX UJD (wyciągnięta z `key_image_style_reference.jpg`)
- **Kontur / przekrój ścian**: `#141414` (czysty ciemny kontur 1–2 px), `#1F1E24` (ciemne wnęki)
- **Podłoga (gładkie chłodnoszare płytki)**: `#928B79` (baza), `#A29B88` (subtelny brzeg), `#7D7768` (równa fuga siatki 2 px)
- **Ściana frontowa (tynk + cegła)**: `#CDBFAF` (gładki kremowy tynk), `#B8B3B1` (cień tynku), `#B36A46` (jasna cegła), `#9A5139` (bazowa cegła), `#73352F` (cień cegły)
- **Szafka studencka (nasycony niebieski)**: `#4D7EB7` (światło), `#406DA7` (baza), `#3F6193` (cień), `#142547` (ciemny detal)
- **Drewno ławek i drzwi**: `#AB774C` (światło), `#A06C41` (ławka baza), `#9A6343` (drzwi baza), `#744937` (cień), `#4B2C25` / `#341913` (rama/nogi)
- **Automat z kawą / akcenty**: `#694440` / `#836350` (obudowa), `#587296` (niebieski wariant), `#E54848` / `#F5B731` / `#47A856` (kolorowe sloty)
- **Kawa i znajdźki**: `#342012` (plama kawy), `#D8DAE0` (kartki notatek / biały plakat), `#34415C` (niebieski plakat UJD), `#F9F69E` / `#F2EB9C` (żółta ściąga), `#E6B800` (złoty akcent)

## Wybór narzędzia PixelLab (Sprint 2A+)
- Preferuj **`create_image_pro`** (lub `create_image_pro_flash` z `palette` HEX) dla mebli, rekwizytów, drzwi i postaci — unikaj zaszumionego `pixflux`.
- Dla postaci używaj **`create_character_pro_flash`** (`64x64`, `view: "low top-down"`, `template_id: "mannequin"`) i **`animate_character`** wyłącznie dla 5 kierunków (`south`, `south-east`, `east`, `north-east`, `north`).
- **Obrazy referencyjne i stała zasada kotwic stylu (PixelLab API v2)**:
  - **NIE podawaj** całego, przeskalowanego `key_image_style_reference.jpg` jako `style_image` (upscalowany pixel art psuje siatkę pikseli).
  - Dla wszelkich **przyszłych obiektów i postaci niewystępujących na `key_image_style_reference.jpg`** **NIE wycinamy już `.jpg` ani nie wołamy `unzoom_image`** — jako natywny `style_image` (`1x`, bez upscalingu) podajemy bezpośrednio jeden z zatwierdzonych plików z `Assets/Art/Props/` (np. `prop_desk_wood.png`, `prop_coffee_machine.png`) lub `Assets/Art/Characters/` (klatka `S_0` Studenta) razem z jawną paletą HEX (`target_palette` / `palette`) oraz `style_options.color_palette = false` (w `create_image_pro` parametr `style_copy: ["outline", "detail", "shading"]`).
  - Jednorazowy workflow z wycinkiem do `%TEMP%\ups_refs` + `unzoom_image` służy wyłącznie do kalibracji pierwszych kotwic z `key_image_style_reference.jpg` (pamiętając, że wynik `unzoom_image` ma nieprzezroczyste białe tło).
- Dla prostych geometrycznych kafelków podłogi i ścian dopuszczalne jest czyste pikselowe wygładzenie na bazie powyższej palety HEX, aby utrzymać idealną bezszwowość i równe linie fugi 2 px.

## Jednolity standard animacji: 5 kierunków (`5 = 8`)
- Dla każdej ruchomej postaci (Student, Wykładowcy, Doktorant, Dziekan) generuj **5 kierunków**: **`N`, `NE`, `E`, `SE`, `S`**.
- Kierunki **`W`, `NW`, `SW`** realizujemy w Unity/C# przez **`SpriteRenderer.flipX = true`** w ramach `2D Simple Directional Blend Tree`.
- Stosuj ten sam standard dla **wszystkich stanów** ruchu i akcji:
  - `Idle` (np. 2–4 klatki)
  - `Run` (np. 4–8 klatek)
  - `Throw` (rzut kubkiem)
  - `Grab/Catch` (łapanie Studenta / wpisywanie oceny)
  - `Slip` (poślizg na plamie kawy / ogłuszenie)
- **Zakaz siłowego riggingu 2D** dla zwykłych sprajtów Pixel Art (ustalenie z prowadzącym).

## Nazewnictwo, zapis i Git LFS
- Zapisuj wyłącznie zaakceptowane, finalne pliki do:
  - `Assets/Art/Characters/` (postacie i ich animacje)
  - `Assets/Art/Environment/` (kafelki podłogi, ściany, drzwi)
  - `Assets/Art/Props/` (meble, automaty z kawą, kubek, kałuża, notatki, ściągi)
  - `Assets/Art/UI/` (ikony HUD, portrety)
- **Arkusze wieloklatkowe** nazywaj obowiązkowo z sufiksem **`_sheet.png`** (np. `student_run_sheet.png`), aby `PixelArtAutoImporter.cs` automatycznie ustawił `SpriteImportMode.Multiple` i `Pivot = Bottom (0.5, 0)`.
- **Git LFS**: nie commituj odrzuconych, roboczych iteracji PNG do repozytorium (oszczędność limitu miejsca i transferu).
- **Weryfikacja**: po imporcie sprawdź w Inspektorze Unity: `PPU = 64`, `Point`, `Uncompressed`, `Pivot = Bottom`.
