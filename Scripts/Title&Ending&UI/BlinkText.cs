using UnityEngine;
using TMPro;

public class BlinkText : MonoBehaviour
{
    //1秒間に変化させるアルファ値
    public float fadeSpeed = 1f;

    private TMP_Text text;
    private float alpha = 1f;
    private bool fadingOut = true;
    void Start()
    {
        text = GetComponent<TMP_Text>();
        text.enabled = true;
        text.alpha = alpha;
    }

    void Update()
    {
        //文字を徐々に薄くし、完全に消えたら再び表示する
        if (fadingOut)
        {
            alpha -= fadeSpeed * Time.deltaTime;
            if (alpha <= 0f)
            {
                alpha = 0f;
                fadingOut = false;
            }
        }
        else
        {
            alpha += fadeSpeed * Time.deltaTime;
            //文字がはっきり見えたら、また薄くしていく
            if(alpha >= 1f)
            {
                alpha = 1f;
                fadingOut = true;
            }
        }
        text.alpha = alpha;
    }
}
