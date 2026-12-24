# Mobile Starter Kit for Unity

Small building blocks for your first 2D mobile game. Early stage, feedback welcome.
[Deutsche Anleitung](#deutsch)

- `SaveSystem`: JSON saves with safe overwrite
- `SwipeDetector`: four-direction swipes through the Unity UI event system
- `MenuActions`: scene loading, pause, resume, quit

## Install
Requires Unity 2021.3 or newer, and Git installed on your computer.

1. Open **Window > Package Manager**.
2. Click **+** and choose **Add package from git URL**.
3. Enter `https://github.com/floflyostertag-hub/MobileStarterKit.git`

## Demo
1. Select the package in the Package Manager and import the **Demo** sample.
2. Open an empty scene and add `StarterKitDemo` to an empty GameObject.
3. Press Play and swipe with the mouse. The swipe count is still there after a restart.

## Saving
```csharp
using MobileStarterKit;
using UnityEngine;

public class Score : MonoBehaviour
{
    [System.Serializable]
    public class Progress { public int highscore; }

    void Start()
    {
        var progress = SaveSystem.Load<Progress>("progress");
        progress.highscore = 100;
        SaveSystem.Save("progress", progress);
    }
}
```

## Swiping
Add `SwipeDetector` to a full-screen UI Image and connect a method to `onSwipe`.
It receives (1, 0), (-1, 0), (0, 1) or (0, -1). The scene needs an EventSystem.

## Deutsch
Kleine Bausteine für dein erstes 2D-Handyspiel: Speichern, Wischgesten und Menüfunktionen.

1. **Window > Package Manager** öffnen (Unity ab 2021.3, Git muss installiert sein).
2. Auf **+** klicken und **Add package from git URL** wählen.
3. `https://github.com/floflyostertag-hub/MobileStarterKit.git` eingeben.
4. Beim Paket das Sample **Demo** importieren.
5. `StarterKitDemo` in einer leeren Szene auf ein leeres GameObject ziehen, Play drücken und mit der Maus wischen.

Fragen und Fehler gerne als Issue, auch auf Deutsch.

## License
MIT
