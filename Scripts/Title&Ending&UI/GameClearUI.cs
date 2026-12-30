using UnityEngine;
using System;
using System.Collections;
using TMPro;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameClearUI : MonoBehaviour
{
    public TMP_Text totalTimeText;
    public Button titleButton;

    //クリアタイムとタイトルボタンをまとめて表示する
    public CanvasGroup resultUI;

    public AudioSource clearAudio;

    public string titleSceneName = "Title";

    //クリア演出を見せてからタイムを表示するまでの秒数
    public float showDelay = 3.4f;

    private bool isLoading;


    private IEnumerator Start()
    {
        Time.timeScale = 1f;

        //演出中にボタンを押せないよう、表示と入力を両方切る
        resultUI.alpha = 0f;
        resultUI.interactable = false;
        resultUI.blocksRaycasts = false;

        //前の画面で選んでいたボタンの選択を解除する
        if (EventSystem.current != null)
        {
            EventSystem.current.SetSelectedGameObject(null);
        }

        TimeSpan time = TimeSpan.FromSeconds(TotalPlayTimer.ClearSeconds);

        //1時間を超えた分も分数に含める
        int minutes = (int)time.TotalMinutes;
        //ミリ秒の末尾を切り捨てて、秒の小数部分を2桁にする
        int hundredths = time.Milliseconds / 10;

        totalTimeText.text = $"クリアタイム\n" + $"{minutes:00}:{time.Seconds:00}.{hundredths:00}";

        if (clearAudio != null)
        {
            clearAudio.Play();
        }

        yield return new WaitForSecondsRealtime(showDelay);

        //ゲーム内の時間の進み方に左右されず、実時間でフェードインする
        float elapsed = 0f;
        float fadeDuration = 0.5f;

        while (elapsed < fadeDuration)
        {
            elapsed += Time.unscaledDeltaTime;

            resultUI.alpha = Mathf.Clamp01(elapsed / fadeDuration);

            yield return null;
        }

        //表示が終わったらボタン操作を受け付ける
        resultUI.alpha = 1f;
        resultUI.interactable = true;
        resultUI.blocksRaycasts = true;

        if (EventSystem.current != null)
        {
            //コントローラーですぐに決定できるよう、タイトルボタンを選んでおく
            EventSystem.current.SetSelectedGameObject(titleButton.gameObject);
        }
    }

    public void ReturnToTitle()
    {
        //連打でタイトルを何度も読み込まないようにする
        if (isLoading) return;
        isLoading = true;

        Time.timeScale = 1f;
        SceneManager.LoadScene(titleSceneName);
    }
}
