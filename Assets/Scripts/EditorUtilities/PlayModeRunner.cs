using UnityEditor;
using UnityEditor.SceneManagement;

public class PlayModeRunner
{
    public static void StartSceneSimulation()
    {
        EditorSceneManager.OpenScene("Assets/Scenes/GameScene.unity");
        EditorApplication.isPlaying = true;
    }
}