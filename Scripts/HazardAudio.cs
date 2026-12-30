using UnityEngine;

public class HazardAudio : MonoBehaviour
{
    //氷やプレイヤーから共通の効果音を呼び出す
    public static HazardAudio Instance { get; private set; }

    public AudioSource seSource;

    public AudioClip iceLaunchSound;
    public AudioClip iceHitSound;
    public AudioClip deathSound;

    //死亡時に止めたいBGMやドリル音を登録しておく
    public AudioSource[] stopOnDeath;

    private bool isGameOver;

    public Transform soundCamera;

    public float launchNearDistance = 3f;

    public float launchFarDistance = 10f;

    private void Awake()
    {
        Instance = this;

        if (seSource != null)
        {
            seSource.playOnAwake = false;
            seSource.loop = false;
            //発射音の音量はカメラとの距離から自分で計算する
            seSource.spatialBlend = 0f;
            seSource.volume = 0.7f;
            seSource.pitch = 1f;
        }
    }

    private void OnDestroy()
    {
        //別のインスタンスに切り替わっていたら、そちらの参照は残す
        if (Instance == this)
        {
            Instance = null;
        }
    }

    public void PlayIceLaunch(Vector3 launchPosition)
    {
        if (isGameOver) return;
        if (seSource == null || iceLaunchSound == null)return;
        if (soundCamera == null) return;

        //カメラの奥行きは無視して、XとYだけで距離を測る
        Vector2 cameraPosition = soundCamera.position;
        Vector2 icePosition = launchPosition;

        float distance = Vector2.Distance(cameraPosition, icePosition);

        //音が小さくなる区間を最低でも0.01は確保する
        float farDistance = Mathf.Max(launchFarDistance, launchNearDistance + 0.01f);

        if (distance >= farDistance) return;

        //近くではそのままの音量で鳴らし、離れるほど小さくする
        float volumeRate = 1f - Mathf.InverseLerp(launchNearDistance,farDistance,distance);

        seSource.PlayOneShot(iceLaunchSound, volumeRate);
    }

    public void PlayIceHit()
    {
        if (isGameOver) return;

        if (seSource != null && iceHitSound != null)
        {
            seSource.PlayOneShot(iceHitSound);
        }
    }

    public float PlayDeath()
    {
        //2人が同時にやられても死亡音は一度だけ鳴らす
        if (isGameOver) return 0f;
        isGameOver = true;

        if (stopOnDeath != null)
        {
            foreach (AudioSource source in stopOnDeath)
            {
                if (source != null)
                {
                    source.Stop();
                }
            }
        }

        if (seSource == null || deathSound == null)
        {
            return 0f;
        }

        //再生中の氷の音を切ってから死亡音を鳴らす
        seSource.Stop();
        seSource.PlayOneShot(deathSound);

        //音が途中で切れないように、再生時間を死亡処理に渡す
        return deathSound.length;
    }
}
