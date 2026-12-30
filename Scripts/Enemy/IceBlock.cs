using UnityEngine;

public class IceBlock : MonoBehaviour
{
    public float lifeTime = 10f;

    private Rigidbody2D rb;
    private IceEnemy owner;

    private float direction;
    private float speed;
    private bool hasHit;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }
    void Start()
    {
    }

    public void Initialize(float shootDirection,float moveSpeed,IceEnemy shooter)
    {
        //発射した敵から氷の向きと速さを受け取る
        direction = shootDirection;
        speed = moveSpeed;
        owner = shooter;
        rb.linearVelocity = new Vector2(direction * speed, 0f);
    }

    void Update()
    {
        lifeTime -= Time.deltaTime;
        //落下速度は変えず、横方向だけ一定の速さに保つ
        Vector2 velocity = rb.linearVelocity;
        velocity.x = direction * speed;
        rb.linearVelocity = velocity;
        //誰にも当たらなかった氷も時間が来たら消す
        if (lifeTime <= 0f)
        {
            Destroy(gameObject);
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        //同じ氷で何度も滑らないようにする
        if (hasHit) return;
        PlayerController player = collision.gameObject.GetComponentInParent<PlayerController>();
        if(player != null)
        {
            hasHit = true;
            if (HazardAudio.Instance != null) HazardAudio.Instance.PlayIceHit();
            //氷に当たったプレイヤーを滑らせて、氷は消す
            PlayerIceSlip slip = player.GetComponentInParent<PlayerIceSlip>();
            if (slip != null) slip.StartSlip();
            Destroy(gameObject);
            return;
        }

        for (int i = 0; i < collision.contactCount; i++)
        {
            ContactPoint2D contact = collision.GetContact(i);

            //床の上はそのまま進み、壁に当たったら壁の向きに合わせて跳ね返る
            if (Mathf.Abs(contact.normal.x) > 0.5f)
            {
                if (contact.normal.x > 0f)
                {
                    direction = 1f;
                }
                else
                {
                    direction = -1f;
                }

                //落下中でも横方向だけ反転させる
                Vector2 velocity = rb.linearVelocity;
                velocity.x = direction * speed;
                rb.linearVelocity = velocity;

                //接触点が複数あっても、向きを変えるのは一度だけ
                return;
            }
        }
    }
}
