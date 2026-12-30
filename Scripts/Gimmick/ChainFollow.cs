using UnityEngine;

public class ChainFollow : MonoBehaviour
{
    public Transform chainTop;
    public Transform chainBottom;
    private SpriteRenderer spriteRenderer;
    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    void Update()
    {
        if (chainTop == null || chainBottom == null) return;

        //鎖の中心を上下の取り付け位置の中点に合わせる
        Vector3 center = (chainTop.position + chainBottom.position) * 0.5f;

        //奥行きは鎖自身の位置を維持する
        center.z = transform.position.z;
        transform.position = center;

        //幅は変えずに、上下の間隔に合わせて鎖を伸び縮みさせる
        float height = Mathf.Abs(chainTop.position.y - chainBottom.position.y);
        Vector2 size = spriteRenderer.size;
        size.y = height;
        spriteRenderer.size = size;
    }
}
