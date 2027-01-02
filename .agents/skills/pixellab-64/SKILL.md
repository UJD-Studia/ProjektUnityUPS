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
- **Rozmiar bazowy kafelka**: **`64x64 px`** (`Pixels Per Unit = 64`, `Filter Mode = Point`, `Compression = None`). Większe meble proporcjonalnie do wzorca: ławka `96x64 px`, automat/szafka `64x96 px`, plama kawy `128x96 px`.
- **Rzut**: **`high top-down`** (3/4 RPG View na płaskiej siatce prostokątnej **90°**). Zakaz prawdziwej izometrii i ukośnych ścian 45°.
- **Styl**: czysty, kontrastowy **cartoon pixel art 16/32-bit** z wyraźnym czarnym konturem **1–2 px** (`outline: single color black outline`, `#141414`), płaskim / 2-tonowym cieniowaniem (`flat/basic shading`).
- **TWARDY ZAKAZ**: brak zaszumionego ditheringu, brak piaskowej/ziarnistej tekstury, brak miękkich gradientów i brak wypalonych długich cieni kierunkowych (sprajty reagują na światła `Light 2D` przez `Sprite-Lit-Default`).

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
- **Obrazy referencyjne (PixelLab API v2)**:
  - **NIE podawaj** całego, przeskalowanego `key_image_style_reference.jpg` jako `style_image` (upscalowany pixel art psuje siatkę pikseli).
  - Wytnij mały kadr pojedynczej postaci do `%TEMP%\ups_refs` i przepuść go przez **`unzoom_image`** (lub użyj natywnego sprajta kotwicy, np. `south` Studenta) — wynik `unzoom_image` jest nieprzezroczysty (białe tło), więc sprawdź wymiary/alfę oraz ustaw **`style_options: { color_palette: false }`** wraz z jawną paletą HEX, gdy wycinek ma tło lub inne kolory.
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
