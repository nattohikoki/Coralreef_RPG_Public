using UnityEngine;

public class EnemyMovement : MonoBehaviour
{
    // 巡回する地点のリスト。Inspectorから設定する
    [SerializeField]
    private Transform[] waypoints;

    // 移動速度
    [SerializeField]
    private float moveSpeed = 2f;

    // 現在の目標地点のインデックス
    private int currentWaypointIndex = 0;

    // Update is called once per frame
    private void Update()
    {
        // 巡回地点が設定されていなければ何もしない
        if (waypoints.Length == 0)
        {
            return;
        }

        // 現在の目標地点を取得
        Transform targetWaypoint = waypoints[currentWaypointIndex];

        // 目標地点に向かって移動する
        transform.position = Vector3.MoveTowards(
            transform.position,
            targetWaypoint.position,
            moveSpeed * Time.deltaTime
        );

        // 目標地点に到達したか判定
        if (Vector3.Distance(transform.position, targetWaypoint.position) < 0.1f)
        {
            // 次の目標地点のインデックスに更新
            currentWaypointIndex++;

            // もし最後の地点に到達したら、最初の地点に戻る
            if (currentWaypointIndex >= waypoints.Length)
            {
                currentWaypointIndex = 0;
            }
        }
    }

    // Sceneビューに移動経路を可視化するための処理
    private void OnDrawGizmos()
    {
        if (waypoints == null || waypoints.Length < 2)
        {
            return;
        }

        Gizmos.color = Color.green;
        for (int i = 0; i < waypoints.Length - 1; i++)
        {
            if (waypoints[i] != null && waypoints[i+1] != null)
            {
                Gizmos.DrawLine(waypoints[i].position, waypoints[i+1].position);
            }
        }

        if (waypoints[waypoints.Length-1] != null && waypoints[0] != null)
        {
            Gizmos.DrawLine(waypoints[waypoints.Length-1].position, waypoints[0].position);
        }
    }
}