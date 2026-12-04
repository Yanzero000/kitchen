
using UnityEngine;

public class SoundManager : MonoBehaviour
{
    public static SoundManager Instance { get; private set; }
    private const string SOUNDMANAGER_VOLUME = "SoundManagerVolume";

    [SerializeField] private AudioClipRefsSO audioClipRefsSO;

    private int volume = 5;

    private void Awake()
    {
        Instance = this;
        LoadVolume();
    }

    private void Start()
    {
        OrderMananger.Instance.OnRecipeSuccessed += OrderManager_OnRecipeSuccessed;
        OrderMananger.Instance.OnRecipeFailed += OrderManager_OnRecipeFailed;
        CuttingCounter.OnCut += CuttingCounter_OnCut;
        KitchenObjectHolder.OnDrop += KitchenObjectHolder_OnDrop;
        KitchenObjectHolder.OnPickup += KitchenObjectHolder_OnPickup;
        TrashCounter.OnObjectTrashed += TrashCounter_OnObjectTrashed;

    }

    private void TrashCounter_OnObjectTrashed(object sender, System.EventArgs e)
    {
        PlaySound(audioClipRefsSO.trash);
    }

    private void KitchenObjectHolder_OnPickup(object sender, System.EventArgs e)
    {
        PlaySound(audioClipRefsSO.objectPickup);
    }

    private void KitchenObjectHolder_OnDrop(object sender, System.EventArgs e)
    {
        PlaySound(audioClipRefsSO.objectDrop);
    }

    private void CuttingCounter_OnCut(object sender, System.EventArgs e)
    {
        PlaySound(audioClipRefsSO.chop);
    }

    private void OrderManager_OnRecipeFailed(object sender, System.EventArgs e)
    {
        PlaySound(audioClipRefsSO.deliveryFail);
    }

    private void OrderManager_OnRecipeSuccessed(object sender, System.EventArgs e)
    {
        PlaySound(audioClipRefsSO.deliverySuccess);
    }
    public void PlayWarningSound()
    {
        PlaySound(audioClipRefsSO.warning);
    }
    public void PlayCountDownSound()
    {
        PlaySound(audioClipRefsSO.warning);
    }
    public void PlayStepSound(float volumeMutipler=.1f)
    {
        PlaySound(audioClipRefsSO.footstep, volumeMutipler);
    }
    
    private void PlaySound(AudioClip[] clips, float volumeMutipler = .1f)
    {
        PlaySound(clips, Camera.main.transform.position, volumeMutipler);
    }

    private void PlaySound(AudioClip[] clips,Vector3 position,float volumeMutipler = .1f)
    {
        if (volume == 0) return;
        int index = Random.Range(0, clips.Length);
        AudioSource.PlayClipAtPoint(clips[index], position, volumeMutipler*(volume/10.0f));
    }

    public void ChangeVolume()
    {
        //volume 0-10     0~1
        volume++;
        if (volume > 10)
        {
            volume = 0;
        }
        SaveVolume();
    }

    public void SetVolume(float value)   // Slider 会传 0~1 或 0~10 的 float
    {
        volume = Mathf.RoundToInt(value);        // 如果保持 0-10 的整数档位

        SaveVolume();                            // 复用你已有的 PlayerPrefs 保存                
    }

    /// <summary>给 Slider 用：0~1 归一化音量</summary>
    public float GetVolumeNormalized()
    {
        return volume / 10f;
    }

    /// <summary>给 Slider 用：0~1 连续调节，内部仍取整到 0~10 档存储</summary>
    public void SetVolumeNormalized(float normalized)
    {
        volume = Mathf.RoundToInt(Mathf.Clamp01(normalized) * 10f);
        SaveVolume();
    }

    public int GetVolume()
    {
        return volume;
    }

    private void SaveVolume()
    {
        PlayerPrefs.SetInt(SOUNDMANAGER_VOLUME,volume);
    }
    private void LoadVolume()
    {
        volume = PlayerPrefs.GetInt(SOUNDMANAGER_VOLUME, volume);
    }

}
