using UnityEngine;

// The player's camera field of view settings. Saved on the computer,
// so they carry over from the menus into the race.
//
// The sliders can only go between the Low and High numbers below,
// so players cannot pick a FOV that is too narrow or too wide.
public static class CameraSettings
{
    // ----- Limits (change these to change what the sliders allow) -----

    // Minimum FOV (used when standing still)
    public const float MinFovLow = 50f;
    public const float MinFovHigh = 90f;

    // Maximum FOV (reached at high speed)
    public const float MaxFovLow = 60f;
    public const float MaxFovHigh = 110f;

    // ----- Defaults -----

    public const float DefaultMinFov = 60f;
    public const float DefaultMaxFov = 85f;

    private const string MinKey = "MinFov";
    private const string MaxKey = "MaxFov";


    // Setting one never lets the minimum end up above the maximum:
    // the other value is pushed along with it.

    public static float MinFov
    {
        get
        {
            return Mathf.Clamp(
                PlayerPrefs.GetFloat(MinKey, DefaultMinFov),
                MinFovLow,
                MinFovHigh
            );
        }
        set
        {
            float clamped = Mathf.Clamp(value, MinFovLow, MinFovHigh);

            PlayerPrefs.SetFloat(MinKey, clamped);

            if (clamped > MaxFov)
                PlayerPrefs.SetFloat(MaxKey, clamped);

            PlayerPrefs.Save();
        }
    }

    public static float MaxFov
    {
        get
        {
            return Mathf.Clamp(
                PlayerPrefs.GetFloat(MaxKey, DefaultMaxFov),
                MaxFovLow,
                MaxFovHigh
            );
        }
        set
        {
            float clamped = Mathf.Clamp(value, MaxFovLow, MaxFovHigh);

            PlayerPrefs.SetFloat(MaxKey, clamped);

            if (clamped < MinFov)
                PlayerPrefs.SetFloat(MinKey, clamped);

            PlayerPrefs.Save();
        }
    }
}