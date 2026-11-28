using UnityEditor;

// Interruptor del desbloqueo de prueba: vive en EditorPrefs, así que no llega a la build
public static class DebugUnlockMenu
{
    private const string MenuPath = "Tools/Debug/Desbloquear todas las skins y fondos";

    [MenuItem(MenuPath)]
    private static void Toggle()
    {
        bool enabled = !EditorPrefs.GetBool(SkinProgress.DebugUnlockAllPref, true);
        EditorPrefs.SetBool(SkinProgress.DebugUnlockAllPref, enabled);
        UnityEngine.Debug.Log($"[Debug] Skins y fondos desbloqueados en el editor: {(enabled ? "sí" : "no")}.");
    }

    [MenuItem(MenuPath, true)]
    private static bool ToggleValidate()
    {
        Menu.SetChecked(MenuPath, EditorPrefs.GetBool(SkinProgress.DebugUnlockAllPref, true));
        return true;
    }
}
