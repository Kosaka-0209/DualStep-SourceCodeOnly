using UnityEngine;
using System.Collections;

public class StageIntro : MonoBehaviour
{
    public Camera mainCamera;
    public Transform cameraStartPoint;
    public Transform cameraDrillPoint;
    public Drill drill;

    public float firstWait = 0.5f;
    public float moveToDrillTime = 1.2f;
    public float drillShowTime = 1.5f;
    public float moveBackTime = 1.2f;
    public bool previewDrillRise = true;

    void Start()
    {
        
    }

    void Update()
    {
        
    }

    public IEnumerator PlayIntro()
    {

        Vector3 startPosition = cameraStartPoint.position;
        Vector3 drillViewPosition = cameraDrillPoint.position;
        //カメラの奥行きはそのままで、画面内の位置だけを動かす
        startPosition.z = mainCamera.transform.position.z;
        drillViewPosition.z = startPosition.z;
        Vector3 originalDrillPosition = Vector3.zero;
        if (drill != null)
        {
            //演出で動かしたドリルを戻せるように、元の位置を控えておく
            drill.StopRising();
            originalDrillPosition = drill.transform.position;
        }

        mainCamera.transform.position = startPosition;
        try
        {
            yield return new WaitForSecondsRealtime(Mathf.Max(0f, firstWait));
            //スタート地点からドリルの位置までカメラを移す
            yield return MoveCamera(startPosition, drillViewPosition, moveToDrillTime);

            //ゲームを止めたまま、ドリルが迫ってくる様子を見せる
            float elapsed = 0f;
            while (elapsed < drillShowTime)
            {
                //最後のフレームで残り時間を超えて動かさないようにする
                float step = Mathf.Min(Time.unscaledDeltaTime, drillShowTime - elapsed);
                elapsed += step;
                if (previewDrillRise && drill != null)
                {
                    drill.transform.position += Vector3.up * drill.riseSpeed * step;
                }
                yield return null;
            }
            yield return MoveCamera(drillViewPosition, startPosition, moveBackTime);
        }
        finally
        {
            //カウントダウンの前にカメラとドリルを元の位置に戻す
            mainCamera.transform.position = startPosition;
            if (drill != null)
            {
                drill.transform.position = originalDrillPosition;
                drill.StopRising();
            }
        }
    }

    private IEnumerator MoveCamera(Vector3 from, Vector3 to, float duration)
    {
        float elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.unscaledDeltaTime;
            float t = Mathf.Clamp01(elapsed / duration);
            //動き始めと止まる直前はカメラをゆっくり動かす
            t = t * t * (3f - 2f * t);
            mainCamera.transform.position = Vector3.Lerp(from, to, t);
            yield return null;
        }
        //移動時間が0のときも目的地に合わせる
        mainCamera.transform.position = to;
    }
}
