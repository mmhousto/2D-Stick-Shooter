using UnityEngine;

// Shows a tip the first time the player on this machine walks in
[RequireComponent(typeof(Collider2D))]
public class HintArea : MonoBehaviour
{
    private const float SECONDS = 5f;

    [Tooltip("An action like {Jump} shows the key the player has for it")]
    [TextArea(2, 5)] public string hint;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (Health.Local == null || other.gameObject != Health.Local.gameObject) return;
        ObjectiveDisplay.ShowMessage(Controls.Fill(hint), SECONDS);
        gameObject.SetActive(false);
    }
}
