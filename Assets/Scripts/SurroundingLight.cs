using System.Linq;
using UnityEngine;
using UnityEngine.Rendering.Universal;

// The light all around a player shrinks in a dark room (see FuseBox and SecretRoom) and in an ash storm, so only the flashlights on the guns reach far.
// Those are the lights below LeftSpawn and RightSpawn in the player prefab. Runs for every player, on every peer.
public class SurroundingLight : MonoBehaviour
{
    private const float SECONDS_TO_ADAPT = 0.4f;
    private const float RADIUS_IN_THE_DARK = 4f;

    private Light2D around;
    private float radius;
    // 0 in the light, 1 in the dark
    private float darkness;

    private void Awake()
    {
        // The others are on the guns
        around = GetComponentsInChildren<Light2D>(true).First(l => l.transform.parent == transform);
        radius = around.pointLightOuterRadius;
    }

    private void Update()
    {
        float target = FuseBox.IsDark(transform.position) || AshStorm.IsIn(transform.position) ? 1f : 0f;
        darkness = Mathf.MoveTowards(darkness, target, Time.deltaTime / SECONDS_TO_ADAPT);
        around.pointLightOuterRadius = Mathf.Lerp(radius, RADIUS_IN_THE_DARK, darkness);
    }
}
