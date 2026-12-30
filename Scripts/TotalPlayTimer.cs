using UnityEngine;

public static class TotalPlayTimer
{
    //シーンが変わっても計測を続けられるように開始時刻を保持する
    private static double startTime;
    private static bool isRunning;
    public static double ClearSeconds {  get; private set; }
    public static void Begin()
    {
        startTime = Time.realtimeSinceStartupAsDouble;
        //前回のクリアタイムをリセットする
        ClearSeconds = 0;
        isRunning = true;
    }

    public static void Finish()
    {
        //クリア後にもう一度呼ばれても記録を上書きしない
        if (!isRunning) return;
        //ポーズやシーンの読み込みも含めて、開始からの実時間を記録する
        ClearSeconds = Time.realtimeSinceStartupAsDouble - startTime;
        isRunning= false;
    }
}
