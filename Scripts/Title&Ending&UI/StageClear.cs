using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using UnityEngine.EventSystems;
using System.Collections;
using TMPro;

public class StageClear : MonoBehaviour
{
    public GameAudio gameAudio;
    public StageIntro stageIntro;
    public Drill drill;
    private Drill[] stageDrills;

    public GoalZone leftGoal;
    public GoalZone rightGoal;

    public Sprite starFull;
    public Sprite starEmpty;

    public GameObject resulPanel;
    public TMP_Text clearTimeText;
    public Image[] resultStars;
    [Min(0)] public int starCount = 0;
    public int totalStars = 1;
    private float Timer;

    public string nextSceneName = "Stage1";
    private bool isLoading;
    public GameObject nextStageButton;
    public Button retryButton;
    private float resultWaitTime = 4f;

    public GameObject startPrompt;
    public PlayerController[] players;
    public bool hasStarted;

    public Image countdownImage;
    public Sprite three;
    public Sprite two;
    public Sprite one;
    public Sprite start;

    public bool isCountdown;

    public bool isCleared;
    public bool isFinalStage;
    void Start()
    {
        hasStarted = false;
        Timer = 0f;
        startPrompt.SetActive(true);

        //開始前にドリルが動かないように、ステージ内の全台を止めておく
        stageDrills = FindObjectsByType<Drill>(FindObjectsSortMode.None);
        for(int i = 0; i < stageDrills.Length; i++)
        {
            stageDrills[i].StopRising();
        }

        //カウントダウンが終わるまで2人とも操作できないようにする
        for(int i = 0; i < players.Length; i++)
        {
            players[i].enabled = false;
        }
        Time.timeScale = 0f;
        isCleared = false;
        resulPanel.SetActive(false);
        isCountdown = false;
        countdownImage.gameObject.SetActive(false);
    }

    void Update()
    {
        if(!hasStarted)
        {
            //ボタンを連打しても開始演出が重ならないようにする
            if (isCountdown) return;
            Gamepad pad = Gamepad.current;
            if(pad != null && pad.buttonEast.wasPressedThisFrame)
            {
                StartCoroutine(StartCountdown());
            }
            return;
        }
        if (isCleared) return;
        //このステージのタイムには開始前とポーズ中の時間を含めない
        Timer += Time.deltaTime;
        //2人がそれぞれのゴールにそろったらクリア
        if (leftGoal.isReached &&  rightGoal.isReached)
        {
            ClearStage();
        }
    }

    void ClearStage()
    {
        isCleared = true;
        //最終ステージで全ステージの合計タイムを確定する
        if(isFinalStage)
        {
            TotalPlayTimer.Finish();
            Time.timeScale = 1f;
        }
        clearTimeText.text = $"クリアタイム {Timer:F2} s";
        //リザルトが出た瞬間にボタンを押してしまわないようにする
        retryButton.interactable = false;
        nextStageButton.GetComponent<Button>().interactable = false;
        if (EventSystem.current != null) EventSystem.current.SetSelectedGameObject(null);
        resulPanel.SetActive (true);
        StartCoroutine(AnimateResultStars());
        gameAudio.PlayResult();
        StartCoroutine(EnabledResultButtons());
        //ステージの動きを止めて、リザルトの演出だけ進める
        Time.timeScale = 0f;
    }

    private IEnumerator AnimateResultStars()
    {
        //用意した画像の数を超えないように表示する星の数を決める
        int count = Mathf.Clamp(totalStars, 0, resultStars.Length);

        //このステージで取れる星の分だけ空の枠を並べる
        for(int i = 0; i < resultStars.Length; i++)
        {
            resultStars[i].gameObject.SetActive (i < count);
            if (i >= count) continue;

            //星の数が偶数でも奇数でも、列の中央が画面の中心にくるようにする
            float x = (i - (count - 1) * 0.5f) *180f;

            resultStars[i].rectTransform.anchoredPosition = new Vector2 (x, 50f);

            resultStars[i].rectTransform.localScale = Vector3.one;
            resultStars[i].color = Color.white;
            resultStars[i].sprite = starEmpty;
        }

        //リザルトを少し見せてから星を点灯させる
        yield return new WaitForSecondsRealtime(0.5f);

        //集めた数だけ左から順に星を付ける
        int earned = Mathf.Clamp(starCount, 0, count);
        for(int i = 0; i < earned; i++)
        {
            resultStars[i].sprite = starFull;
            gameAudio.PlayResultStar();

            RectTransform star = resultStars[i].rectTransform;

            //星をいったん元のサイズより大きくする
            float timer = 0f;
            while(timer < 0.15f)
            {
                timer += Time.unscaledDeltaTime;
                float size = Mathf.Lerp(0.6f, 1.3f, timer / 0.15f);
                star.localScale = Vector3.one * size;
                yield return null;
            }

            //少し縮めて元の大きさに戻し、弾むように見せる
            timer = 0f;
            while(timer < 0.15f)
            {
                timer += Time.unscaledDeltaTime;
                float size = Mathf.Lerp(1.3f, 1f, timer / 0.15f);
                star.localScale = Vector3.one * size;
                yield return null;
            }

            star.localScale = Vector3.one;
            yield return new WaitForSecondsRealtime(0.5f);
        }
    }

    public void NextStage()
    {
        //連打でシーンを二重に読み込まないようにする
        if(isLoading) return;
        isLoading = true;
        Time.timeScale = 1f;
        SceneManager.LoadScene(nextSceneName);
    }

    public void RetryStage()
    {
        if(isLoading) return;
        isLoading = true;
        Time.timeScale = 1f;
        //リトライでは今のステージを読み直す
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    private void BeginStage()
    {
        hasStarted = true;
        startPrompt.SetActive(false);

        Time.timeScale = 1f;
        gameAudio.bgmSource.Play();

        //スタートの合図で各ドリルの待ち時間を数え始める
        for(int i = 0; i < stageDrills.Length; i++)
        {
            if (stageDrills[i] != null)
            {
                stageDrills[i].StartRising();
            }
        }

        for(int i = 0; i < players.Length; i++)
        {
            players[i].enabled = true;
        }
    }

    private Drill GetStageDrill()
    {
        if (drill != null) return drill;
        if (stageIntro != null) return stageIntro.drill;
        return null;
    }

    private IEnumerator StartCountdown()
    {
        isCountdown = true;
        startPrompt.SetActive(false);
        countdownImage.gameObject.SetActive(false);

        //カメラがスタート地点に戻ってからカウントダウンを始める
        if (stageIntro != null)
        {
            yield return StartCoroutine(stageIntro.PlayIntro());
        }

        //ゲーム内の時間が止まっているので、実時間で1秒ずつ数える
        countdownImage.sprite = three;
        countdownImage.gameObject.SetActive(true);
        yield return new WaitForSecondsRealtime(1f);

        countdownImage.sprite = two;
        yield return new WaitForSecondsRealtime(1f);

        countdownImage.sprite = one;
        yield return new WaitForSecondsRealtime(1f);

        //スタートの画像が出た瞬間から操作できるようにする
        countdownImage.sprite = start;
        BeginStage();
        yield return new WaitForSecondsRealtime(0.7f);

        countdownImage.gameObject.SetActive(false);
        isCountdown = false;
    }

    private IEnumerator EnabledResultButtons()
    {
        //ステージを止めたまま、ボタン操作を受け付けるまでの時間を待つ
        yield return new WaitForSecondsRealtime(resultWaitTime);
        retryButton.interactable = true;
        nextStageButton.GetComponent<Button>().interactable = true;
        //コントローラーですぐ決定できるように次のステージのボタンを選んでおく
        if (EventSystem.current != null) EventSystem.current.SetSelectedGameObject(null);
        if (EventSystem.current != null) EventSystem.current.SetSelectedGameObject(nextStageButton);
    }
}
