using System.Collections;
using System.Collections.Generic;
using Unity.Netcode;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class Health : NetworkBehaviour
{
    public int CurrentHealth { get; private set; }
    public NetworkVariable<int> HealthAmount = new NetworkVariable<int>();
    private Slider healthBar;
    public int maxHealth = 100;
    private bool isColliding;

    private void OnEnable()
    {
        if (CompareTag("Player") && IsOwner)
        {
            healthBar = GameObject.FindWithTag("Health").GetComponent<Slider>();
            CurrentHealth = maxHealth;
            healthBar.value = CurrentHealth;
        }
        else if ((CompareTag("Enemy") || CompareTag("Breakable")))
        {
            healthBar = GetComponentInChildren<Slider>();
            CurrentHealth = maxHealth;
            healthBar.value = CurrentHealth;
        }
        else if (CompareTag("Player"))
        {
            CurrentHealth = maxHealth;
        }

        if (IsOwner)
        {
            HealthAmount.Value = CurrentHealth;
        }

        if (CompareTag("Enemy") || CompareTag("Breakable")) healthBar.gameObject.SetActive(false);
    }

    [Rpc(SendTo.Everyone)]
    public void TakeDamageRpc(int damageToTake)
    {
        if(!IsOwner) return;

        if ((CompareTag("Enemy") || CompareTag("Breakable")) && healthBar != null && !healthBar.gameObject.activeInHierarchy) healthBar.gameObject.SetActive(true);

        CurrentHealth -= damageToTake;
        if (IsServer)
            UpdateHealthServerRpc(CurrentHealth);

        if(healthBar != null)
            healthBar.value = CurrentHealth;

        if (CurrentHealth <= 0 && CompareTag("Player"))
        {
            if (MainManager.players == MainManager.Players.Solo)
                Destroy(gameObject);
            else if (IsHost)
                DestroyPlayerRpc();
            
        }
        else if (CurrentHealth <= 0 && CompareTag("Enemy"))
        {
            XPManager.IncreaseXP(10);
            if(IsServer)
                EnemyPool.instance.enemyPool.Release(GetComponent<EnemyAI>());
        }
        else if (CurrentHealth <= 0 && CompareTag("Breakable"))
        {
            if (MainManager.players == MainManager.Players.Solo)
                Destroy(gameObject);
            else if (IsServer)
                NetworkManager.Destroy(gameObject);
        }

    }

    [Rpc(SendTo.Server)]
    private void UpdateHealthServerRpc(int damage)
    {
        if (!IsOwner) return;
        HealthAmount.Value = CurrentHealth;
    }

    [Rpc(SendTo.Server)]
    private void DestroyPlayerRpc()
    {
        NetworkManager.Destroy(gameObject);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Enemy") && IsOwner)
        {
            isColliding = true;
            StartCoroutine(DealDamage());
        }
    }

    private void OnCollisionExit2D (Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Enemy") && IsOwner)
        {
            isColliding = false;
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.gameObject.CompareTag("Enemy") && IsOwner)
        {
            isColliding = false;
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Enemy") && IsOwner)
        {
            isColliding = false;
        }
    }

    IEnumerator DealDamage()
    {
        while (isColliding)
        {
            TakeDamageRpc(5);
            yield return new WaitForSeconds(0.5f);
        }
    }

    public void GetFullHP()
    {
        if (!IsOwner) return;

        CurrentHealth = maxHealth;
        HealthAmount.Value = CurrentHealth;
        healthBar.value = CurrentHealth;
    }

    public void IncreaseMaxHP()
    {
        if (!IsOwner) return;

        maxHealth = maxHealth + (int)(maxHealth * 0.1f);
        healthBar.maxValue = maxHealth;
        CurrentHealth = maxHealth;
        HealthAmount.Value = CurrentHealth;
        healthBar.value = CurrentHealth;
        Time.timeScale = 1f;
    }

}
