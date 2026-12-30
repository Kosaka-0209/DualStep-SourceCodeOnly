using UnityEngine;

public class PlayerIceSlip : MonoBehaviour
{
    public SpriteRenderer characterRenderer;

    public Sprite[] slipSprites;

    public float frameInterval = 0.12f;

    public float slipDuration = 0.8f;

    private bool isSlipping;
    private float slipTimer;

    private Sprite previousSprite;

    void Awake()
    {
        //指定がなければ子オブジェクトまで探す
        if (characterRenderer == null)
        {
            characterRenderer = GetComponentInChildren<SpriteRenderer>();
        }
    }
    public void StartSlip()
    {
        //続けて氷に当たっても途中で最初のコマに戻さない
        if (isSlipping)
        {
            return;
        }

        if (characterRenderer == null || slipSprites == null || slipSprites.Length == 0)
        {
            return;
        }

        //滑り終わったときに戻せるよう、直前の画像を覚えておく
        previousSprite = characterRenderer.sprite;

        isSlipping = true;
        slipTimer = 0f;
    }

    //通常の移動アニメーションを更新した後に滑る画像を表示する
    void LateUpdate()
    {
        if (!isSlipping)return;
        slipTimer += Time.deltaTime;
        //コマの切り替え間隔は最低でも0.01秒にする
        float interval = Mathf.Max(0.01f, frameInterval);
        //滑る時間が短く設定されても、最後のコマまで表示できる長さを確保する
        float duration = Mathf.Max(slipDuration,slipSprites.Length * interval);

        if (slipTimer >= duration)
        {
            isSlipping = false;
            characterRenderer.sprite = previousSprite;
            return;
        }
        int index = Mathf.FloorToInt(slipTimer / interval);
        //全コマを表示した後は、滑り終わるまで尻もちのままにする
        index = Mathf.Min(index, slipSprites.Length - 1);
        characterRenderer.sprite = slipSprites[index];
    }

    public bool IsSlipping
    {
        get { return isSlipping; }
    }
}
