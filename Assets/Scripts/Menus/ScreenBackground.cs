using UnityEngine;
using UnityEngine.UI;

// A picture behind a whole menu. Covers every shape of screen without being stretched, what is too much is cut off.
[RequireComponent(typeof(Image))]
public class ScreenBackground : MonoBehaviour
{
    private void Awake()
    {
        Sprite picture = GetComponent<Image>().sprite;
        if (picture == null) return;
        AspectRatioFitter fit = gameObject.AddComponent<AspectRatioFitter>();
        fit.aspectRatio = picture.rect.width / picture.rect.height;
        fit.aspectMode = AspectRatioFitter.AspectMode.EnvelopeParent;
    }
}
