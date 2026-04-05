using _GameData_Coralreef.Scripts.Battle.Player;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(Collider2D))]
public class EnemyDamageReceiver : MonoBehaviour
{
    // 参照するEnemyHealthコンポーネント
    private EnemyStatus enemyHealth;

    // プレイヤーの照準オブジェクトに設定するタグ
    [SerializeField]
    private string playerCrosshairTag = "Player";

    // プレイヤーの攻撃ボタン名
    [SerializeField]
    private string attackButtonName = "Fire1"; // "Fire1"はデフォルトで左クリックなどに割り当て

    // ダメージ量
    [SerializeField]
    private int damageAmount = 10;
    
    // ダメージを与える間隔（秒）
    [SerializeField]
    private float damageInterval = 0.5f;

    // 最後にダメージを与えた時間
    private float lastDamageTime;

    private void Awake()
    {
        // 自身のGameObjectからEnemyHealthコンポーネントを取得
        enemyHealth = GetComponent<EnemyStatus>();
    }

    /// <summary>
    /// 他のCollider2DがこのオブジェクトのTriggerに重なっている間、毎フレーム呼ばれる
    /// </summary>
    private void OnTriggerStay2D(Collider2D other)
    {
        // 重なってきたオブジェクトがプレイヤーの照準かタグで判定
        if (other.CompareTag(playerCrosshairTag))
        {
            // プレイヤーが攻撃ボタンを押しているか判定
            if (Input.GetButton(attackButtonName))
            {
                // 前回のダメージから指定した時間が経過したか判定
                if (Time.time > lastDamageTime + damageInterval)
                {
                    // 最後にダメージを与えた時間を更新
                    lastDamageTime = Time.time;
                    
                    // EnemyHealthにダメージを伝える
                    Debug.Log($"{damageAmount}のダメージを与えた！");
                    enemyHealth.TakeDamage(damageAmount);
                }
            }
        }
    }
}