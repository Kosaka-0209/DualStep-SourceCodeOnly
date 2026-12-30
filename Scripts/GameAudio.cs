using UnityEngine;

public class GameAudio : MonoBehaviour
{
    public AudioSource bgmSource;
    public AudioSource seSource;

    public AudioClip starSound;
    public AudioClip goalSound;
    public AudioClip resultSound;
    public AudioClip buttonSound;

    //リザルトに入ったら、プレイ中の効果音は鳴らさない
    private bool resultPlayed;

    void Start()
    {
        
    }

    void Update()
    {
        
    }

    public void PlayStar()
    {
        if (resultPlayed) return;
        seSource.PlayOneShot(starSound);
    }

    //リザルトで星を表示するときは、クリア後でも星の音を鳴らす
    public void PlayResultStar()
    {
        seSource.PlayOneShot(starSound);
    }

    public void PlayGoal()
    {
        if(resultPlayed) return;
        seSource.PlayOneShot(goalSound);
    }

    //ゴール判定が重なってもリザルト音は一度だけ鳴らす
    public void PlayResult()
    {
        if (resultPlayed) return;
        resultPlayed = true;
        bgmSource.Stop();
        seSource.PlayOneShot(resultSound);
    }

    public void PlayButton()
    {
        if (resultPlayed) return;
        seSource.PlayOneShot(buttonSound);
    }
}
