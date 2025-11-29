using UnityEngine;

public class DirectorManager : MonoBehaviour
{
    // 单例模式：让任何脚本都能找到导演（虽然主要靠拖拽，但留个后路）
    public static DirectorManager Instance;

    [Header("全局音频源")]
    public AudioSource bgmPlayer; // 播放背景音乐
    public AudioSource sfxPlayer; // 播放音效 (旁白、爆炸)

    void Awake()
    {
        Instance = this;
    }

    // --- 下面这些函数，都是给你在 Inspector 面板里拖拽调用的 ---

    // 1. 播放音效 (一次性)
    public void PlaySFX(AudioClip clip)
    {
        if (clip != null) sfxPlayer.PlayOneShot(clip);
    }

    // 2. 切换背景音乐
    public void PlayBGM(AudioClip clip)
    {
        if (bgmPlayer.clip != clip)
        {
            bgmPlayer.clip = clip;
            bgmPlayer.Play();
        }
    }

    // 3. 停止背景音乐 (比如进入安静时刻)
    public void StopBGM()
    {
        bgmPlayer.Stop();
    }

    // 4. 激活物体 (比如：让怪物出现)
    public void ShowObject(GameObject obj)
    {
        if (obj != null) obj.SetActive(true);
    }

    // 5. 隐藏物体 (比如：把这面墙关掉)
    public void HideObject(GameObject obj)
    {
        if (obj != null) obj.SetActive(false);
    }

    // 6. 延迟执行 (简单版)
    // 比如：触发后等2秒再播声音，增加电影感
    public void PlaySFXDelay(AudioClip clip, float delayTime)
    {
        StartCoroutine(DoPlaySFXDelay(clip, delayTime));
    }

    System.Collections.IEnumerator DoPlaySFXDelay(AudioClip clip, float delay)
    {
        yield return new WaitForSeconds(delay);
        PlaySFX(clip);
    }
}