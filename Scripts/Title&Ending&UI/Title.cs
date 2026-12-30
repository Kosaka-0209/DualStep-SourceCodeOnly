using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class Title : MonoBehaviour
{
    void Start()
    {
        
    }

    void Update()
    {
        Gamepad pad = Gamepad.current;
        if (pad.startButton.wasPressedThisFrame)
        {
            //チュートリアルに入る前に合計タイムの計測を始める
            TotalPlayTimer.Begin();
            SceneManager.LoadScene("TutorialStage");
        }
        //スペースキーでは計測を開始せずにステージ3へ直接移る
        if(Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            SceneManager.LoadScene("Stage3");
        }
    }
}
