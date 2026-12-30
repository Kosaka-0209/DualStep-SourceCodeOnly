using UnityEngine;
using UnityEngine.InputSystem;

public class PurplePull : MonoBehaviour
{
    private Rigidbody2D rb;
    private Box grabbedBox;
    private DistanceJoint2D grabJoint;

    private bool grabHeld;
    private float initialHeightDiffernce;
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        //ゲームパッドが外れたときも箱を離せるよう、毎回入力を取り直す
        grabHeld = false;
        Gamepad pad = Gamepad.current;
        if(pad != null )
        {
            grabHeld = pad.rightTrigger.isPressed;
        }
        if(!grabHeld )
        {
            ReleaseBox();
        }
    }

    private void FixedUpdate()
    {
        if(grabbedBox == null)
        {
            //箱が消えたらプレイヤー側に残ったジョイントも外す
            if(grabJoint !=  null)
            {
                ReleaseBox();
            }
            return;
        }

        Rigidbody2D boxRb = grabbedBox.GetComponent<Rigidbody2D>();
        float heightDifference = rb.position.y - boxRb.position.y;
        //つかんだときから高低差が0.3を超えて変わったら手を離す
        if(Mathf.Abs(heightDifference - initialHeightDiffernce) > 0.3f)
        {
            ReleaseBox();
        }
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        if (!grabHeld) return;
        //一度につかめる箱は1つだけ
        if (grabbedBox != null) return;

        Box box  = collision.gameObject.GetComponent<Box>();
        if (box == null) return;

        for(int i = 0; i < collision.contactCount; i++)
        {
            //箱の上に乗っているだけではつかめないよう、側面に触れているか調べる
            if(Mathf.Abs(collision.GetContact(i).normal.x) > 0.5f)
            {
                GrabBox(box);
                return;
            }
        }
    }

    void GrabBox(Box box)
    {
        Rigidbody2D boxRb = box.GetComponent<Rigidbody2D>();
        if(boxRb == null) return;

        grabbedBox = box;
        grabbedBox.StartPull();
        //段差で箱と離れたかを判定するため、最初の高低差を覚えておく
        initialHeightDiffernce = rb.position.y - boxRb.position.y;

        grabJoint = gameObject.AddComponent<DistanceJoint2D>();
        grabJoint.autoConfigureConnectedAnchor = false;
        grabJoint.autoConfigureDistance = false;

        grabJoint.connectedBody = boxRb;
        grabJoint.anchor = Vector2.zero;
        grabJoint.connectedAnchor = Vector2.zero;

        //つかんだときの距離を上限にして、箱を押すときは近づけるようにする
        grabJoint.distance = Vector2.Distance(rb.position,boxRb.position);
        grabJoint.maxDistanceOnly = true;
        //つかんでいる間も箱とプレイヤーがすり抜けないようにする
        grabJoint.enableCollision = true;
    }

    void ReleaseBox()
    {
        if(grabJoint != null)
        {
            //ジョイントが削除される前に引っ張る力を止める
            grabJoint.enabled = false;
            Destroy(grabJoint);
            grabJoint = null;
        }

        if(grabbedBox != null)
        {
            grabbedBox.StopPull();
            grabbedBox = null;
        }
    }

    private void OnDisable()
    {
        //操作を止めたときに箱をつかんだままにしない
        ReleaseBox();
    }

    public bool IsPulling(float horizontalInput)
    {
        if(grabbedBox ==  null) return false;

        float directionFromBox = rb.position.x - grabbedBox.transform.position.x;

        //箱から離れる向きに入力したときだけ引く動きにする
        if(horizontalInput * directionFromBox > 0.01f)
        {
            return true;
        }
        return false;
    }

    //引く動作中にキャラを箱の方へ向けるために使う
    public bool IsBoxOnLeft()
    {
        if (grabbedBox == null) return false;
        return grabbedBox.transform.position.x < rb.position.x;
    }
}
