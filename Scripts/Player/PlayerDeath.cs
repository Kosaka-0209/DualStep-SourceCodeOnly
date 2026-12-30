using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class PlayerDeath : MonoBehaviour
{
    public SpriteRenderer characterRenderer;

    //死亡アニメーションの順に画像を並べておく
    public Sprite[] deathSprites;
    public float frameInterval = 0.15f;

    //最後のコマを見せておく時間
    public float lastFrameWait = 0.8f;

    public string returnSceneName;

    //箱を引く処理など、死亡時に止めたいものを登録しておく
    public Behaviour[] stopScripts;

    //どちらかがやられたら、もう一方からも分かるようにする
    private static bool deathStarted;


    private void Awake()
    {
        deathStarted = false;

        if(characterRenderer == null)
        {
            characterRenderer = GetComponentInChildren<SpriteRenderer>();
        }
    }

    public void Die()
    {
        //2人が同時に当たっても死亡演出は一度だけ再生する
        if (deathStarted) return;

        deathStarted = true;
        StartCoroutine(DeathSequence());
    }

    private IEnumerator DeathSequence()
    {
        float deathStartTime = Time.realtimeSinceStartup;
        float deathSoundLength = 0f;

        //演出の後で音の残り時間を計算するため、長さを覚えておく
        if (HazardAudio.Instance != null)
        {
            deathSoundLength = HazardAudio.Instance.PlayDeath();
        }

        //どちらがやられても操作は2人とも止める
        PlayerDeath[] players = FindObjectsByType<PlayerDeath>(FindObjectsSortMode.None);

        foreach (PlayerDeath player in players)
        {
            PlayerController controller = player.GetComponent<PlayerController>();

            if (controller != null)
            {
                controller.enabled = false;
            }

            //滑っているときの画像で死亡演出が上書きされないようにする
            PlayerIceSlip iceSlip = player.GetComponent<PlayerIceSlip>();

            if (iceSlip != null)
            {
                iceSlip.enabled = false;
            }

            foreach (Behaviour script in player.stopScripts)
            {
                //この処理自体は止めずに最後まで進める
                if (script != null && script != player)
                {
                    script.enabled = false;
                }
            }
        }

        //ドリルや氷の動きもここで止める
        Time.timeScale = 0f;

        //やられたキャラだけ死亡アニメーションに切り替える
        if (characterRenderer != null && deathSprites != null)
        {
            foreach (Sprite sprite in deathSprites)
            {
                characterRenderer.sprite = sprite;
                //ゲーム内の時間を止めているので、実時間で次のコマを待つ
                yield return new WaitForSecondsRealtime(Mathf.Max(0.01f, frameInterval));
            }
        }

        //アニメーション中に再生した分を音の長さから引く
        float elapsed = Time.realtimeSinceStartup - deathStartTime;

        float remainingSoundTime = deathSoundLength - elapsed;

        //最後のコマを見せつつ、死亡音が長ければ鳴り終わるまで待つ
        float waitTime = Mathf.Max(lastFrameWait, remainingSoundTime);

        yield return new WaitForSecondsRealtime(waitTime);

        //次のシーンに移る前に時間を戻す
        Time.timeScale = 1f;
        SceneManager.LoadScene(returnSceneName);
    }
}
