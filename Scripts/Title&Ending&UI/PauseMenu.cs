using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class PauseMenu : MonoBehaviour
{
    public GameObject pauseMenu;
    public GameObject resumeButton;
    public bool isPaused = false;
    public StageClear stageClear;
    void Start()
    {
        pauseMenu.SetActive(false);
        Time.timeScale = 1.0f;
    }

    void Update()
    {
        //ゲームが始まるまではポーズ操作を受け付けない
        if (stageClear.hasStarted == false) return;
        if(Gamepad.current != null && Gamepad.current.startButton.wasPressedThisFrame)
        {
            TogglePause();
        }
    }

    public void TogglePause()
    {
        if(isPaused)ResumeGame();
        else        PauseGame();
    }

    public void PauseGame()
    {
        isPaused = true;
        Time.timeScale = 0f;
        pauseMenu.SetActive(true);
        //前の選択を解除して、最初は再開ボタンに合わせる
        EventSystem.current.SetSelectedGameObject(null);
        EventSystem.current.SetSelectedGameObject(resumeButton.gameObject);
    }

    public void ResumeGame()
    {
        isPaused = false;
        //メニューを閉じた後にボタンの選択が残らないようにする
        EventSystem.current.SetSelectedGameObject(null);
        pauseMenu.SetActive(false);
        Time.timeScale = 1f;
    }

    public void BackToTitle()
    {
        //タイトル画面まで時間が止まらないように戻しておく
        Time.timeScale = 1f;
        SceneManager.LoadScene("Title");
    }
}
