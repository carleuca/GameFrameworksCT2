using UnityEngine;

public class HealthSystem : MonoBehaviour
{
    [SerializeField] private int maxHealth = 3;
    private int currentHealth;
    private GameUI gameUI;

    private AudioSource audioSource;
    [SerializeField] private AudioClip damageSound;
    [SerializeField] private AudioClip gameOverSound;

    void Start()
    {
        currentHealth = maxHealth;
        gameUI = FindAnyObjectByType<GameUI>();

        if (gameUI != null)
        {
            gameUI.UpdateHealthBar(currentHealth, maxHealth);
        }
        audioSource = GetComponent<AudioSource>();
    }

    public void TakeDamage()
    {
        if (currentHealth <= 0) return;

        currentHealth--;

        if (gameUI != null)
        {
            gameUI.UpdateHealthBar(currentHealth, maxHealth);
        }

        Debug.Log("Health: " + currentHealth);

        if (currentHealth == 0)
        {

            audioSource.PlayOneShot(gameOverSound);
            Debug.Log("Player has no health left!");
        }
        if (audioSource != null && damageSound != null)
        {
            audioSource.PlayOneShot(damageSound);
        }
    }

}
