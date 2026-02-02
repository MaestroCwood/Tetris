using System.Collections;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.Rendering;
using UnityEngine.UI;
using YG;

public class AudioManager : MonoBehaviour
{

    public static AudioManager Instance;
    [SerializeField] AudioClip[] audioClipsMusic;
    [SerializeField] AudioClip[] audioSfx;


    [SerializeField]AudioSource audioSourceSfx;
    [SerializeField] AudioSource audioSourceMusic;



    [SerializeField] Toggle togleMusic;
    [SerializeField] Toggle togleSoundFx;
    [SerializeField] Slider sliderMusic;
    [SerializeField] Slider sliderSoundFx;
    [SerializeField] AudioMixer audioMixerMusic;
    private void Awake()
    {   
        if(Instance == null)
            Instance = this;
       
    }

    private void Start()
    {

          sliderMusic.value = audioSourceMusic.volume;
        sliderSoundFx.value = audioSourceSfx.volume; 
       

        if (audioClipsMusic.Length > 0)
        {
            int rand = Random.Range(0, audioClipsMusic.Length);
            PlayMusic(rand);
        }
        
    }

    public void PlaySfx(int name)
    {
        audioSourceSfx.PlayOneShot(audioSfx[name]);
    }


    public void PlayMusic(int name)
    {
        audioSourceMusic.clip = audioClipsMusic[name];
        audioSourceMusic.loop = true;
        audioSourceMusic.volume = sliderMusic.value;
        audioSourceMusic.Play();
    }

    public void StopSound()
    {
        StartCoroutine(FadeVolume());
    }

    IEnumerator FadeVolume()
    {
        float volume = audioSourceMusic.volume;
        while(volume > 0)
        {
            volume -= Time.deltaTime;
            audioSourceMusic.volume = volume;
            yield return null;
        }

        audioSourceMusic.volume = 0;
        audioSourceMusic.Stop();
    }


    public void SetVolumeMuscic(float volume)
    {
        
        audioMixerMusic.SetFloat("MusicVolume", Mathf.Log10(volume) * 20f);
    }

    public void SetVolumeSoundFx(float volume)
    {
        audioMixerMusic.SetFloat("SoundFxVolume", Mathf.Log10(volume) * 20f);
       
    }

    public void SetMunteMusic(bool mute)
    {
        audioSourceMusic.mute = !mute;
    }
    public void SetMuteSfx(bool mute)
    {
        audioSourceSfx.mute = !mute;
    }
}
