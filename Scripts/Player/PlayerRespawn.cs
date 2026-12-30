using UnityEngine;

public class PlayerRespawn : MonoBehaviour
{
    //この高さより下に落ちたらスタート地点に戻す
    public float fallY = -8f;
    private Vector2 startPosition;
    private Rigidbody2D rb;
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        startPosition = rb.position;
    }

    void Update()
    {
        if(rb.position.y < fallY)
        {
            //戻った直後に落下の勢いや回転が残らないようにする
            rb.linearVelocity = Vector2.zero;
            rb.angularVelocity = 0;
            rb.position = startPosition;
        }
    }
}
