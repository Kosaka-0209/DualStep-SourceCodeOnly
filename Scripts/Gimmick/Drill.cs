using UnityEngine;

public class Drill : MonoBehaviour
{
    public float riseSpeed = 1.5f;
    public float startDelay = 2f;
    private float timer;
    private bool isMovning;
    private bool isWaiting;

    void Update()
    {
        //待ち時間が過ぎたら上昇を始める
        if (isWaiting)
        {
            timer -= Time.deltaTime;
            if (timer <= 0f)
            {
                isWaiting = false;
                isMovning = true;
            }
        }
        if (isMovning)
        {
            transform.position += Vector3.up * riseSpeed * Time.deltaTime;
        }
    }

    public void StartRising()
    {
        //開始の合図を受けてから待ち時間を数える
        timer = Mathf.Max(0f, startDelay);
        isWaiting = true;
        isMovning = false;
    }

    //待機中に止めた場合も、後から動き出さないようにする
    public void StopRising()
    {
        isWaiting = false;
        isMovning = false;
        timer = 0f;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        //ドリルに触れたプレイヤーの死亡処理を呼ぶ
        PlayerDeath player = other.GetComponent<PlayerDeath>();
        if (player != null)
        {
            player.Die();
        }
    }
}
