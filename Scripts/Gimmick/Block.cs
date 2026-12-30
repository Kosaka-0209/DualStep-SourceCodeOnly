using UnityEngine;

public class YellowBlock : MonoBehaviour
{
    public GameObject yellowPlayer;
    void Start()
    {
        
    }

    void Update()
    {
        
    }

    private void OnCollisionEnter2D(Collision2D other)
    {
        //黄色のプレイヤーがぶつかったときだけブロックを壊す
        if(other.gameObject == yellowPlayer)
        {
            Destroy(gameObject);
        }
    }
}
