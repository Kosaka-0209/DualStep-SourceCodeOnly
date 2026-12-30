using UnityEngine;

public class IceEnemy : MonoBehaviour
{
    //待機中、氷を構えたとき、押し出すときの順に使う
    public Sprite idleSprite;
    public Sprite loadSprite;
    public Sprite pushSprite;

    public IceBlock icePrefab;
    public Transform firePoint;

    public bool shootLeft = true;

    public float waitTime = 3f;
    public float loadTime = 0.6f;
    public float pushTime = 0.2f;

    public float iceSpeed = 4f;

    public Rigidbody2D[] players;
    private SpriteRenderer spriteRenderer;
    private Vector2[] startPositions;

    //0は待機中、1は発射準備中、2は発射直後
    private int state;
    private float timer;
    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();

        //復帰先はプレイヤーごとに覚えておく
        startPositions = new Vector2[players.Length];

        for (int i = 0; i < players.Length; i++)
        {
            if (players[i] != null)
            {
                startPositions[i] = players[i].position;
            }
        }

        //氷を飛ばす方向に敵を向ける
        spriteRenderer.flipX = !shootLeft;

        spriteRenderer.sprite = idleSprite;
        timer = waitTime;
    }

    void Update()
    {
        //ポーズ中やゲーム開始前は発射を待つ
        if (Time.timeScale == 0f)
        {
            return;
        }

        timer -= Time.deltaTime;

        if (timer > 0f)
        {
            return;
        }

        if (state == 0)
        {
            //発射のタイミングが分かるように、先に氷を構える
            spriteRenderer.sprite = loadSprite;

            state = 1;
            timer = loadTime;
        }
        else if (state == 1)
        {
            //氷を押し出す動きに合わせて発射する
            spriteRenderer.sprite = pushSprite;

            ShootIce();

            state = 2;
            timer = pushTime;
        }
        else
        {
            //押し出す動きが終わったら次の発射まで待つ
            spriteRenderer.sprite = idleSprite;

            state = 0;
            timer = waitTime;
        }
    }

    void ShootIce()
    {
        if (icePrefab == null || firePoint == null)
        {
            return;
        }

        IceBlock ice = Instantiate(icePrefab,firePoint.position,Quaternion.identity);

        if(HazardAudio.Instance != null)
        {
            //発射位置がカメラから遠いほど音を小さくする
            HazardAudio.Instance.PlayIceLaunch(firePoint.position);
        }

        float direction = 1f;

        if (shootLeft)
        {
            direction = -1f;
        }

        //左に飛ばすときは移動方向にマイナスを渡す
        ice.Initialize(direction, iceSpeed, this);
    }

    public void RespawnPlayer(Rigidbody2D player)
    {
        //指定されたプレイヤーだけを開始位置に戻す
        for (int i = 0; i < players.Length; i++)
        {
            if (players[i] == player)
            {
                //復帰した直後に滑ったり回ったりしないようにする
                player.linearVelocity = Vector2.zero;
                player.angularVelocity = 0f;

                player.position = startPositions[i];
                return;
            }
        }
    }
}

