# Mobile Starter Kit for Unity

Small building blocks for 2D mobile games. Early stage.

- `SaveSystem`: JSON saves with safe overwrite
- `SwipeDetector`: four-direction swipes, works with both input systems
- `MenuActions`: scene loading, pause, resume, quit

## Install
Copy this folder into your project's `Assets` folder. Requires Unity UI (uGUI).

## Example
```csharp
using MobileStarterKit;

[System.Serializable]
public class Progress { public int highscore; }

var progress = SaveSystem.Load<Progress>("progress");
progress.highscore = 100;
SaveSystem.Save("progress", progress);
```

## License
MIT
