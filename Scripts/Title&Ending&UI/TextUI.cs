using UnityEngine;

public class TextUI : MonoBehaviour
{
    public GameObject[] text;

    public StageClear stageClear;
    void Start()
    {
        
    }

    void Update()
    {
        if(stageClear.isCleared)
        {
            //リザルトと重ならないように先頭の7つのテキストを隠す
            for(int i = 0; i < 7; ++i)
            {
                text[i].SetActive(false);
            }
        }
    }
}
