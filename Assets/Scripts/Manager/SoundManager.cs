using System;
using UnityEngine;

namespace Manager
{
    public enum SfxPlayType
    {
        GetItem,
        ThrowItem,
        CorrectItem,
        FailItem,
        A,
        B,
        C
    }
    
    public class SoundManager : MonoBehaviour
    {
        [SerializeField] private AudioSource bgmSource;
        [SerializeField] private AudioSource sfxSource;
        [SerializeField] private AudioClip bgmClip;
        [SerializeField] private AudioClip getItemClip;
        [SerializeField] private AudioClip throwItemClip;
        [SerializeField] private AudioClip correctItemClip;
        [SerializeField] private AudioClip failItemClip;
        [SerializeField] private AudioClip aClip;
        [SerializeField] private AudioClip bClip;
        [SerializeField] private AudioClip cClip;
        
        public static SoundManager Instance;

        private void Awake()
        {
            if (Instance)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);

            if (bgmSource)
            {
                bgmSource.clip = bgmClip;
                bgmSource.loop = true;
                bgmSource.playOnAwake = true;
                bgmSource.volume = .6f;
            }

            if (sfxSource)
            {
                sfxSource.loop = false;
                sfxSource.playOnAwake = false;
                sfxSource.volume = .5f;
            }
        }

        private void Start()
        {
            if (bgmSource)
            {
                bgmSource.Play();
            }
        }

        private void OnDestroy()
        {
            if (Instance != this) return;
            Instance = null;
        }

        public void PlaySfx(SfxPlayType type)
        {
            var clip = type switch
            {
                SfxPlayType.GetItem => getItemClip,
                SfxPlayType.ThrowItem => throwItemClip,
                SfxPlayType.CorrectItem => correctItemClip,
                SfxPlayType.FailItem => failItemClip,
                SfxPlayType.A => aClip,
                SfxPlayType.B => bClip,
                SfxPlayType.C => cClip,
                _ => throw new ArgumentOutOfRangeException(nameof(type), type, null)
            };

            sfxSource.PlayOneShot(clip);
        }
    }
}