using UnityEngine;
using UnityEngine.UIElements;

public class StatusUIController : MonoBehaviour
{
    private VisualElement _barFill;
    private Label _valueLabel;
    private IStatus _status;

    // UI要素を初期化するメソッド
    public void Initialize(UIDocument uiDocument, IStatus status)
    {
        var root = uiDocument.rootVisualElement;
        _barFill = root.Q<VisualElement>("BarFill");
        _valueLabel = root.Q<Label>("Label");
        _status = status;

        UpdateUI();
    }

    // ステータス値の変化に合わせてUIを更新
    public void UpdateUI()
    {
        // バーの幅を計算
        float fillPercentage = (float)_status.CurrentValue / _status.MaxValue;
        _barFill.style.width = new StyleLength(new Length(fillPercentage * 100, LengthUnit.Percent));

        // 数値テキストを更新
        _valueLabel.text = $"{_status.CurrentValue} / {_status.MaxValue}";
    }
}