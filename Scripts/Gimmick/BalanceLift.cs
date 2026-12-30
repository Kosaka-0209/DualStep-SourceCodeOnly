using UnityEngine;
using UnityEngine.UIElements;

public class BalanceLift : MonoBehaviour
{
    public Rigidbody2D leftFloor;
    public Rigidbody2D rightFloor;

    public float moveDistance = 3f;
    public float moveSpeed = 4f;

    //左右の床に箱かプレイヤーが乗っているか
    private bool leftHasBox;
    private bool rightHasBox;

    private Vector2 leftStartPosition;
    private Vector2 rightStartPosition;
    void Start()
    {
        //天秤がつり合ったときに戻る位置を覚えておく
        leftStartPosition = leftFloor.position;
        rightStartPosition = rightFloor.position;
    }

    void FixedUpdate()
    {
        //両方に乗っているときも、両方とも空のときも初期位置に戻す
        Vector2 leftTarget = leftStartPosition;
        Vector2 rightTarget = rightStartPosition;

        //片側だけに乗っているときは、そちらを下げて反対側を上げる
        if(leftHasBox && !rightHasBox)
        { 
            leftTarget += Vector2.down * moveDistance;
            rightTarget += Vector2.up * moveDistance;
        }
        else if(rightHasBox && !leftHasBox)
        {
            leftTarget += Vector2.up * moveDistance;
            rightTarget += Vector2.down * moveDistance;
        }

        //左右の床を同じ速さで目標の高さまで動かす
        leftFloor.MovePosition(Vector2.MoveTowards(leftFloor.position,leftTarget,moveSpeed * Time.fixedDeltaTime));
        rightFloor.MovePosition(Vector2.MoveTowards(rightFloor.position,rightTarget,moveSpeed * Time.fixedDeltaTime));
    }

    public void SetBoxOnPlate(bool isLeftPlate,bool hasBox)
    {
        if(isLeftPlate)
        {
            leftHasBox = hasBox;
        }
        else
        {
            rightHasBox = hasBox;
        }
    }
}
