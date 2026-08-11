using UnityEngine;
using System.Collections.Generic;

namespace ColorFill2
{
    public class AudioManager : MonoBehaviour
    {
        public static AudioManager Instance { get; private set; }

        [Header("Piano Notes")]
        [SerializeField] private AudioClip pianoC5;
        [SerializeField] private AudioClip pianoD5;
        [SerializeField] private AudioClip pianoE5;
        [SerializeField] private AudioClip pianoF5;
        [SerializeField] private AudioClip pianoG5;
        [SerializeField] private AudioClip pianoA5;
        [SerializeField] private AudioClip pianoB5;
        [SerializeField] private AudioClip pianoC6;

        [Header("Audio Settings")]
        [SerializeField] private float volume = 0.7f;
        [SerializeField] private int maxSimultaneousSounds = 8;

        private List<AudioClip> melodicScale = new List<AudioClip>();
        private int currentNoteIndex = 0;
        private AudioSource[] audioSources;
        private int currentSourceIndex = 0;

        private void Awake()
        {
            if (Instance == null)
            {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            InitializeAudioSources();
            SetupMelodicScale();
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void InitializeAudioSources()
    {
        audioSources = new AudioSource[maxSimultaneousSounds];
        for (int i = 0; i < maxSimultaneousSounds; i++)
        {
            audioSources[i] = gameObject.AddComponent<AudioSource>();
            audioSources[i].playOnAwake = false;
            audioSources[i].volume = volume;
        }
    }

    private void SetupMelodicScale()
    {
        // Create a pleasant ascending C major scale progression
        // This creates a satisfying, predictable melody that resolves nicely
        // Pattern: C-D-E-G-A-C (ascending pentatonic with octave jump)
        melodicScale.Clear();
        melodicScale.Add(pianoC5);  // 1 - Root (do)
        melodicScale.Add(pianoD5);  // 2 - Second (re)
        melodicScale.Add(pianoE5);  // 3 - Third (mi)
        melodicScale.Add(pianoG5);  // 4 - Fifth (sol)
        melodicScale.Add(pianoA5);  // 5 - Sixth (la)
        melodicScale.Add(pianoC6);  // 6 - Octave (do)
    }

    public void PlayTilePaintSound()
    {
        if (melodicScale.Count == 0 || melodicScale[currentNoteIndex] == null)
            return;

        // Get the next available audio source
        AudioSource source = audioSources[currentSourceIndex];
        
        // Play the current note in the melodic sequence
        source.clip = melodicScale[currentNoteIndex];
        source.Play();

        // Move to next note in sequence
        currentNoteIndex = (currentNoteIndex + 1) % melodicScale.Count;
        
        // Move to next audio source for polyphony
        currentSourceIndex = (currentSourceIndex + 1) % maxSimultaneousSounds;
    }

    public void PlayTileUnpaintSound()
    {
        // When unpainting, go backward in the melody
        currentNoteIndex--;
        if (currentNoteIndex < 0)
            currentNoteIndex = melodicScale.Count - 1;

        if (melodicScale.Count == 0 || melodicScale[currentNoteIndex] == null)
            return;

        AudioSource source = audioSources[currentSourceIndex];
        source.clip = melodicScale[currentNoteIndex];
        source.volume = volume * 0.6f; // Quieter for unpaint
        source.Play();

        currentSourceIndex = (currentSourceIndex + 1) % maxSimultaneousSounds;
        
        // Reset volume for next paint sound
        audioSources[currentSourceIndex].volume = volume;
    }

    public void ResetMelody()
    {
        // Reset to beginning of melodic sequence
        currentNoteIndex = 0;
    }

    public void SetVolume(float newVolume)
    {
        volume = Mathf.Clamp01(newVolume);
        foreach (var source in audioSources)
        {
            source.volume = volume;
        }
    }

    public void StopAllSounds()
    {
        foreach (var source in audioSources)
        {
            source.Stop();
        }
    }
    }
}
