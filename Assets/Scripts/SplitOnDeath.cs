using UnityEngine;
using UnityEngine.AI;

// DupeSquare: breaks into smaller enemies when killed
public class SplitOnDeath : MonoBehaviour
{
    public EnemyAI splitInto;
    public int count = 2;
    public float spread = 0.5f;

    // Server in coop, local in solo. What is worth nothing breaks into parts that are worth nothing.
    public void Split(Vector3 position, bool givesXP)
    {
        for (int i = 0; i < count; i++)
        {
            float angle = (45f + 360f * i / count) * Mathf.Deg2Rad;
            Vector3 target = position + new Vector3(Mathf.Cos(angle), Mathf.Sin(angle)) * spread;

            // Next to a wall, the offset could be inside it
            if (!NavMesh.SamplePosition(target, out NavMeshHit hit, 0.25f, NavMesh.AllAreas)) target = position;
            else target = new Vector3(hit.position.x, hit.position.y, position.z);

            EnemyAI part = EnemyPool.instance.Spawn(splitInto, target);
            part.GivesXP = givesXP;
            part.Chase();
        }
    }
}
