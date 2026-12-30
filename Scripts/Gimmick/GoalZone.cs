using UnityEngine;

public class GoalZone : MonoBehaviour
{
    public Collider2D targetPlayer;
    public GameAudio gameAudio;
    public Sprite goalCheck;
    public Sprite orinalGoal;
    public bool isReached { get; private set; }

    private bool hasPlayedSound;
    void Start()
    {
        
    }

    void Update()
    {
        
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        //このゴールに対応するプレイヤーだけを判定する
        if (other != targetPlayer) return;
        isReached = true;

        //ゴールに入ったときに一度だけ音を鳴らし、見た目を切り替える
        if(!hasPlayedSound)
        {
            hasPlayedSound = true;
            gameAudio.PlayGoal();
            GetComponent<SpriteRenderer>().sprite = goalCheck;
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other != targetPlayer) return;
        //外に出たら見た目を戻し、次に入ったときも音が鳴るようにする
        isReached = false;
        hasPlayedSound = false;
        GetComponent<SpriteRenderer>().sprite = orinalGoal;

    }
}
