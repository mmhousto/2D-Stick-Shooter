using UnityEngine;
using UnityEngine.UI;

// Opens the menu for the own character, in the main menu
[RequireComponent(typeof(Button))]
public class CustomizeButton : MonoBehaviour
{
    private void Awake()
    {
        GetComponent<Button>().onClick.AddListener(() => CustomizeMenu.Open(gameObject, transform.parent.gameObject));
    }
}
