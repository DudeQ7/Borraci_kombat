# Borraci Kombat

Gra tworzona jako projekt zaliczeniowy w ramach przedmiotu **Programowanie Multimediów**.
Dwuosobowa bijatyka 3D na jednej klawiaturze: dwóch zawodników, pasek życia, odliczanie czasu rundy i ekran wyniku z restartem.

# ![Unity 6000.6.4f1](https://img.shields.io/badge/UNITY-6000.6.4f1-FF0099?style=for-the-badge&logo=unity&logoColor=white)

## Informacje o projekcie

| Element | Wartość |
|---------|---------|
| Silnik  | Unity `6000.6.4f1` (URP) |
| Wejście | Input System (`FighterControls.inputactions`) |
| UI      | uGUI + TextMeshPro, font Press Start 2P |
| Typ     | Gra (projekt zaliczeniowy) |

## Wymagania

- Unity Hub
- Unity Editor w wersji **6000.6.4f1**

## Uruchomienie

1. Sklonuj repozytorium:
   ```bash
   git clone git@github.com:DudeQ7/Borraci_kombat.git (SSH)
   git clone https://github.com/DudeQ7/Borraci_kombat.git (HTTPS)
   ```
2. Otwórz Unity Hub i wybierz **Add → Add project from disk**.
3. Wskaż folder sklonowanego projektu.
4. Otwórz projekt w Unity Editor w wersji `6000.6.4f1`.
5. Otwórz scenę `Assets/Scenes/MainMenu.unity` (menu startowe) albo `Assets/Scenes/Główna_scena.unity` (sama arena) i naciśnij **Play**.

## Sterowanie

| Akcja       | Gracz 1 (niebieski) | Gracz 2 (czerwony) |
|-------------|---------------------|--------------------|
| Ruch        | `A` / `D`           | `←` / `→`          |
| Skok        | `Spacja`            | `↑`                |
| Cios        | `F`                 | `Ctrl`             |
| Pauza       | `Esc` (lub `Start` na padzie) | |

Cios jest już podpięty pod klawisze, ale nie ma jeszcze efektu (brak systemu walki).

## Przebieg rundy

1. Scena startuje od razu rundą: obaj gracze mają pełne HP, licznik odlicza od 99 s.
2. Runda kończy się **dokładnie raz**, gdy:
   - HP jednego z graczy spadnie do 0 (wygrywa drugi), albo
   - skończy się czas (wygrywa gracz z większą ilością HP, przy remisie jest **DRAW**).
3. Po końcu rundy licznik staje, gracze nie mogą się ruszać, a na ekranie pojawia się wynik (`P1 WINS` / `P2 WINS` / `DRAW`) wraz z licznikiem wygranych.
4. **RESTART** przywraca HP, czas oraz pozycje i prędkości graczy. **MAIN MENU** wraca do menu.
5. `Esc` w trakcie rundy włącza pauzę (czas i fizyka stoją), ponowne `Esc` lub **RESUME** wznawia grę.

## Architektura skryptów (`Assets/Scripts`)

| Skrypt | Odpowiedzialność |
|--------|------------------|
| `RoundManager` | Cykl życia rundy: wyznacza zwycięzcę, kończy rundę raz, powiadamia słuchaczy (`IRoundListener`). |
| `IRoundListener` | Kontrakt `OnRoundStarted` / `OnRoundEnded`. Implementują go `Health`, `Timer`, `PlayerMovement`, `ResultScreen`. |
| `Health` | HP zawodnika, zdarzenia `Died` (tylko raz) i `Changed`. Nie zna `RoundManager`. |
| `Timer` | Odliczanie rundy, zdarzenie `TimeUp`. |
| `PlayerMovement` | Ruch i skok, reset do pozycji startowej, blokada sterowania po końcu rundy. |
| `HealthBar` | Pasek HP odświeżany zdarzeniem `Health.Changed` (bez `Update`). |
| `ResultScreen` | Panel wyniku z przyciskami Restart i Menu. |
| `PauseMenu` | Pauza pod `Esc` przez Input System. |
| `MainMenu` | Przyciski Start i Quit. |
| `SceneNavigator` | Jedyne miejsce ładujące sceny. Nazwy scen ustawia się w Inspectorze, nie w kodzie. |
| `UiInputSetup` | Przypisuje domyślne akcje UI, jeśli moduł EventSystem ich nie ma (inaczej przyciski nie reagują). |

Zależności idą w jedną stronę: `RoundManager` zna tylko `Health` graczy i `Timer`, a reszta reaguje na zdarzenia, więc nowy element (np. dźwięk końca rundy) wystarczy oznaczyć `IRoundListener`. `RoundManager` sam znajduje wszystkich słuchaczy w scenie.

## Sceny i build

- `Assets/Scenes/MainMenu.unity` jest sceną nr 0 (menu startowe).
- `Assets/Scenes/Główna_scena.unity` jest sceną nr 1 (arena).
- Lista scen jest w **File → Build Profiles → Scene List** (zapisana w `ProjectSettings/EditorBuildSettings.asset`). Nowa scena musi się tam znaleźć, a jej nazwę wpisujesz w komponencie `SceneNavigator`.
- Push na `main` uruchamia workflow GitHub Actions (`.github/workflows/main.yml`), który buduje wersję Windows 64-bit i publikuje release.

## Oświetlenie (lightmapa)

Lightmapa **nie jest jeszcze wypalona** (wymaga Unity Editora), a `Directional Light` ma teraz tryb `Realtime`. Żeby ją wypalić:

1. Otwórz `Główna_scena`, zaznacz `Directional Light` i ustaw **Mode** na `Baked` (albo `Mixed`).
2. Zaznacz obiekty nieruchome (`Arena`, `Plane`) i włącz **Static → Contribute GI**.
3. W **Window → Rendering → Lighting** ustaw Lightmapper na `Progressive GPU` albo `CPU`, potem **Generate Lighting**.
4. Zatwierdź w repozytorium wygenerowane pliki z folderu `Assets/Scenes/Główna_scena/`.

## Status

Zrobione: ruch, paski HP, timer, koniec rundy (HP / czas), ekran wyniku, restart, menu startowe, pauza.
Do zrobienia: system walki (obrażenia od ciosów), wypalona lightmapa, dźwięki.
