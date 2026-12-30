using UnityEditor;
using UnityEngine;

public class VerticalCameraFollow : MonoBehaviour
{
    public Transform yellowPlayer;
    public Transform purplePlayer;
    public StageClear stageClear;

    //目標の高さに追いつくまでの時間の目安
    public float smoothTime = 0.2f;
    //進行方向が見えるようにカメラを少し上にずらす
    public float verticalOffset = 1.5f;

    private bool initialized;
    private float fixedX;
    private float fixedZ;
    private float startCameraY;
    private float startPlayerY;
    private float verticalVelocity;
    void Start()
    {
        
    }

    void Update()
    {
        
    }

    private void LateUpdate()
    {
        if (Time.deltaTime <= 0f) return;
        if (stageClear == null) return;
        //開始演出やカウントダウン中はカメラを追従させない
        if (!stageClear.hasStarted) return;
        if(stageClear.isCleared) return;
        if (Time.timeScale == 0f)return;
        if (yellowPlayer == null || purplePlayer == null) return;
        
        //下にいるキャラが画面から外れにくいように、低い方を基準にする
        float playerY = Mathf.Min(yellowPlayer.position.y,purplePlayer.position.y);

        //追従を始めたときのカメラとプレイヤーの位置を覚えておく
        if(!initialized)
        {
            fixedX = transform.position.x;
            fixedZ = transform.position.z;
            startCameraY = transform.position.y;
            startPlayerY = playerY;
            initialized = true;
        }

        //開始時からの高低差をカメラの高さに反映する
        float targetY = startCameraY + playerY - startPlayerY + verticalOffset;

        //下に戻るときも、開始位置より低い場所は追わない
        targetY = Mathf.Max(startCameraY, targetY);

        //速度が計算できない値になったら一度リセットする
        if(float.IsNaN(verticalVelocity) || float.IsInfinity(verticalVelocity))verticalVelocity = 0f;
        //前のフレームの速度を引き継ぎながら、縦方向だけ滑らかに追いかける
        float nextY = Mathf.SmoothDamp(transform.position.y, targetY, ref verticalVelocity, Mathf.Max(0.01f, smoothTime));

        transform.position = new Vector3(fixedX,nextY,fixedZ);
    }
}
