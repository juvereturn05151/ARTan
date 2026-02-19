using UnityEngine;
using System;
using UnityEngine.Audio;
using UnityEngine.UI;

namespace GhostGame
{
    public class SoundManager : MonoBehaviour
    {
        public soundClass[] Sounds;
        // Use this for initialization

        #region Singleton

        private static SoundManager _instance;

        public static SoundManager Instance { get { return _instance; } }

        private void Awake()
        {
            if (_instance != null && _instance != this)
            {
                Destroy(this.gameObject);
            }
            else
            {
                _instance = this;
            }

            foreach (soundClass s in Sounds)
            {
                s.source = gameObject.AddComponent<AudioSource>();
                s.source.clip = s.clip;
                s.source.volume = s.vol;
                s.source.pitch = s.pitch;
                s.source.loop = s.Loop;
                s.source.playOnAwake = s.PlayOnAwake;
                s.source.spatialBlend = s.spatialBlend;
            }
        }

        #endregion

        public void changePitch(string name, float pitch)
        {
            soundClass s = Array.Find(Sounds, Sound => Sound.name == name);
            if (s == null)
            {
                Debug.LogWarning("Sound: " + name + " not found...");
                return;
            }
            if (pitch >= 3.0f)
            {
                pitch = 3.0f;
            }
            s.source.pitch = pitch;
        }

        public void Play(string name)
        {

            soundClass s = Array.Find(Sounds, Sound => Sound.name == name);
            if (s == null)
            {
                Debug.LogWarning("Sound: " + name + " not found...");
                return;
            }
            s.source.Play();
        }

        public void Play2(string name)
        {

            soundClass s = Array.Find(Sounds, Sound => Sound.name == name);
            if (s == null)
            {
                Debug.LogWarning("Sound: " + name + " not found...");
                return;
            }
            if (s.source.isPlaying == false)
            {
                s.source.Play();
            }

        }

        public void Stop(string name)
        {

            soundClass s = Array.Find(Sounds, Sound => Sound.name == name);
            if (s == null)
            {
                Debug.LogWarning("Sound: " + name + " not found...");
                return;
            }
            s.source.Stop();
        }

        private void Start()
        {
            foreach (Button button in Resources.FindObjectsOfTypeAll<Button>())
            {
                button.onClick.AddListener(PlayClick);
                //Debug.Log("Click");
            }
        }



        private void PlayClick()
        {
            Play("Click");
        }
    }
}