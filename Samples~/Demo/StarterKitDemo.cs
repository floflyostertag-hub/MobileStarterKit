using MobileStarterKit;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// <summary>Add to an empty GameObject in an empty scene and press Play.</summary>
public class StarterKitDemo : MonoBehaviour
{
    [System.Serializable]
    public class DemoProgress { public int swipes; }

    const string SaveKey = "starterkit-demo";
    const float Step = 150f;

    DemoProgress progress;
    RectTransform player;
    Text label;

    void Start()
    {
        progress = SaveSystem.Load<DemoProgress>(SaveKey);

        if (FindObjectOfType<EventSystem>() == null)
        {
            var events = new GameObject("EventSystem", typeof(EventSystem));
#if ENABLE_INPUT_SYSTEM && !ENABLE_LEGACY_INPUT_MANAGER
            events.AddComponent<UnityEngine.InputSystem.UI.InputSystemUIInputModule>();
#else
            events.AddComponent<StandaloneInputModule>();
#endif
        }

        var canvas = new GameObject("Canvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        canvas.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;

        // Full-screen image that receives the swipes.
        var area = new GameObject("SwipeArea", typeof(Image), typeof(SwipeDetector));
        area.transform.SetParent(canvas.transform, false);
        area.GetComponent<Image>().color = new Color(0.1f, 0.12f, 0.2f);
        var areaRect = area.GetComponent<RectTransform>();
        areaRect.anchorMin = Vector2.zero;
        areaRect.anchorMax = Vector2.one;
        areaRect.offsetMin = areaRect.offsetMax = Vector2.zero;
        area.GetComponent<SwipeDetector>().onSwipe.AddListener(OnSwipe);

        var square = new GameObject("Player", typeof(Image));
        square.transform.SetParent(canvas.transform, false);
        square.GetComponent<Image>().color = new Color(0.2f, 0.9f, 0.7f);
        square.GetComponent<Image>().raycastTarget = false;
        player = square.GetComponent<RectTransform>();

        var text = new GameObject("Label", typeof(Text));
        text.transform.SetParent(canvas.transform, false);
        label = text.GetComponent<Text>();
#if UNITY_2022_2_OR_NEWER
        label.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
#else
        label.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
#endif
        label.fontSize = 36;
        label.alignment = TextAnchor.UpperCenter;
        label.raycastTarget = false;
        var textRect = label.rectTransform;
        textRect.anchorMin = new Vector2(0, 1);
        textRect.anchorMax = Vector2.one;
        textRect.pivot = new Vector2(0.5f, 1);
        textRect.sizeDelta = new Vector2(0, 120);
        textRect.anchoredPosition = new Vector2(0, -40);
        UpdateLabel();
    }

    void OnSwipe(Vector2 direction)
    {
        Vector2 target = player.anchoredPosition + direction * Step;
        target.x = Mathf.Clamp(target.x, -Step, Step);
        target.y = Mathf.Clamp(target.y, -Step, Step);
        player.anchoredPosition = target;

        progress.swipes++;
        SaveSystem.Save(SaveKey, progress);
        UpdateLabel();
    }

    void UpdateLabel() => label.text = "Swipes: " + progress.swipes;
}
