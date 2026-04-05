using UnityEngine;
using R3;

public class EnemyHealth : MonoBehaviour
{
    [SerializeField]
    private int maxHealth = 100;

    private int currentHealth;

    private void Awake()
    {
        currentHealth = maxHealth;
    }

    // オブジェクトが破棄される時に呼ばれる
    private void OnDestroy()
    {
        // SubjectをDisposeしてリソースを解放する
        //onDeath.Dispose();
    }

    public void TakeDamage(int damage)
    {
        if (currentHealth <= 0)
        {
            return;
        }

        currentHealth -= damage;

        if (currentHealth <= 0)
        {
            currentHealth = 0;
            Debug.Log("HPが0になりました。");

            // --- R3での変更点 ---
            // OnNextメッセージを流して、OnDeathイベントを購読している
            // オブジェクトに死亡したことを通知する
            //onDeath.OnNext(Unit.Default);
            // --------------------
        }
    }
}