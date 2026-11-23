using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// "Hold 1 to respawn - 3s" indicator. Looks the same as the pause and
// restart hold indicators in PauseMenu (same box, fill bar and wording).
// Spawns itself in any scene that has a KartController, so no scene
// needs to be edited.
public class RespawnHud : MonoBehaviour
{
    // Same canvas order as PauseMenu's hold indicator
    private const int SortingOrder = 50;

    // Skip the flash on a quick tap (same as PauseMenu)
    private const float ShowDelay = 0.25f;

    // Fill bar height as a share of the box (same as PauseMenu)
    private const float FillHeight = 0.12f;

    private KartController kart;
    private GameObject indicator;
    private RectTransform fill;
    private TMP_Text label;


    // ---------- Auto spawn ----------

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void RegisterSceneHook()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (mode != LoadSceneMode.Single)
            return;

        if (scene.name == PauseMenu.MainMenuSceneName)
            return;

        if (scene.name == PhotoModeScene.SceneName)
            return;

        if (FindAnyObjectByType<RespawnHud>() != null)
            return;

        new GameObject("Respawn HUD").AddComponent<RespawnHud>();
    }


    // ---------- Setup ----------

    void Awake()
    {
        kart = FindAnyObjectByType<KartController>();

        // Not a race scene
        if (kart == null)
        {
            Destroy(gameObject);
            return;
        }

        BuildIndicator();
    }

    void BuildIndicator()
    {
        Canvas canvas = MenuUI.CreateCanvas("Respawn Indicator Canvas", SortingOrder, transform);

        GameObject root = new GameObject("Respawn Indicator", typeof(RectTransform), typeof(Image));
        root.transform.SetParent(canvas.transform, false);

        RectTransform rootRect = root.GetComponent<RectTransform>();
        rootRect.anchorMin = new Vector2(0.5f, 0f);
        rootRect.anchorMax = new Vector2(0.5f, 0f);
        rootRect.pivot = new Vector2(0.5f, 0f);
        rootRect.anchoredPosition = new Vector2(0f, 60f);
        rootRect.sizeDelta = new Vector2(520f, 64f);

        Image background = root.GetComponent<Image>();
        background.color = new Color(0f, 0f, 0f, 0.6f);
        background.raycastTarget = false;

        // Progress fill grows along the bottom edge
        GameObject fillObject = new GameObject("Fill", typeof(RectTransform), typeof(Image));
        fillObject.transform.SetParent(root.transform, false);

        fill = fillObject.GetComponent<RectTransform>();
        fill.anchorMin = new Vector2(0f, 0f);
        fill.anchorMax = new Vector2(0f, FillHeight);
        fill.offsetMin = Vector2.zero;
        fill.offsetMax = Vector2.zero;

        Image fillImage = fillObject.GetComponent<Image>();
        fillImage.color = MenuUI.ButtonHighlight;
        fillImage.raycastTarget = false;

        label = MenuUI.CreateLabel(
            root.transform,
            "",
            28f,
            TextAlignmentOptions.Center,
            MenuUI.TextColor
        );

        RectTransform labelRect = label.rectTransform;
        labelRect.anchorMin = Vector2.zero;
        labelRect.anchorMax = Vector2.one;
        labelRect.offsetMin = Vector2.zero;
        labelRect.offsetMax = Vector2.zero;

        indicator = root;
        indicator.SetActive(false);
    }


    // ---------- Update ----------

    void Update()
    {
        if (kart == null)
            return;

        float secondsLeft = kart.RespawnSecondsLeft;
        float heldSeconds = kart.RespawnHoldSeconds - secondsLeft;

        bool show = kart.IsHoldingRespawn && heldSeconds >= ShowDelay;

        if (indicator.activeSelf != show)
            indicator.SetActive(show);

        if (!show)
            return;

        fill.anchorMax = new Vector2(kart.RespawnProgress, FillHeight);

        label.text =
            "Hold 1 to respawn  -  " +
            Mathf.Ceil(secondsLeft).ToString("0") + "s";
    }
}
