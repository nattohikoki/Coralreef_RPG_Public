public interface IStatus
{
    int MaxValue { get; set; }
    int CurrentValue { get; set; }
    int InitialValue { get; }

    void Initialize();
    void ChangeMaxValue(int newValue);
    void ChangeCurrentValue(int amount);
    void ResetToInitialValue();
}