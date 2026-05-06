using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraScript : MonoBehaviour
{
    public GameObject targetObject; // カメラが追従する対象オブジェクト
    private Vector3 targetPosition; // カメラが追従する対象オブジェクトの位置
    public float zoomSpeed = 100f; // カメラがズームする速さ
    public float minDistance = 1f; // カメラと対象オブジェクトとの最短距離制限
    public float maxDistance = 10f; // カメラと対象オブジェクトとの最長距離制限
    public float cameraRotateSpeed = 1000f; // カメラの回転速度
    public float minVerticalAngle = -70f; // カメラの垂直回転を制限する下向きの最小角度
    public float maxVerticalAngle = 70f; // カメラの垂直回転を制限する上向きの最大角度
    private RaycastHit hit; // 光線と物体の衝突情報
    public LayerMask obstacleLayer; // 障害物とするレイヤー
    public bool nearObstacle = false; // プレイヤーが障害物に近い時のフラグ
    public float defaultDistance = 3f; // nearObstacleをfalseにする条件となるカメラとプレイヤー間の距離
    private bool firstLateUpdate = true; //add 最初の一度だけ呼ばれるコードのフラグ

    // Start is called before the first frame update
    void Start()
    {
        // targetPositionの位置を初期化
        //targetPosition = targetObject.transform.position;
    }

    // Updateメソッドのあとに呼ばれるメソッド
    void LateUpdate()
    {
        //add 追従する対象オブジェクトが存在するとき
        if (targetObject != null)
        {
            //add 最初の一度だけ呼ばれるコード
            if (firstLateUpdate)
            {
                //add プレイヤーの出現座標を取得
                targetPosition = targetObject.transform.position;
                // もう用済みなのでフラグを折る（falseにする）
                firstLateUpdate = false;
            }

            // プレイヤーが障害物から離れているとき
            if (!nearObstacle)
            {
                // targetの移動量分、カメラも移動する
                transform.position += targetObject.transform.position - targetPosition;
            }

            targetPosition = targetObject.transform.position;

            // カメラが対象オブジェクトへ向く
            transform.LookAt(targetPosition);

            // カメラと対象オブジェクトの間の距離を定義
            float distance = Vector3.Distance(transform.position, targetPosition);

            // マウスホイールの回転量
            float scroll = Input.GetAxis("Mouse ScrollWheel");

            // マウスホイールを入力していたら
            if (scroll != 0.0f)
            {
                // マウスホイールが上に回されている＆カメラが最短距離より対象オブジェクトから離れている
                if (scroll > 0 && distance > minDistance)
                {
                    // カメラが対象オブジェクトの方向に移動してズームイン
                    transform.position += transform.forward * zoomSpeed * Time.deltaTime;
                }
                // マウスホイールが下に回されている＆カメラが最長距離より対象オブジェクトに近づいている
                else if (scroll < 0 && distance < maxDistance)
                {
                    // カメラが対象オブジェクトの方向から離れてズームアウト
                    transform.position -= transform.forward * zoomSpeed * Time.deltaTime;
                }
            }

            // マウスの移動量を定義
            float mouseInputX = Input.GetAxis("Mouse X");
            float mouseInputY = Input.GetAxis("Mouse Y");

            // マウスの左クリックを押している場合
            if (Input.GetMouseButton(0))
            {
                // 対象オブジェクトの位置のY軸を中心に、カメラが回転（公転）する
                transform.RotateAround(targetPosition, Vector3.up, mouseInputX * Time.deltaTime * cameraRotateSpeed);

                // 対象オブジェクトの位置を中心に、カメラの右方向を軸としてカメラが回転(公転)する
                transform.RotateAround(targetPosition, transform.right, mouseInputY * Time.deltaTime * -cameraRotateSpeed);

                // 現在のカメラのローカルな前方ベクトルを取得し、水平面に対する角度を計算
                float angleToHorizontalPlane = Vector3.Angle(transform.forward, Vector3.up) - 90f;

                // カメラの垂直角度が制限範囲を超える場合、制限範囲内に補正
                if (angleToHorizontalPlane + mouseInputY * Time.deltaTime * -10f < minVerticalAngle)
                {
                    // カメラを指定された下向きの最小角度まで戻す必要なマウスのY軸の入力量を計算
                    mouseInputY = (minVerticalAngle - angleToHorizontalPlane) / (-10f * Time.deltaTime);
                }
                else if (angleToHorizontalPlane + mouseInputY * Time.deltaTime * -10f > maxVerticalAngle)
                {
                    // カメラを指定された上向きの最大角度まで戻す必要なマウスのY軸の入力量を計算
                    mouseInputY = (maxVerticalAngle - angleToHorizontalPlane) / (-10f * Time.deltaTime);
                }

                // 補正された mouseInputY を使用して、カメラを対象オブジェクトの周りで垂直方向に回転
                transform.RotateAround(targetPosition, transform.right, mouseInputY * Time.deltaTime * -10f);
            }

            // カメラと対象オブジェクトの間に障害物がある場合
            if (Physics.Linecast(targetPosition, transform.position, out hit, obstacleLayer))
            {
                // 障害物の位置にカメラを移動させる
                transform.position = hit.point;
                nearObstacle = true;
            }

            // カメラと対象オブジェクトの間に引かれた光線を視覚的に確認できるようにする
            Debug.DrawLine(targetPosition, transform.position, Color.red, 0f, false);

            // カメラとプレイヤーが一定距離以上離れた場合
            if (distance > defaultDistance)
            {
                nearObstacle = false;
            }
        }
    }
}