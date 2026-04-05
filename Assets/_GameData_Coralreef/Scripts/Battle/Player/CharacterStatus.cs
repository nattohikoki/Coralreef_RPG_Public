using UnityEngine;
using UnityEngine.UIElements;

public class CharacterStatus : MonoBehaviour
{
    // IStatus型の変数を宣言
    private IStatus _hp;
    private IStatus _mp;

    // キャラクターの基本ステータスをScriptableObjectなどで定義
    [SerializeField]
    private int _initialHP = 120;
    [SerializeField]
    private int _initialMP = 50;
    [SerializeField]
    private int _maxHP = 120;
    [SerializeField]
    private int _maxMP = 120;
    [SerializeField] private UIDocument _HPUiDocument; // UI Documentをインスペクターからアタッチ
    [SerializeField] private UIDocument _MPUiDocument;

    private StatusUIController _hpUI; // HPのUI管理用
    public StatusUIController _mpUI; // MPのUI管理用

    void Awake()
    {
        // コンストラクタを呼び出して具体的なクラスのインスタンスを生成
        // この時点で public HP(int initialMax) が実行される
        _hp = new HP(_initialHP, _maxHP);
        _mp = new MP(_initialMP, _maxMP);
        // UIコントローラーの初期化
        _hpUI = new StatusUIController();
        _hpUI.Initialize(_HPUiDocument, _hp);

        _mpUI = new StatusUIController();
        _mpUI.Initialize(_MPUiDocument, _mp);

        Debug.Log($"初期HP: {_hp.CurrentValue}");
        Debug.Log($"初期MP: {_mp.CurrentValue}");

        _hpUI.UpdateUI();
        _mpUI.UpdateUI();
        var mpCharger = GetComponent<MPCharger>();

        // 3. MPChargerに、操作対象となるMPインスタンスを渡す
        if (mpCharger != null)
        {
            mpCharger.Setup(_mp);
        }
        else
        {
            Debug.LogError("MPCharger component not found on the player!");
        }
    }

    // ダメージを受けるメソッド
    public void TakeDamage(int damage)
    {
        // インターフェースのメソッドを呼び出すことでHPを減らす
        _hp.ChangeCurrentValue(-damage);
        Debug.Log($"ダメージを受けました。現在のHP: {_hp.CurrentValue}");

        // HPの変化をUIに反映
        _hpUI.UpdateUI();
    }
}