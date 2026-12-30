using UnityEngine;

public class Star : MonoBehaviour
{
    public StageClear stageClear;
    public GameAudio gameAudio;
    bool isCollected;
    void Start()
    {
        
    }

    void Update()
    {
        
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        //2人が同時に触れても星は1つだけ加算する
        if (isCollected) return;
        //箱や敵が触れても星を取れないようにする
        if (other.gameObject.layer != LayerMask.NameToLayer("Player")) return;
        isCollected = true;
        stageClear.starCount++;
        gameAudio.PlayStar();
        gameObject.SetActive(false);
    }
}
