using System;
using UnityEngine;
using UnityEngine.SceneManagement;

[System.Serializable]
public class SaveSlotData
{
    public int slotIndex = 1;
    public bool hasData = false;
    public string sceneName = "level1";
    public string levelDisplayName = "Level 1";
    public string saveDateTime = "";
    public string thumbnailKey = "level1";
}

public static class GameProgress
{
    private const string SAVE_SCENE_KEY = "SavedScene";
    private const string ACTIVE_SLOT_KEY = "ActiveSaveSlot";
    private const string SLOT_KEY_PREFIX = "SaveSlot_";

    public static int ActiveSlot
    {
        get => PlayerPrefs.GetInt(ACTIVE_SLOT_KEY, 1);
        set
        {
            PlayerPrefs.SetInt(ACTIVE_SLOT_KEY, Mathf.Clamp(value, 1, 2));
            PlayerPrefs.Save();
        }
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void InitAutoSaveHook()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        string name = scene.name;
        if (name.StartsWith("level", StringComparison.OrdinalIgnoreCase) ||
            name.Equals("HiddenRoom", StringComparison.OrdinalIgnoreCase))
        {
            SaveSlot(ActiveSlot, name);
        }
    }

    // ==========================================
    // SAVE SYSTEM (SLOT 1 & 2)
    // ==========================================

    public static SaveSlotData GetSlotData(int slotIndex)
    {
        slotIndex = Mathf.Clamp(slotIndex, 1, 2);
        string key = SLOT_KEY_PREFIX + slotIndex;

        if (PlayerPrefs.HasKey(key))
        {
            string json = PlayerPrefs.GetString(key, string.Empty);
            if (!string.IsNullOrEmpty(json))
            {
                try
                {
                    SaveSlotData data = JsonUtility.FromJson<SaveSlotData>(json);
                    if (data != null && data.hasData)
                    {
                        return data;
                    }
                }
                catch (Exception ex)
                {
                    Debug.LogWarning($"Failed to parse slot {slotIndex} data: {ex.Message}");
                }
            }
        }

        // Return empty placeholder
        return new SaveSlotData
        {
            slotIndex = slotIndex,
            hasData = false,
            sceneName = "level1",
            levelDisplayName = "Empty",
            saveDateTime = "-",
            thumbnailKey = "empty"
        };
    }

    public static void SaveSlot(int slotIndex, string sceneName, string levelDisplayName = null, string thumbnailKey = null)
    {
        slotIndex = Mathf.Clamp(slotIndex, 1, 2);

        if (string.IsNullOrEmpty(levelDisplayName))
        {
            levelDisplayName = FormatLevelName(sceneName);
        }

        if (string.IsNullOrEmpty(thumbnailKey))
        {
            thumbnailKey = sceneName.ToLower();
        }

        SaveSlotData data = new SaveSlotData
        {
            slotIndex = slotIndex,
            hasData = true,
            sceneName = sceneName,
            levelDisplayName = levelDisplayName,
            saveDateTime = DateTime.Now.ToString("dd/MM/yyyy HH:mm"),
            thumbnailKey = thumbnailKey
        };

        string json = JsonUtility.ToJson(data);
        PlayerPrefs.SetString(SLOT_KEY_PREFIX + slotIndex, json);
        PlayerPrefs.SetString(SAVE_SCENE_KEY, sceneName);
        PlayerPrefs.Save();

        Debug.Log($"[SaveSystem] Slot {slotIndex} Saved: {sceneName} ({levelDisplayName}) at {data.saveDateTime}");
    }

    public static void DeleteSlot(int slotIndex)
    {
        slotIndex = Mathf.Clamp(slotIndex, 1, 2);
        PlayerPrefs.DeleteKey(SLOT_KEY_PREFIX + slotIndex);

        if (!HasAnyProgress())
        {
            PlayerPrefs.DeleteKey(SAVE_SCENE_KEY);
        }
        else
        {
            // Update legacy saved scene to the remaining slot
            int otherSlot = (slotIndex == 1) ? 2 : 1;
            var otherData = GetSlotData(otherSlot);
            if (otherData.hasData)
            {
                PlayerPrefs.SetString(SAVE_SCENE_KEY, otherData.sceneName);
            }
        }

        PlayerPrefs.Save();
        Debug.Log($"[SaveSystem] Slot {slotIndex} Deleted!");
    }

    public static bool HasSlotData(int slotIndex)
    {
        slotIndex = Mathf.Clamp(slotIndex, 1, 2);
        var data = GetSlotData(slotIndex);
        return data != null && data.hasData;
    }

    public static bool HasAnyProgress()
    {
        return HasSlotData(1) || HasSlotData(2) || HasProgress();
    }

    public static string FormatLevelName(string sceneName)
    {
        if (string.IsNullOrEmpty(sceneName)) return "Level 1";

        string lower = sceneName.ToLower().Trim();
        if (lower == "level1") return "Level 1";
        if (lower == "level2") return "Level 2";
        if (lower == "level3") return "Level 3";
        if (lower == "hiddenroom") return "Hidden Room";

        return sceneName;
    }

    // ==========================================
    // BACKWARD COMPATIBILITY
    // ==========================================

    public static void SaveCurrentScene()
    {
        string currentScene = SceneManager.GetActiveScene().name;
        SaveSlot(ActiveSlot, currentScene);
    }

    public static bool HasProgress()
    {
        return HasSlotData(1) || HasSlotData(2) || PlayerPrefs.HasKey(SAVE_SCENE_KEY);
    }

    public static string GetSavedScene()
    {
        var activeData = GetSlotData(ActiveSlot);
        if (activeData.hasData)
        {
            return activeData.sceneName;
        }

        var slot1 = GetSlotData(1);
        if (slot1.hasData) return slot1.sceneName;

        var slot2 = GetSlotData(2);
        if (slot2.hasData) return slot2.sceneName;

        return PlayerPrefs.GetString(SAVE_SCENE_KEY, "level1");
    }

    public static void ClearProgress()
    {
        DeleteSlot(1);
        DeleteSlot(2);
        PlayerPrefs.DeleteKey(SAVE_SCENE_KEY);
        PlayerPrefs.Save();
        Debug.Log("[SaveSystem] All Progress Cleared!");
    }
}
