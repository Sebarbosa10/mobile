using System.Collections.Generic;
using UnityEngine;

public static class SkinProgress
{
    private const string UnlockedKey = "Skins.Unlocked";
    private const string BallKey = "Skins.Ball";
    private const string ThemeKey = "Skins.Theme";
    private const string VariantKeyPrefix = "Skins.Variant.";

    private static HashSet<string> unlocked;

    private static HashSet<string> Unlocked
    {
        get
        {
            if (unlocked != null)
                return unlocked;

            unlocked = new HashSet<string>();

            foreach (string id in PlayerPrefs.GetString(UnlockedKey, "").Split(','))
            {
                if (!string.IsNullOrEmpty(id))
                    unlocked.Add(id);
            }

            return unlocked;
        }
    }

#if UNITY_EDITOR
    // Solo en el editor: Tools > Debug > Desbloquear todas las skins y fondos. No toca el progreso
    // guardado, así que al apagarlo todo vuelve a como estaba. En la build esto no existe.
    public const string DebugUnlockAllPref = "HoopRush.Debug.UnlockAll";

    private static bool DebugUnlockAll =>
        UnityEditor.EditorPrefs.GetBool(DebugUnlockAllPref, true);
#else
    private const bool DebugUnlockAll = false;
#endif

    public static bool IsUnlocked(BallSkin skin) =>
        skin != null && (DebugUnlockAll || IsUnlockedSaved(skin));

    public static bool IsUnlocked(BackgroundTheme theme) =>
        theme != null && (DebugUnlockAll || IsUnlockedSaved(theme));

    private static bool IsUnlockedSaved(BallSkin skin) =>
        skin.unlock.type == UnlockType.Default || Unlocked.Contains(Key("ball", skin.id));

    private static bool IsUnlockedSaved(BackgroundTheme theme) =>
        theme.unlock.type == UnlockType.Default || Unlocked.Contains(Key("theme", theme.id));

    // Si lo equipado ya no está desbloqueado (por ejemplo, después de apagar el debug), vuelve al de base
    public static string EquippedBallId
    {
        get
        {
            SkinDatabase db = SkinDatabase.Instance;
            string fallback = db != null && db.DefaultBall != null ? db.DefaultBall.id : "";
            string id = PlayerPrefs.GetString(BallKey, fallback);
            return db == null || IsUnlocked(db.GetBall(id)) ? id : fallback;
        }
    }

    public static string EquippedThemeId
    {
        get
        {
            SkinDatabase db = SkinDatabase.Instance;
            string fallback = db != null && db.DefaultTheme != null ? db.DefaultTheme.id : "";
            string id = PlayerPrefs.GetString(ThemeKey, fallback);
            return db == null || IsUnlocked(db.GetTheme(id)) ? id : fallback;
        }
    }

    public static BallSkin EquippedBall =>
        SkinDatabase.Instance != null ? SkinDatabase.Instance.GetBall(EquippedBallId) : null;

    public static BackgroundTheme EquippedTheme =>
        SkinDatabase.Instance != null ? SkinDatabase.Instance.GetTheme(EquippedThemeId) : null;

    public static int GetVariant(BallSkin skin) =>
        skin != null ? PlayerPrefs.GetInt(VariantKeyPrefix + skin.id, 0) : 0;

    public static void SetVariant(BallSkin skin, int variant)
    {
        PlayerPrefs.SetInt(VariantKeyPrefix + skin.id, variant);
        PlayerPrefs.Save();
    }

    public static bool IsEquipped(BallSkin skin) =>
        skin != null && skin == EquippedBall;

    public static bool IsEquipped(BackgroundTheme theme) =>
        theme != null && theme == EquippedTheme;

    public static void Equip(BallSkin skin)
    {
        if (!IsUnlocked(skin))
            return;

        PlayerPrefs.SetString(BallKey, skin.id);
        PlayerPrefs.Save();
    }

    public static void Equip(BackgroundTheme theme)
    {
        if (!IsUnlocked(theme))
            return;

        PlayerPrefs.SetString(ThemeKey, theme.id);
        PlayerPrefs.Save();

        AudioManager.SetTheme(theme.id);
    }

    public static int EvaluateUnlocks()
    {
        SkinDatabase db = SkinDatabase.Instance;

        if (db == null)
            return 0;

        int count = 0;

        foreach (BallSkin ball in db.balls)
        {
            if (ball != null && !IsUnlockedSaved(ball) && ball.unlock.IsMet())
            {
                Unlocked.Add(Key("ball", ball.id));
                count++;
            }
        }

        foreach (BackgroundTheme theme in db.themes)
        {
            if (theme != null && !IsUnlockedSaved(theme) && theme.unlock.IsMet())
            {
                Unlocked.Add(Key("theme", theme.id));
                count++;
            }
        }

        if (count > 0)
        {
            PlayerPrefs.SetString(UnlockedKey, string.Join(",", Unlocked));
            PlayerPrefs.Save();
        }

        return count;
    }

    private static string Key(string kind, string id) =>
        $"{kind}:{id}";
}
