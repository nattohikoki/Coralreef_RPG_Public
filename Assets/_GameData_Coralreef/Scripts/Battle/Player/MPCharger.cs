using UnityEngine;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using System;

public class MPCharger : MonoBehaviour
{
    [Header("チャージ設定")]
    [Tooltip("チャージの段階設定リスト。chargeTimeが小さい順に並べてください。")]
    [SerializeField]
    private List<MPChargeData> chargeStages;

    [Tooltip("チャージを開始するキー")]
    [SerializeField]
    private KeyCode chargeKey = KeyCode.C;
    private CharacterStatus characterStatus;
    private PlayerMoveGrid playerMoveGrid;

    // --- 内部ステータス ---
    private float chargeTimer = 0f;
    private int currentStageIndex = 0;
    private bool isCharging = false;
    
    // [追加] 最後のステージ繰り返し用の変数
    private bool isRepeatingLastStage = false;
    private float repeatInterval = 0f;
    private int repeatAmount = 0;
    private float nextRepeatTime = 0f;
    [SerializeField]
    private float delayAllowMoveTime = 0.5f;

    private IStatus playerMP; 
    
    void OnEnable()
    {
        playerMoveGrid = GetComponent<PlayerMoveGrid>();
        characterStatus = GetComponent<CharacterStatus>();
        ResetCharge();
    }
    
    public void Setup(IStatus mp)
    {
        playerMP = mp;
    }

    void Update()
    {
        if (playerMP == null) return;
        
        HandleChargeInput();
    }

    // [変更] HandleChargeInputメソッドを繰り返し処理に対応させる
    private void HandleChargeInput()
    {
        if (Input.GetKeyDown(chargeKey))
        {
            playerMoveGrid.CanMove = false;
            isCharging = true;
        }

        if (isCharging && Input.GetKey(chargeKey))
        {
            chargeTimer += Time.deltaTime;

            // [変更] 繰り返しモードかどうかで処理を分岐
            if (isRepeatingLastStage)
            {
                // --- 繰り返しフェーズの処理 ---
                if (chargeTimer >= nextRepeatTime)
                {
                    playerMP.ChangeCurrentValue(repeatAmount);
                    characterStatus._mpUI.UpdateUI();
                    Debug.Log($"チャージ繰り返し！ MPを {repeatAmount} 回復！ (合計時間: {chargeTimer:F2}秒)");
                    // 次の回復時間を設定
                    nextRepeatTime += repeatInterval;
                }
            }
            else if (currentStageIndex < chargeStages.Count)
            {
                // --- 通常のチャージ段階の処理 ---
                if (chargeTimer >= chargeStages[currentStageIndex].chargeTime)
                {
                    int amount = chargeStages[currentStageIndex].mpAmount;
                    playerMP.ChangeCurrentValue(amount);
                    characterStatus._mpUI.UpdateUI();
                    Debug.Log($"チャージ段階 {currentStageIndex + 1} 到達！ MPを {amount} 回復！ (合計時間: {chargeTimer:F2}秒)");

                    currentStageIndex++;
                    
                    // [追加] もしこれが最後のステージだったら、繰り返し設定を行う
                    if (currentStageIndex >= chargeStages.Count)
                    {
                        SetupLastStageRepeat();
                    }
                }
            }
        }

        if (Input.GetKeyUp(chargeKey))
        {
            ResetCharge();
        }
    }

    // [変更] ResetChargeメソッドに繰り返し用変数のリセットを追加
    private void ResetCharge()
    {
        if (isCharging)
        {
            Debug.Log("チャージ中断・リセット");
        }
        isCharging = false;
        DelayAllowMove();
        chargeTimer = 0f;
        currentStageIndex = 0;
        
        // [追加] 繰り返し状態もリセット
        isRepeatingLastStage = false; 
    }

    async private void DelayAllowMove()
    {
        await UniTask.Delay(TimeSpan.FromSeconds(delayAllowMoveTime));
        playerMoveGrid.CanMove = true;
    }
    
    public void CancelCharge()
    {
        if (isCharging)
        {
            Debug.Log("外部要因によりチャージが中断されました。");
            ResetCharge();
        }
    }

    // [追加] 最終段階の繰り返し処理を設定するメソッド
    private void SetupLastStageRepeat()
    {
        // ステージが設定されていなければ何もしない
        if (chargeStages.Count == 0) return;

        Debug.Log("最終段階に到達。繰り返しモードに移行します。");
        isRepeatingLastStage = true;
        
        int lastIndex = chargeStages.Count - 1;
        repeatAmount = chargeStages[lastIndex].mpAmount;

        if (chargeStages.Count > 1)
        {
            // ステージが2つ以上あれば、最後の2つの時間差を間隔とする
            float lastTime = chargeStages[lastIndex].chargeTime;
            float previousTime = chargeStages[lastIndex - 1].chargeTime;
            repeatInterval = lastTime - previousTime;
        }
        else
        {
            // ステージが1つしかない場合、その時間をそのまま間隔とする
            repeatInterval = chargeStages[lastIndex].chargeTime;
        }

        // 間隔が0以下になるのを防ぐ
        if (repeatInterval <= 0)
        {
            Debug.LogWarning("繰り返し間隔が0以下です。安全のため1秒に設定します。");
            repeatInterval = 1f;
        }

        // 次に回復する時間をセット
        nextRepeatTime = chargeTimer + repeatInterval;
    }
}