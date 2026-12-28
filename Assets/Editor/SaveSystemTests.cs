using UnityEngine;
using UnityEditor;

public static class SaveSystemTests
{
    [MenuItem("Tools/Run Save System Tests")]
    public static void RunTests()
    {
        Debug.Log("=== STARTING SAVE SYSTEM UNIT TESTS ===");

        // Test 1: Clear
        GameProgress.ClearProgress();
        Assert(!GameProgress.HasSlotData(1), "Slot 1 should be empty after clear");
        Assert(!GameProgress.HasSlotData(2), "Slot 2 should be empty after clear");
        Assert(!GameProgress.HasAnyProgress(), "HasAnyProgress should be false after clear");

        // Test 2: Save Slot 1
        GameProgress.SaveSlot(1, "level1", "Level 1", "level1");
        Assert(GameProgress.HasSlotData(1), "Slot 1 should have data");
        Assert(!GameProgress.HasSlotData(2), "Slot 2 should still be empty");
        Assert(GameProgress.HasAnyProgress(), "HasAnyProgress should be true");

        var slot1 = GameProgress.GetSlotData(1);
        Assert(slot1.sceneName == "level1", "Slot 1 sceneName mismatch");
        Assert(slot1.levelDisplayName == "Level 1", "Slot 1 levelDisplayName mismatch");
        Assert(!string.IsNullOrEmpty(slot1.saveDateTime), "Slot 1 date should not be empty");

        // Test 3: Save Slot 2
        GameProgress.SaveSlot(2, "level2", "Level 2", "level2");
        Assert(GameProgress.HasSlotData(2), "Slot 2 should have data");
        var slot2 = GameProgress.GetSlotData(2);
        Assert(slot2.sceneName == "level2", "Slot 2 sceneName mismatch");
        Assert(slot2.levelDisplayName == "Level 2", "Slot 2 levelDisplayName mismatch");

        // Test 4: Delete Slot 1
        GameProgress.DeleteSlot(1);
        Assert(!GameProgress.HasSlotData(1), "Slot 1 should be empty after deletion");
        Assert(GameProgress.HasSlotData(2), "Slot 2 should remain intact");
        Assert(GameProgress.HasAnyProgress(), "HasAnyProgress should still be true because slot 2 has data");

        // Test 5: Format Level Names
        Assert(GameProgress.FormatLevelName("level1") == "Level 1", "FormatLevelName level1 failed");
        Assert(GameProgress.FormatLevelName("level2") == "Level 2", "FormatLevelName level2 failed");
        Assert(GameProgress.FormatLevelName("level3") == "Level 3", "FormatLevelName level3 failed");
        Assert(GameProgress.FormatLevelName("HiddenRoom") == "Hidden Room", "FormatLevelName HiddenRoom failed");

        // Test 6: Collected Keys Persistence
        GameProgress.ActiveSlot = 1;
        GameProgress.SaveCollectedKeys(new[] { "Key_01", "Key_02" });
        string[] loadedKeys = GameProgress.GetSavedKeys();
        Assert(loadedKeys.Length == 2 && loadedKeys[0] == "Key_01" && loadedKeys[1] == "Key_02", "Collected keys persistence failed");

        // Test 7: Question Banks (30 questions each)
        string[] banks = {
            "Assets/Scripts/Quiz/QuestionBanks/Level1Questions.asset",
            "Assets/Scripts/Quiz/QuestionBanks/Level2Questions.asset",
            "Assets/Scripts/Quiz/QuestionBanks/Level3Questions.asset"
        };
        foreach (string bankPath in banks)
        {
            QuizQuestionBank bank = AssetDatabase.LoadAssetAtPath<QuizQuestionBank>(bankPath);
            Assert(bank != null, "Missing QuestionBank: " + bankPath);
            Assert(bank.questions != null && bank.questions.Length == 30, bankPath + " should have 30 questions");
        }

        // Test 8: PlayerHealth Death Event
        GameObject tempPlayer = new GameObject("TempTestPlayer");
        PlayerHealth ph = tempPlayer.AddComponent<PlayerHealth>();
        bool deathFired = false;
        ph.OnDeath += () => deathFired = true;
        ph.TakeDamage(200f);
        Assert(ph.IsDead && deathFired, "PlayerHealth should trigger IsDead and OnDeath when HP reaches 0");
        Object.DestroyImmediate(tempPlayer);

        // Clean up
        GameProgress.ClearProgress();

        Debug.Log("=== ALL SAVE SYSTEM TESTS PASSED SUCCESSFULLY! ===");
    }

    private static void Assert(bool condition, string message)
    {
        if (!condition)
        {
            Debug.LogError("[TEST FAILED] " + message);
            throw new System.Exception("Assertion failed: " + message);
        }
        else
        {
            Debug.Log("[PASS] " + message);
        }
    }
}
