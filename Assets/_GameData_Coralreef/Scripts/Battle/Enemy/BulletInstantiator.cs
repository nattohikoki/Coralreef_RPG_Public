using UnityEngine;
using r = UnityEngine.Random;
using Cysharp.Threading.Tasks;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;
using System;
using _GameData_Coralreef.Scripts.Battle;
using Nattohikoki_Utility;

enum Direction
{
    Above = 0,
    Below = 1,
    Left = 2,
    Right = 3,
}

public class BulletInstantiator : MonoBehaviour
{
    [SerializeField]
    private int bulletNum = 100;
    [SerializeField]
    private GridData _gridData;
    [SerializeField]
    private AssetReference _reference;

    private Direction _direction;
    [SerializeField]
    public float _speed = 5;

    async UniTaskVoid Start()
    {
        await AttackSequence();
    }

    async UniTask AttackSequence()
    {
        for (int i = 0; i < bulletNum; i++)
        {
            await InstantiateBullet(); // 弾が生成されるまで待機
            await UniTask.Delay(TimeSpan.FromSeconds(0.4f));
        }
    }

    async UniTask InstantiateBullet()
    {
        int dir = r.Range(0, 4);
        int column = 0;
        Vector3 pos = Vector3.zero;
        Quaternion rot = Quaternion.identity;
        Vector3 shootVector = Vector3.zero;

        switch ((Direction)dir)
        {
            case Direction.Above:
                column = r.Range(0, _gridData.gridNum_x);
                pos = new Vector3(_gridData.gridLeftmostPos + _gridData.gridWidth * (0.5f + column),
                    _gridData.gridUppermostPos + _gridData.gridUpperOffset, 0);
                rot = Quaternion.Euler(0, 0, 180);
                shootVector = Vector3.down * _speed;
                break;
            case Direction.Below:
                column = r.Range(0, _gridData.gridNum_x);
                pos = new Vector3(_gridData.gridLeftmostPos + _gridData.gridWidth * (0.5f + column),
                    _gridData.gridLowermostPos + _gridData.gridLowerOffset, 0);
                rot = Quaternion.Euler(0, 0, 0);
                shootVector = Vector3.up * _speed;
                break;
            case Direction.Left:
                column = r.Range(0, _gridData.gridNum_y);
                pos = new Vector3(_gridData.gridLeftmostPos + _gridData.gridLeftOffset,
                    _gridData.gridUppermostPos - _gridData.gridHeight * (0.5f + column), 0);
                rot = Quaternion.Euler(0, 0, -90);
                shootVector = Vector3.right * _speed;
                break;
            case Direction.Right:
                column = r.Range(0, _gridData.gridNum_y);
                pos = new Vector3(_gridData.gridRightmostPos + _gridData.gridRightOffset,
                _gridData.gridUppermostPos - _gridData.gridHeight * (0.5f + column), 0);
                rot = Quaternion.Euler(0, 0, 90);
                shootVector = Vector3.left * _speed;
                break;
        }

        // 非同期処理を await で待機
        AsyncOperationHandle handle = _reference.InstantiateAsync(pos, rot);
        await handle;
        
        #if UNITY_EDITOR
            var allDirections = (Direction[])Enum.GetValues(typeof(Direction));
            EditorOnlyDebug.Log($"Shooted: {allDirections[dir]}, {column}");
        #endif

        if (handle.Status == AsyncOperationStatus.Succeeded)
        {
            GameObject newBullet = (GameObject)handle.Result;
            Rigidbody2D rb = newBullet.GetComponent<Rigidbody2D>();
            if (rb != null)
            {
                rb.linearVelocity = shootVector;
            }
        }

        // ハンドルを適切に解放
        // if (handle.Status == AsyncOperationStatus.Succeeded)
        // {
        //     Addressables.Release(handle);
        // }
    }
}