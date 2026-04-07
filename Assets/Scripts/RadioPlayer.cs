using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Tento script vyûaduje, aby bol na rovnakom GameObjecte aj AudioSource
[RequireComponent(typeof(AudioSource))]
public class RadioPlayer : MonoBehaviour
{
    [Header("Sem potiahni svoje pesniËky z Project okna")]
    public List<AudioClip> songs = new List<AudioClip>();

    [Header("Nastavenia prehr·vaËa")]
    public bool playOnStart = true;        // M· sa r·dio spustiù hneÔ po zapnutÌ hry
    public bool loopPlaylist = true;       // KeÔ skonËÌ posledn· pesniËka, zaËne znova od prvej
    public bool shuffle = true;            // N·hodnÈ prehr·vanie pesniËiek
    public bool randomStartSong = true;    // Pri ötarte hry vyberie n·hodn˙ prv˙ pesniËku

    [Header("Hlasitosù")]
    [Range(0f, 1f)] public float normalVolume = 1f;
    [Range(0f, 1f)] public float tutorialVolume = 0.25f;
    public float volumeFadeTime = 0.5f;

    private AudioSource audioSource;
    private int currentIndex = 0;
    private Coroutine volumeRoutine;
    private bool tutorialActive = false;

    void Start()
    {
        audioSource = GetComponent<AudioSource>();
        audioSource.volume = normalVolume;

        // Ak m·me pesniËky a je zapnut˝ random ötart,
        // vyberieme n·hodn˙ prv˙ pesniËku hneÔ na zaËiatku
        if (songs.Count > 0 && randomStartSong)
        {
            currentIndex = Random.Range(0, songs.Count);
        }

        if (playOnStart && songs.Count > 0)
        {
            PlaySong(currentIndex);
        }
    }

    void Update()
    {
        if (songs.Count == 0) return;

        if (!audioSource.isPlaying && audioSource.clip != null)
        {
            NextSong();
        }
    }

    public void PlaySong(int index)
    {
        if (songs.Count == 0) return;
        if (index < 0 || index >= songs.Count) return;

        currentIndex = index;
        audioSource.clip = songs[currentIndex];
        audioSource.Play();
    }

    public void Play()
    {
        if (audioSource.clip == null && songs.Count > 0)
        {
            PlaySong(currentIndex);
        }
        else
        {
            audioSource.Play();
        }
    }

    public void Pause()
    {
        audioSource.Pause();
    }

    public void Stop()
    {
        audioSource.Stop();
    }

    public void NextSong()
    {
        if (songs.Count == 0) return;

        if (shuffle)
        {
            // N·jdeme n·hodn˙ Ôalöiu pesniËku, ktor· nie je rovnak· ako aktu·lna
            int nextIndex = Random.Range(0, songs.Count);

            if (songs.Count > 1)
            {
                while (nextIndex == currentIndex)
                {
                    nextIndex = Random.Range(0, songs.Count);
                }
            }

            currentIndex = nextIndex;
        }
        else
        {
            currentIndex++;

            if (currentIndex >= songs.Count)
            {
                if (loopPlaylist)
                    currentIndex = 0;
                else
                {
                    audioSource.clip = null;
                    return;
                }
            }
        }

        audioSource.clip = songs[currentIndex];
        audioSource.Play();
    }

    public void PreviousSong()
    {
        if (songs.Count == 0) return;

        currentIndex--;

        if (currentIndex < 0)
            currentIndex = loopPlaylist ? songs.Count - 1 : 0;

        audioSource.clip = songs[currentIndex];
        audioSource.Play();
    }

    public void StartTutorial()
    {
        tutorialActive = true;
        FadeToVolume(tutorialVolume);
    }

    public void EndTutorial()
    {
        tutorialActive = false;
        FadeToVolume(normalVolume);
    }

    public bool IsTutorialActive()
    {
        return tutorialActive;
    }

    private void FadeToVolume(float targetVolume)
    {
        if (volumeRoutine != null)
            StopCoroutine(volumeRoutine);

        volumeRoutine = StartCoroutine(FadeVolumeCoroutine(targetVolume));
    }

    private IEnumerator FadeVolumeCoroutine(float targetVolume)
    {
        float startVolume = audioSource.volume;
        float time = 0f;

        while (time < volumeFadeTime)
        {
            time += Time.deltaTime;
            audioSource.volume = Mathf.Lerp(startVolume, targetVolume, time / volumeFadeTime);
            yield return null;
        }

        audioSource.volume = targetVolume;
        volumeRoutine = null;
    }
}