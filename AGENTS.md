 ## Opis projektu
 
-**Borraci Kombat** to gra tworzona w Unity (`6000.6.4f1`) jako projekt zaliczeniowy z przedmiotu *Programowanie Multimediów*.
+**Borraci Kombat** to bijatyka 2.5D tworzona w Unity (`6000.6.4f1`) jako projekt zespołowy z przedmiotu *Programowanie Multimediów*. Dwóch graczy na jednej klawiaturze.
 
-## Informacje dla agentów
+## Silnik i narzędzia
 
-- Silnik: Unity `6000.6.4f1`, język: C#.
-- Repozytorium jest na wczesnym etapie – zawiera obecnie tylko `README.md` i `.gitignore`.
-- Nie commituj katalogów generowanych przez Unity (`Library/`, `Temp/`, `Obj/`, `Logs/`, `UserSettings/`) – pilnuje tego `.gitignore`.
-- Pliki `.meta` powinny być commitowane razem z zasobami.
-- Dokumentacja projektu (`README.md`) jest prowadzona w języku polskim.
+- Unity `6000.6.4f1`, C#, URP.
+- Input System `1.20.0`. Używamy **wyłącznie nowego Input System**. Nie używaj `Input.GetKey`, `Input.GetAxis` ani innych wywołań ze starego systemu.
+- Git LFS dla zasobów binarnych.
+- CI: GitHub Actions, `.github/workflows/main.yml`, `game-ci/unity-builder`, build Win64.
+
+## Struktura
+
+- `Assets/Scenes/` – sceny. Główna scena walki: `Główna_scena.unity` (BluePlayer, RedPlayer, Plane, GameManager, Collectibles).
+- `Assets/Scripts/` – skrypty.
+- `Assets/InputSystem_Actions.inputactions` – mapy `Player1` (A/D, Space, F) i `Player2` (←/→, ↑, Ctrl).
+
+## Sterowanie
+
+- Mapy wejścia: `Player1` i `Player2`, po jednej na gracza. Każdy gracz ma `Move`, `Jump`, `Punch`.
+- Skrypty czytają akcje przez `InputActionReference` przypięte w Inspectorze, a nie przez `PlayerInput`. Przy dwóch graczach na jednej klawiaturze `PlayerInput` przypisuje urządzenie tylko jednemu graczowi.
+- Odczyt w `Update`, ruch i fizyka w `FixedUpdate`.
+
+## Ruch (`PlayerMovement.cs`)
+
+- Sterowanie przez `Rigidbody.linearVelocity`. Oś X z wejścia, oś Y zachowana, skok ustawia Y.
+- Skok tylko z ziemi. Ziemia to kontakt z obiektem o tagu `Ground`, liczony licznikiem w `OnCollisionEnter`/`OnCollisionExit`.
+- Zapamiętanie wciśnięcia skoku (`jumpRequested`), zerowane w `FixedUpdate`.
+- Dodatkowa siła w dół, gdy postać spada w powietrzu.
+- Rigidbody gracza: Freeze Position Z, Freeze Rotation.
+
+## Konwencje
+
+- Komentarze i dokumentacja w języku polskim.
+- Nie commituj katalogów generowanych przez Unity (`Library/`, `Temp/`, `Obj/`, `Logs/`, `UserSettings/`).
+- Pliki `.meta` commituj razem z zasobami.
+- Nie zmieniaj gałęzi innych członków zespołu bez uzgodnienia.
+
+## Znane do sprzątnięcia
+
+- `Collectible.cs`, `MouseLook.cs`, `ScoreManager.cs`: pozostałości z Roll-a-Ball, poza zakresem bijatyki.
+- `Timer.cs`: `timeUp()` jest puste, rundy jeszcze nie zrobione.
+- Stare przypięcia `NewMonoBehaviour` w scenie w repo: po zapisie sceny z edytora zniknąć powinny.
+
+## Przepływ pracy
+
+- Gałąź robocza: `chore lub feat /nazwa po angielsku co jest robione` (ruch, Input System).
+- Przed merge do `main` sprawdź kompilację i test Play (A/D, strzałki, skok).
+- Push na `main` uruchamia build i release. Wersja: Unity Project Settings → Player → Version.
+- Tagów nie ustawiamy ręcznie; CI tworzy `v<buildVersion>`.