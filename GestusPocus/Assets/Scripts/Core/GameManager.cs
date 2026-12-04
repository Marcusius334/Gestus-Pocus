using UnityEngine;

public static class GameManager
{
    public static int levelsUnlocked = 1;
    public static int actualLevel = 1;
    private static string retryScene;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetearVariables()
    {
        levelsUnlocked = 1;
        actualLevel = 1;
        retryScene = null;
    }

    public static void SetLevel(int newLevel){
        actualLevel = newLevel;
    }

    public static void NextLevel(){
        actualLevel++;
    }

    public static void SetRetryScene(string sceneName){
        retryScene = sceneName;
    }

    public static string RetryScene(){
        return string.IsNullOrEmpty(retryScene) ? StringGameplayLevel() : retryScene;
    }

    public static void UnlockLevel(){
        levelsUnlocked++;
    }

    public static string StringLevel(){
        switch (actualLevel){
            case 1:
                return "Level 1 Cutscene";
            
            case 2:
                return "Summer";
            
            case 3:
                return "Winter";

            case 4:
                return "Autumn";

            default:
                Debug.Log("Unknown level");
                return "Start";
        }
    }

    public static string StringGameplayLevel(){
        switch (actualLevel){
            case 1:
                return "Spring";

            case 2:
                return "Summer";

            case 3:
                return "Winter";

            case 4:
                return "Autumn";

            default:
                Debug.LogError($"Unknown gameplay level: {actualLevel}");
                return "Start";
        }
    }
}
