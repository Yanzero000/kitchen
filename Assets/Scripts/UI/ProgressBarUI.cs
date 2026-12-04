using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ProgressBarUI : MonoBehaviour
{
    [SerializeField] private Image progressImage;

    public void Show()
    {
        gameObject.SetActive(true);
    }
    public void Hide()
    {
        gameObject.SetActive(false);
    }
    public void UpdateProgress(float progress)
    {
        // 进度条重新显示前取消之前的延时隐藏，避免刚显示又被上一次的 Invoke 关掉
        CancelInvoke();

        Show();
        progressImage.fillAmount = Mathf.Clamp01(progress);

        // 浮点数不要用 == 比较
        if (progressImage.fillAmount >= 0.999f)
        {
            Invoke(nameof(Hide), 0.5f);
        }
    }

}
