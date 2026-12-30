using UnityEngine;
using UnityEngine.InputSystem;

public class Box : MonoBehaviour
{
    Rigidbody2D rb;
    public GameObject purplePlayer;
    private bool isPulled = false;
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        //最初は箱が横にずれないようにしておく
        LockBox();
    }

    void Update()
    {
        
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        //紫のプレイヤーが押せるように、回転だけを固定する
        if(collision.gameObject == purplePlayer)
        {
            rb.constraints = RigidbodyConstraints2D.FreezeRotation;
            return;
        }

        Rigidbody2D lowerRb = collision.rigidbody;
        if (lowerRb == null) return;
        if(lowerRb.GetComponent<Box>() == null) return;

        for(int i = 0; i < collision.contactCount; i++)
        {
            //横から触れた箱は除き、下から支えている箱だけを見る
            if(collision.GetContact(i).normal.y > 0.5f)
            {
                //下の箱が横に動かないときは、上の箱も固定する
                if((lowerRb.constraints & RigidbodyConstraints2D.FreezePositionX) != 0)
                {
                    LockBox();
                    return;
                }
                rb.constraints = RigidbodyConstraints2D.FreezeRotation;
                //横の速度だけ下の箱に合わせ、落下中の速度はそのままにする
                rb.linearVelocity = new Vector2(lowerRb.linearVelocity.x,rb.linearVelocity.y);
                return;
            }
        }
    }

    //紫のプレイヤーや別の箱から離れたら、横移動を止める
    private void OnCollisionExit2D(Collision2D collision)
    {
        if(collision.gameObject == purplePlayer)
        {
            LockBox();
            return;
        }

        if(collision.gameObject.GetComponent<Box>() != null) LockBox();
    }

    void LockBox()
    {
        //別の箱から離れても、引っ張っている間は固定しない
        if (isPulled) return;
        rb.linearVelocity = new Vector2(rb.linearVelocityX,rb.linearVelocity.y); 
        //床から落ちるように縦方向は固定しない
        rb.constraints = RigidbodyConstraints2D.FreezePositionX | RigidbodyConstraints2D.FreezeRotation;
    }

    public void StartPull()
    {
        isPulled = true;
        rb.constraints = RigidbodyConstraints2D.FreezeRotation;
    }

    public void StopPull()
    {
        isPulled = false;
        LockBox();
    }
}
