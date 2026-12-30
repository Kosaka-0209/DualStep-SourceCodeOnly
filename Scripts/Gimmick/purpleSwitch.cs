using UnityEngine;

public class purpleSwitch : MonoBehaviour
{
    public Transform wall;
    public Rigidbody2D floor;

    public float openHeight = 4f;
    public float openSpeed = 1.0f;

    private Vector2 floorStartPosition;
    private bool movingUp = true;
    public float moveHeight = 3f;
    public float moveSpeed = 1f;

    public Sprite pressedSprite;
    public Collider2D allowedPlayer;
    public GameAudio gameAudio;

    private Vector3 targetPosition;
    private Vector2 floorPosition;
    private bool isPresserd;
    private bool onButton = false;
    void Start()
    {
        //壁と床を置いた位置から、それぞれどこまで上げるかを決める
        targetPosition = wall.position + Vector3.up * openHeight;
        floorStartPosition = floor.position;
        floorPosition = floorStartPosition + Vector2.up * moveHeight;
    }

    void Update()
    {
        //一度押したら、スイッチを離れても壁は開き続ける
        if (isPresserd)
        {
            wall.position = Vector3.MoveTowards(wall.position, targetPosition, openSpeed * Time.deltaTime);
        }
    }

    private void FixedUpdate()
    {
        //スイッチが押されるまで床は動かさない
        if (!isPresserd) return;
        Vector2 target;
        if (movingUp)
        {
            target = floorPosition;
        }
        else
        {
            target = floorStartPosition;
        }

        //上端か下端に着いたら、その場で行き先を切り替える
        if (Vector2.Distance(floor.position, target) < 0.01f)
        {
            if (movingUp)
            {
                movingUp = false;
                target = floorStartPosition;
            }
            else
            {
                movingUp = true;
                target = floorPosition;
            }
        }
        Vector2 nextPosition = Vector2.MoveTowards(floor.position, target, moveSpeed * Time.deltaTime);
        floor.MovePosition(nextPosition);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        //このスイッチに割り当てたキャラだけが押せる
        if (other != allowedPlayer) return;
        isPresserd = true;
        //踏み直しても音が鳴るのは最初の一度だけ
        if (!onButton)
        {
            onButton = true;
            gameAudio.PlayButton();
            GetComponent<SpriteRenderer>().sprite = pressedSprite;
        }
    }
}
