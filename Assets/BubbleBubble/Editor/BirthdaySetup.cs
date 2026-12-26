using UnityEditor;
using UnityEditor.SceneManagement;

namespace BubbleBubble.Editor
{
    public static class BirthdaySetup
    {
        [MenuItem("BubbleBubble/Birthday/Build macOS")]
        public static void Build()
        {
            var report=BuildPipeline.BuildPlayer(new BuildPlayerOptions{
                scenes=new[]{"Assets/BubbleBubble/Scenes/Birthday.unity"},
                locationPathName="Builds/macOS/BirthdayRPG.app",
                target=BuildTarget.StandaloneOSX,
                options=BuildOptions.None
            });
            if(report.summary.result!=UnityEditor.Build.Reporting.BuildResult.Succeeded)
                throw new System.Exception("BirthdayRPG build failed");
        }

        [MenuItem("BubbleBubble/Birthday/Play")]
        public static void OpenAndPlay()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode ||
                !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            EditorSceneManager.OpenScene("Assets/BubbleBubble/Scenes/Birthday.unity");
            EditorApplication.delayCall += () => EditorApplication.isPlaying = true;
        }
    }
}
