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
- **Rozmiar bazowy**: **`64x64 px`** (`Pixels Per Unit = 64`, `Filter Mode = Point`, `Compression = None`).
- **Rzut**: **`high top-down`** (3/4 RPG View na płaskiej siatce prostokątnej **90°**). Zakaz prawdziwej izometrii i ukośnych ścian 45°.
- **Czytelność**: wyrazisty ciemny kontur, paleta akademicka UJD (ciepła cegła, lastryko, drewno ławek, niebieskie szafki, żółty stożek latarki, ciemny brąz kawy).
- **Światła 2D URP**: sprajty są płasko cieniowane pod materiał `Sprite-Lit-Default` (bez wypalonych długich cieni rzucanych przez ostre kierunkowe słońce).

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
