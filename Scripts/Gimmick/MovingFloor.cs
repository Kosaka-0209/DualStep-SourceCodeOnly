using UnityEngine;

public class MovingFloor : MonoBehaviour
{
    //開始位置から折り返し地点までの移動量
    public Vector2 moveOffset = new Vector2(0f, 3f);
    public float moveSpeed = 2f;
    private Rigidbody2D rb;

    private Vector2 startPosition;
    private Vector2 endPosition;
    private Vector2 targetPosition;
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        startPosition = rb.position;
        //ステージに配置した位置を基準に行き先を決める
        endPosition = startPosition + moveOffset;
        targetPosition = endPosition;
    }

    void FixedUpdate()
    {
        Vector2 nextPosition = Vector2.MoveTowards(rb.position,targetPosition,moveSpeed * Time.fixedDeltaTime);
        rb.MovePosition(nextPosition);

        //目的地との誤差が十分小さくなったら折り返す
        if(Vector2.Distance(nextPosition,targetPosition) < 0.001f)
        {
            if(targetPosition == endPosition)
            {
                targetPosition = startPosition;
            }
            else
            {
                targetPosition = endPosition;
            }
        }
    }
}
