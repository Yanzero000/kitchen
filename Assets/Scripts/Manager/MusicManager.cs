using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MusicManager : MonoBehaviour
{
    public static MusicManager Instance { get; private set; }

    private const string MUSICMANAGER_VOLUME = "MusicManagerVolume";

    private AudioSource audioSource;

    private float originalVolume;

    private int volume = 5;//�û��������õĴ�С ��0-10

    private void Awake()
    {
        Instance = this;
        LoadVolume();
    }
    // Start is called before the first frame update
    void Start()
    {
        audioSource = GetComponent<AudioSource>();
        originalVolume = audioSource.volume;
        UpdateVolume();
    }

    private void UpdateVolume()
    {
        if (volume == 0)
        {
            audioSource.enabled = false;
        }
        else
        {
            audioSource.enabled = true;
            audioSource.volume = originalVolume * (volume / 10.0f);
        }
        
    }

    public void ChangeVolume()
    {
        volume++;
        if (volume > 10) volume = 0;

        SaveVolume();
        UpdateVolume();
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
        UpdateVolume();
    }

    public int GetVolume()
    {
        return volume;
    }
    public void SetVolume(float value)   // Slider 会传 0~1 或 0~10 的 float
    {
        volume = Mathf.RoundToInt(value);        // 如果保持 0-10 的整数档位
        SaveVolume();                            // 复用你已有的 PlayerPrefs 保存
        UpdateVolume();                          // 复用已有的 audioSource.volume 换算
    }

    private void SaveVolume()
    {
        PlayerPrefs.SetInt(MUSICMANAGER_VOLUME, volume);
    }
    private void LoadVolume()
    {
        volume = PlayerPrefs.GetInt(MUSICMANAGER_VOLUME, volume);
    }

}
