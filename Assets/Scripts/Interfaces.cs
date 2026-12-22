using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public interface IInteractable
{
    public bool Interactable { get; set; }
    // False for what is used by walking over it
    public bool NeedsButton { get; }
    public void Interact();

}
