using UnityEngine;

public class PurpleBlock : MonoBehaviour
{
    public GameObject purplePlayer;
    void Start()
    {
        
    }

    void Update()
    {
        
    }

    private void OnCollisionEnter2D(Collision2D other)
    {
        //紫のプレイヤーがぶつかったときだけブロックを壊す
        if (other.gameObject == purplePlayer)
        {
            Destroy(gameObject);
        }
    }
}
