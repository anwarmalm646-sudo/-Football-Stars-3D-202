
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class MobileFootballControls : MonoBehaviour
{
    public static Vector2 Move;
    public static bool Sprint;
    public static bool ShootPressed;
    public static bool PassPressed;

    RectTransform joystick;
    RectTransform knob;
    Vector2 joystickStart;

    void Start()
    {
        CreateControls();
    }

    void CreateControls()
    {
        Canvas canvas = new GameObject(
            "Football Mobile HUD",
            typeof(Canvas),
            typeof(CanvasScaler),
            typeof(GraphicRaycaster)
        ).GetComponent<Canvas>();

        canvas.renderMode = RenderMode.ScreenSpaceOverlay;

        CanvasScaler scaler = canvas.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920,1080);

        if (FindObjectOfType<EventSystem>() == null)
        {
            GameObject es = new GameObject(
                "EventSystem",
                typeof(EventSystem),
                typeof(StandaloneInputModule)
            );
        }

        joystick = MakeCircle(
            canvas.transform,
            "Joystick",
            new Vector2(190,190),
            new Vector2(170,170),
            new Vector2(180,180)
        );

        knob = MakeCircle(
            joystick,
            "Joystick Knob",
            new Vector2(85,85),
            new Vector2(85,85),
            Vector2.zero
        );

        MakeButton(canvas.transform,"SHOOT",
            new Vector2(1550,260),
            new Vector2(145,145), Shoot);

        MakeButton(canvas.transform,"PASS",
            new Vector2(1390,145),
            new Vector2(120,120), Pass);

        MakeButton(canvas.transform,"SPRINT",
            new Vector2(1550,100),
            new Vector2(125,90), SprintStart, SprintEnd);
    }

    RectTransform MakeCircle(
        Transform parent,
        string name,
        Vector2 size,
        Vector2 position,
        Vector2 unused)
    {
        GameObject obj = new GameObject(name,
            typeof(RectTransform),typeof(Image));

        obj.transform.SetParent(parent,false);

        RectTransform rect = obj.GetComponent<RectTransform>();
        rect.sizeDelta = size;
        rect.anchoredPosition = position;

        Image image = obj.GetComponent<Image>();
        image.color = new Color(.2f,.2f,.2f,.55f);

        return rect;
    }

    void MakeButton(
        Transform parent,
        string label,
        Vector2 position,
        Vector2 size,
        System.Action down,
        System.Action up = null)
    {
        GameObject obj = new GameObject(
            label,typeof(RectTransform),typeof(Image),
            typeof(Button));

        obj.transform.SetParent(parent,false);

        RectTransform rect = obj.GetComponent<RectTransform>();
        rect.anchorMin = new Vector2(1,0);
        rect.anchorMax = new Vector2(1,0);
        rect.pivot = new Vector2(1,0);
        rect.anchoredPosition = new Vector2(
            -position.x,position.y);
        rect.sizeDelta = size;

        Image image = obj.GetComponent<Image>();
        image.color = new Color(.8f,.05f,.08f,.8f);

        Button button = obj.GetComponent<Button>();
        button.onClick.AddListener(() => down());

        Text text = new GameObject(
            "Text",typeof(RectTransform),typeof(Text)
        ).GetComponent<Text>();

        text.transform.SetParent(obj.transform,false);
        text.text = label;
        text.alignment = TextAnchor.MiddleCenter;
        text.font = Resources.GetBuiltinResource<Font>(
            "Arial.ttf");
        text.color = Color.white;
        text.fontSize = 28;

        RectTransform textRect = text.GetComponent<RectTransform>();
        textRect.anchorMin = Vector2.zero;
        textRect.anchorMax = Vector2.one;
        textRect.offsetMin = Vector2.zero;
        textRect.offsetMax = Vector2.zero;
    }

    void Shoot()
    {
        ShootPressed = true;
    }

    void Pass()
    {
        PassPressed = true;
    }

    void SprintStart()
    {
        Sprint = true;
    }

    void SprintEnd()
    {
        Sprint = false;
    }

    void Update()
    {
        if (Input.touchCount == 0)
            return;

        Touch touch = Input.GetTouch(0);

        if (touch.phase == TouchPhase.Began ||
            touch.phase == TouchPhase.Moved)
        {
            Vector2 screen = touch.position;

            if (screen.x < Screen.width * .45f)
            {
                Move = new Vector2(
                    (screen.x - Screen.width * .18f) /
                    (Screen.width * .14f),
                    (screen.y - Screen.height * .18f) /
                    (Screen.height * .14f)
                );

                Move = Vector2.ClampMagnitude(Move,1);
            }
        }

        if (touch.phase == TouchPhase.Ended ||
            touch.phase == TouchPhase.Canceled)
        {
            Move = Vector2.zero;
        }
    }
}
