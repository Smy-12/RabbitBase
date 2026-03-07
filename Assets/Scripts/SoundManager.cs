using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SoundManager : MonoBehaviour
{
    public static SoundManager instance;
    public AudioSource bgmPlayer;//背景音乐
    public AudioSource sePlayer;//音效
    // Start is called before the first frame update
    void Awake()
    {
        //设置单例
        instance = this;
        //获取音效播放组件
        AudioSource[] soundPlayers = GetComponents<AudioSource>();
        bgmPlayer = soundPlayers[0];
        sePlayer = soundPlayers[1];
    }
    //播放音效
    public void PlaySound(string path)
    {
        //从路径中读取音频文件，每一个音频文件都被保存为AudioClip类型
        AudioClip clip = Resources.Load<AudioClip>(path);
        //播放音频文件
        sePlayer.PlayOneShot(clip);
    }
    //播放背景音乐
    public void PlayBGM(string path)
    {
        AudioClip clip = Resources.Load<AudioClip>(path);
        bgmPlayer.clip = clip;
        bgmPlayer.Play();
    }
    //停止播放背景音乐
    public void StopBGM()
    {
        if(bgmPlayer.isPlaying)
        {
            bgmPlayer.Stop();
        }   
    }
}