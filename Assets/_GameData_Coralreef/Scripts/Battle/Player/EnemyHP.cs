using UnityEngine;

// HPクラス
public class EnemyHP : IStatus
{
    public int MaxValue { get; set; }
    public int CurrentValue { get; set; }
    public int InitialValue { get; private set; }

    public EnemyHP(int initial, int max)
    {
        InitialValue = initial;
        MaxValue = max;
        Initialize();
    }

    public void Initialize()
    {
        CurrentValue = InitialValue;
    }

    public void ChangeMaxValue(int newValue)
    {
        if (newValue < 1) newValue = 1;
        MaxValue = newValue;
        CurrentValue = Mathf.Min(CurrentValue, MaxValue);
    }

    public void ChangeCurrentValue(int amount)
    {
        CurrentValue = Mathf.Clamp(CurrentValue + amount, 0, MaxValue);
    }
    
    public void ResetToInitialValue()
    {
        CurrentValue = InitialValue;
    }
}

