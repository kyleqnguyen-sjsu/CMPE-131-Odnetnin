using UnityEngine;
using UnityEngine.SceneManagement;

// The player's master volume. Saved on the computer and applied to
// every scene, so setting it in the main menu changes the race too.
// It uses AudioListener.volume, which scales all audio sources at once.
public static class VolumeSettings
{
    private const string SaveKey = "MasterVolume";
    private const float DefaultVolume = 1f;

    // 0 = silent, 1 = full
    public static float Volume
    {
        get
        {
            return Mathf.Clamp01(PlayerPrefs.GetFloat(SaveKey, DefaultVolume));
        }
        set
        {
            float clamped = Mathf.Clamp01(value);

            PlayerPrefs.SetFloat(SaveKey, clamped);
            PlayerPrefs.Save();

            AudioListener.volume = clamped;
        }
    }

    // Apply the saved volume at startup and after every scene load
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void RegisterHooks()
    {
        Apply();

        SceneManager.sceneLoaded -= OnSceneLoaded;
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        Apply();
    }

    static void Apply()
    {
        AudioListener.volume = Volume;
    }
}