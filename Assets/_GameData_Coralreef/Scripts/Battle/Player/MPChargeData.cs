using UnityEngine;

/// <summary>
/// MPチャージの各段階の設定を保持するScriptableObject
/// </summary>
[CreateAssetMenu(fileName = "MPChargeData", menuName = "ScriptableObjects/MP Charge Data")]
public class MPChargeData : ScriptableObject
{
    [Tooltip("この段階に到達するのに必要な合計長押し時間（秒）")]
    public float chargeTime;

    [Tooltip("この段階に到達した時に加算されるMP量")]
    public int mpAmount;
}