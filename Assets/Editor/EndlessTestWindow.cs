using System.Linq;
using UnityEditor;
using UnityEngine;

// For playtests: starts the runs of Endless in another look than the Lab. It is forgotten when the editor closes, and is in no build.
public class EndlessTestWindow : EditorWindow
{
    private const string RULES = "Assets/Endless/EndlessRules.asset";

    [MenuItem("ZombSquare/Endless Test Settings")]
    private static void Open() => GetWindow<EndlessTestWindow>("Endless Test");

    private void OnGUI()
    {
        EndlessRules rules = AssetDatabase.LoadAssetAtPath<EndlessRules>(RULES);
        if (rules == null)
        {
            EditorGUILayout.HelpBox($"There is no {RULES}.", MessageType.Error);
            return;
        }

        // The first one is where every run starts
        string[] looks = rules.looks.Select(look => look.look).ToArray();
        int chosen = Mathf.Max(0, System.Array.IndexOf(looks, SessionState.GetString(EndlessDirector.TEST_LOOK, "")));
        int now = EditorGUILayout.Popup("Start in", chosen, looks);
        if (now != chosen) SessionState.SetString(EndlessDirector.TEST_LOOK, now == 0 ? "" : looks[now]);

        EditorGUILayout.HelpBox(now == 0
            ? "Runs start in the Lab, like in the game."
            : $"The next run starts in {looks[now]}, with the zombies of area 1. In coop only the host has to set this, and has to play in the editor.",
            now == 0 ? MessageType.Info : MessageType.Warning);
    }
}
