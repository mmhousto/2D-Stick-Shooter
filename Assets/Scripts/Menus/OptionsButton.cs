using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

// Opens the options, in the main menu and in the pause menu
[RequireComponent(typeof(Button))]
public class OptionsButton : MonoBehaviour
{
    [Tooltip("The controls a player can change")]
    public InputActionAsset actions;

    private void Awake()
    {
        GetComponent<Button>().onClick.AddListener(Open);
        // Push to talk already works in the lobby
        Controls.Use(actions);
    }

    // The menu this button is in makes room for the options
    private void Open()
    {
        OptionsMenu.Open(gameObject, transform.parent.gameObject, actions);
    }
}
