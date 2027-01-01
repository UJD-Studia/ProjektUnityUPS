---
name: grill-plan
description: >-
  Critical edge-case analysis procedure for /plan mode in "Ucieczka przed Sesja".
  Use before writing code or modifying scenes to surface 3-5 concrete design
  questions and define Pass/Fail criteria.
---

# Grill Plan — Procedura dla trybu `/plan`

## Zasada naczelna
- W trybie `/plan` **nie edytuj plików ani scen Unity**. Zadawaj pytania, analizuj ryzyka i przygotuj konkretny plan z kryteriami weryfikacji.

## Checklista kontekstu
1. Przeczytaj `AGENTS.md` i aktualny `STATUS.md` (sprawdź rezerwacje scen i gotowe systemy).
2. Sprawdź powiązaną stronę GDD w Nuclino (`01`–`06`), aby nie złamać ustaleń z briefu i z prowadzącym.

## Obszary analizy przypadków brzegowych
- **Fizyka 2D (`Gravity Scale = 0`)**: poślizg na `CoffeePuddle`, kolizje z `Furniture_Pushable`, zakleszczenie obiektów w narożnikach lub wąskich przejściach 1–2 kafelki.
- **Gospodarka Kofeinowa**: co przy `maxCoffee = 3`, pustym automacie, przerwaniu wydawania kawy lub jednoczesnym rzucie/piciu w tym samym frame'ie.
- **AI i oświetlenie**: synchronizacja `VisionCone2D` z latarką `Light 2D` i `Shadow Caster 2D` (czy wróg nie widzi przez ściany/przesuwane meble), aktualizacja `NavMeshPlus` po przesunięciu barykady.
- **System „3 Terminów”**: interakcja między `GradingCooldown` (`2.5 s`) a nietykalnością Studenta (`2 s`), podwójne złapanie przez dwóch wykładowców, wyzerowanie zegara `00:00` w chwili wejścia do Dziekanatu.
- **Dynamiczny timer (`DynamicTimerCalculator.cs`)**: nieosiągalna Notatka na `NavMeshPlus`, liczba wylosowanych Notatek `N <= 8` dla dokładnego TSP, powtarzalność/sprawiedliwość bufora skradankowego.
- **Git & Git LFS**: ryzyko konfliktu na scenach `.unity`/`.ldtk`, rozmiar nowych binariów.

## Format odpowiedzi
1. Wskaż krótko założenia z `AGENTS.md` / GDD.
2. Zadaj **3–5 konkretnych pytań** o przypadki brzegowe — do każdego podaj rekomendowaną odpowiedź domyślną.
3. Po odpowiedzi użytkownika sformułuj plan krok po kroku z jednoznacznym kryterium **Pass/Fail** (w tym `0` błędów w konsoli Unity i aktualizacja `STATUS.md` / `ROADMAP.md`).
