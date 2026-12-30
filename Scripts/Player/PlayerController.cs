using System.Globalization;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    public float moveSpeed = 5.0f;
    public float jumpSpeed = 10.0f;
    //左スティックで操作する黄色のキャラならtrue
    public bool isLeftCharacter = true;
    public LayerMask groundLayer;
    //黄色のキャラはジャンプ前に少しだけ力をためる
    public Sprite[] yellowWalkSprites;
    public Sprite[] yellowChargeSprites;
    public float chargeDuration = 0.16f;
    private bool isCharging;
    private float chargeTimer;
    public Sprite yellowJumpSprite;
    float yellowTime = 0f;
    int yellowIdx = 0;
    SpriteRenderer yellowSpriteRenderer;
    //紫のキャラは歩く、押す、引くで画像を切り替える
    public Sprite[] purpleWalkSprites;
    public Sprite[] purplePushSprites;
    public Sprite purpleJumpSprite;
    public Sprite[] purplePullSprites;

    public float pushAnimationInterval = 0.12f;
    private float pushTimer;
    private int pushIndex;
    //箱を押しているか調べるときに使う接触点の配列
    private ContactPoint2D[] pushContacts = new ContactPoint2D[32];

    public float pullAnimationInterval = 0.12f;
    private float pullTimer;
    private int pullIndex;
    private PurplePull purplePull;

    float purpleTime = 0f;
    int purpleIdx = 0;
    SpriteRenderer purpleSpriteRenderer;

    private bool isGrounded;
    //ジャンプ入力は次の物理更新まで覚えておく
    private bool canJump;
    private float moveInput;
    private Rigidbody2D rb;

    private readonly ContactPoint2D[] groundContacts = new ContactPoint2D[16];

    private PlayerIceSlip iceSlip;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        yellowSpriteRenderer = GetComponent<SpriteRenderer>();
        purpleSpriteRenderer = GetComponent<SpriteRenderer>();
        purplePull = GetComponent<PurplePull>();
        iceSlip = GetComponent<PlayerIceSlip>();
    }

    void Update()
    {
        moveInput = 0f;
        //氷で滑っている間は移動もジャンプも受け付けない
        if(iceSlip != null && iceSlip.IsSlipping)
        {
            canJump = false;
            return;
        }

        Gamepad pad = Gamepad.current;

        if(isLeftCharacter)
        {
            //黄色のキャラは左スティックと左肩ボタンで操作する
            moveInput = pad.leftStick.ReadValue().x;
            //力をためている間はFixedUpdateで決めた画像をそのまま使う
            if(isCharging)
            {

            }
            else if (!isGrounded)
            {
                yellowSpriteRenderer.sprite = yellowJumpSprite;
            }
            else if(Mathf.Abs(moveInput) > 0.1f)
            {
                yellowTime += Time.deltaTime;
                if (yellowTime > 0.1f)
                {
                    yellowTime = 0f;
                    yellowSpriteRenderer.sprite = yellowWalkSprites[yellowIdx];
                    //最後のコマまで進んだら先頭に戻る
                    yellowIdx = (yellowIdx + 1) % yellowWalkSprites.Length;
                }
            }
            else
            {
                yellowTime = 0f;
                yellowIdx = 0;
                yellowSpriteRenderer.sprite = yellowWalkSprites[0];
            }
            if (pad.leftShoulder.wasPressedThisFrame)
            {
                canJump = true;
            }
        }
        else
        {
            //紫のキャラは右スティックと右肩ボタンで操作する
            moveInput = pad.rightStick.ReadValue().x;
            
            if (pad.rightShoulder.wasPressedThisFrame)
            {
                canJump = true;
            }
        }
    }

    //移動入力が決まってから紫のキャラの動きに合う画像を選ぶ
    private void LateUpdate()
    {
        if (isLeftCharacter) return;

        if(iceSlip != null)
        {
            if(iceSlip.IsSlipping)
            {
                return;
            }
        }
        bool isPushing = false;
        bool isPulling = false;
        if (isGrounded)
        {
            //箱を引いているときは押す判定をしない
            if (purplePull != null) isPulling = purplePull.IsPulling(moveInput);
            if (!isPulling) isPushing = IsPushingBox();
        }

        //動作が終わったら、次は最初のコマから再生する
        if (!isPulling)
        {
            pullTimer = 0f;
            pullIndex = 0;
        }
        if (!isPushing)
        {
            pushTimer = 0f;
            pushIndex = 0;
        }

        if (!isGrounded)
        {
            purpleSpriteRenderer.sprite = purpleJumpSprite;
        }
        else if (isPulling)
        {
            AnimatePurplePull();
        }
        else if (isPushing)
        {
            AnimatePurplePush();
        }
        else if (Mathf.Abs(moveInput) > 0.1f)
        {
            purpleTime += Time.deltaTime;
            if (purpleTime > 0.1f)
            {
                purpleTime = 0f;
                purpleSpriteRenderer.sprite = purpleWalkSprites[purpleIdx];
                purpleIdx = (purpleIdx + 1) % purpleWalkSprites.Length;
            }
        }
        else
        {
            purpleTime = 0f;
            purpleIdx = 0;
            purpleSpriteRenderer.sprite = purpleWalkSprites[0];
        }
    }
    private void FixedUpdate()
    {
        CheckGround();

        if(iceSlip != null && iceSlip.IsSlipping)
        {
            //落下は続けたまま横移動を止め、ジャンプの準備も取り消す
            Vector2 stopVelocity = rb.linearVelocity;
            stopVelocity.x = 0f;
            rb.linearVelocity = stopVelocity;
            canJump = false;
            isCharging = false;
            chargeTimer = 0f;
            return;
        }

        Vector2 velocity = rb.linearVelocity;
        velocity.x = moveInput * moveSpeed;

        //黄色はためてから、紫はすぐにジャンプする
        if(canJump && isGrounded && !isCharging)
        {
            if (isLeftCharacter)
            {
                isCharging = true;
                chargeTimer = 0f;
            }
            else
            {
                velocity.y = jumpSpeed;
                isGrounded = false;
            }
        }

        if(isCharging)
        {
            //力をためている途中で足場を離れたらジャンプを取り消す
            if (!isGrounded)
            {
                isCharging = false;
                chargeTimer = 0f;
            }
            else
            {
                //力をためている間はその場にとどまる
                velocity.x = 0f;
                if(yellowChargeSprites.Length > 0)
                {
                    //チャージの進み具合に合わせて表示するコマを選ぶ
                    float progress = chargeTimer / Mathf.Max(chargeDuration, 0.01f);
                    int index = Mathf.FloorToInt(progress * yellowChargeSprites.Length);
                    index = Mathf.Clamp(index,0,yellowChargeSprites.Length - 1);
                    yellowSpriteRenderer.sprite = yellowChargeSprites[index];
                }

                chargeTimer += Time.fixedDeltaTime;

                if(chargeTimer >= chargeDuration)
                {
                    isCharging = false;
                    chargeTimer = 0f;
                    velocity.y = jumpSpeed;
                    isGrounded = false;
                    yellowSpriteRenderer.sprite = yellowJumpSprite;
                }
            }
        }

        rb.linearVelocity = velocity;
        //ボタンを一度押しただけで着地後にまた跳ばないようにする
        canJump = false;
    }

    void CheckGround()
    {
        isGrounded = false;
        //Groundレイヤーのうち、トリガー以外との接触だけを調べる
        ContactFilter2D filter = new ContactFilter2D();
        filter.SetLayerMask(LayerMask.GetMask("Ground"));
        filter.useTriggers = false;

        int count = rb.GetContacts(filter, groundContacts);

        for(int i = 0; i < count; i++)
        {
            //壁に触れただけでは接地扱いにせず、下から支えられているかを見る
            if (groundContacts[i].normal.y > 0.5f)
            {
                isGrounded = true;
                return;
            }
        }
    }

    bool IsPushingBox()
    {
        if (Mathf.Abs(moveInput) < 0.1f)
        {
            return false;
        }
        int count = rb.GetContacts(pushContacts);
        for(int i = 0; i< count;i++)
        {
            ContactPoint2D contact = pushContacts[i];
            Collider2D other = contact.collider;
            //自分のコライダーを拾った場合は、もう片方を調べる
            if(other.attachedRigidbody == rb)
            {
                other = contact.otherCollider;
            }

            if (other.GetComponentInParent<Box>() == null)
            {
                continue;
            }

            //箱の側面に触れていて、箱に向かって入力しているときだけ押す動きにする
            if(Mathf.Abs(contact.normal.x) > 0.5f && contact.normal.x * moveInput < -0.1f)
            {
                return true;
            }
        }
        return false;
    }

    void AnimatePurplePush()
    {
        if(purplePushSprites.Length == 0)
        {
            return;
        }
        pushTimer += Time.deltaTime;

        if(pushTimer >= pushAnimationInterval)
        {
            pushTimer = 0;
            pushIndex++;
            if(pushIndex >= purplePushSprites.Length)
            {
                pushIndex = 0;
            }
        }

        purpleSpriteRenderer.sprite = purplePushSprites[pushIndex];

        //押すときは進む方向に顔を向ける
        if (moveInput > 0f)
        {
            purpleSpriteRenderer.flipX = false;
        }
        else if(moveInput < 0f)
        {
            purpleSpriteRenderer.flipX = true;
        }
    }

    void AnimatePurplePull()
    {
        if (purplePullSprites.Length == 0)
        {
            return;
        }
        pullTimer += Time.deltaTime;

        if (pullTimer >= pullAnimationInterval)
        {
            pullTimer = 0;
            pullIndex++;
            if (pullIndex >= purplePullSprites.Length)
            {
                pullIndex = 0;
            }
        }

        purpleSpriteRenderer.sprite = purplePullSprites[pullIndex];

        //引くときは箱のある方を向く
        purpleSpriteRenderer.flipX = purplePull.IsBoxOnLeft();
    }
}
