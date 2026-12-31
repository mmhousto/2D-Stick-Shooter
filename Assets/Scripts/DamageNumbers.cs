using System.Collections.Generic;
using TMPro;
using UnityEngine;

// How much a hit takes from an enemy, and in green how much it healed by hurting a player. Can be turned off in the options. Every machine shows it for all hits it hears about.
public class DamageNumbers : MonoBehaviour
{
    private const int MOST = 40;
    private const float SECONDS = 0.7f, RISES = 0.9f;
    // The pellets of one shot are one number
    private const float TOGETHER = 0.1f;
    private const int BIG = 80;
    private const int ORDER = 60;
    private static readonly Color HEALED = new Color(0.35f, 0.85f, 0.29f);

    private class Number
    {
        public TextMeshPro Text;
        public EnemyAI Enemy;
        public int Life, Amount;
        public bool IsHealing;
        public float Age;
        public Vector2 From;
    }

    private static DamageNumbers instance;

    private readonly List<Number> numbers = new List<Number>();

    public static void Show(EnemyAI enemy, int amount) => Show(enemy, amount, false);

    public static void ShowHealed(EnemyAI enemy, int amount) => Show(enemy, amount, true);

    private static void Show(EnemyAI enemy, int amount, bool isHealing)
    {
        if (!GameSettings.DamageNumbers.IsOn) return;
        // Goes with the level
        if (instance == null) instance = new GameObject("Damage Numbers").AddComponent<DamageNumbers>();
        instance.Add(enemy, amount, isHealing);
    }

    private void Add(EnemyAI enemy, int amount, bool isHealing)
    {
        Number number = numbers.Find(n => n.Text.enabled && n.Enemy == enemy && n.Life == enemy.Lives && n.IsHealing == isHealing && n.Age < TOGETHER);
        if (number == null)
        {
            number = numbers.Find(n => !n.Text.enabled);
            if (number == null && numbers.Count >= MOST) return;
            if (number == null) numbers.Add(number = Create());
            number.Enemy = enemy;
            number.Life = enemy.Lives;
            number.IsHealing = isHealing;
            number.Amount = 0;
            number.Age = 0f;
            number.From = (Vector2)enemy.transform.position + new Vector2(Random.Range(-0.3f, 0.3f), 0.5f);
        }
        number.Amount += amount;
        number.Text.text = isHealing ? $"+{number.Amount}" : number.Amount.ToString();
        number.Text.color = isHealing ? HEALED : number.Amount >= BIG ? MenuUI.YELLOW : Color.white;
        number.Text.fontSize = number.Amount >= BIG ? 4.5f : 3.2f;
        number.Text.enabled = true;
    }

    private Number Create()
    {
        TextMeshPro text = new GameObject("Number").AddComponent<TextMeshPro>();
        text.transform.SetParent(transform, false);
        HudFont.Use(text);
        text.alignment = TextAlignmentOptions.Center;
        text.textWrappingMode = TextWrappingModes.NoWrap;
        text.sortingOrder = ORDER;
        return new Number { Text = text };
    }

    private void Update()
    {
        foreach (Number number in numbers)
        {
            if (!number.Text.enabled) continue;
            number.Age += Time.deltaTime;
            float progress = number.Age / SECONDS;
            if (progress >= 1f)
            {
                number.Text.enabled = false;
                continue;
            }
            number.Text.transform.position = number.From + Vector2.up * (RISES * (1f - (1f - progress) * (1f - progress)));
            number.Text.alpha = Mathf.Clamp01(3f - 3f * progress);
        }
    }
}
