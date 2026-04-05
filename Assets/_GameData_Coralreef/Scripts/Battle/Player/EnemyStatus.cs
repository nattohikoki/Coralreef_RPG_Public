using UnityEngine;
using UnityEngine.UIElements;

namespace _GameData_Coralreef.Scripts.Battle.Player
{
    public class EnemyStatus : MonoBehaviour
     {
         // IStatus型の変数を宣言
         private IStatus _enemyHp;
     
         // キャラクターの基本ステータスをScriptableObjectなどで定義
         [SerializeField]
         private int _initialEnemyHP = 120;
         [SerializeField]
         private int _maxEnemyHP = 120;
         [SerializeField] private UIDocument _enemyHPUiDocument; // UI Documentをインスペクターからアタッチ
     
         private StatusUIController _enemyHpUI; // HPのUI管理用
         void Awake()
         {
             _enemyHp = new EnemyHP(_initialEnemyHP, _maxEnemyHP);
             // UIコントローラーの初期化
             _enemyHpUI = new StatusUIController();
             _enemyHpUI.Initialize(_enemyHPUiDocument, _enemyHp);
             Debug.Log($"初期HP: {_enemyHp.CurrentValue}");
             _enemyHpUI.UpdateUI();
         }
     
         // ダメージを受けるメソッド
         public void TakeDamage(int damage)
         {
             // インターフェースのメソッドを呼び出すことでHPを減らす
             _enemyHp.ChangeCurrentValue(-damage);
             Debug.Log($"ダメージを受けました。現在のHP: {_enemyHp.CurrentValue}");
     
             // HPの変化をUIに反映
             _enemyHpUI.UpdateUI();
         }
     }
}