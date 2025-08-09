using UnityEngine;

namespace Platformer
{
    public class Health : MonoBehaviour
    {
        [SerializeField] int maxHealth = 100;
        [SerializeField] int score = 10;
        [SerializeField] FloatEventChannel playerHealthChannel;

        public int currentHealth;
        public int currentScore;

        public bool IsDead => currentHealth <= 0;

        void Awake()
        {
            currentHealth = maxHealth;
            currentScore = score;
        }

        void Start()
        {
            PublishHealthPercentage();
        }

        public void TakeDamage(int damage)
        {
            currentHealth -= damage;
            currentScore--;
            PublishHealthPercentage();
        }

        void PublishHealthPercentage()
        {
            if (playerHealthChannel != null)
                playerHealthChannel.Invoke(currentHealth / (float)maxHealth);
        }

        public void ApplyFetchedData(int fetchedHealth, int fetchedScore)
        {
            currentHealth = fetchedHealth;
            currentScore = fetchedScore;
            PublishHealthPercentage();
        }

    }
}