public class EndlessEnemy : EnemyAI
{
    // Endless enemies chase from the moment they spawn
    private void Start()
    {
        canFollow = true;
    }
}
