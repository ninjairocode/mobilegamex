using System.Collections;
using UnityEngine;

namespace Item
{
    public class ItemCollectibleBase : MonoBehaviour
    {
        [Header("Trigger")]
        public string compareTag = "Player";

        [Header("VFX / SFX")]
        public ParticleSystem particles;
        public AudioSource audioSource;
        public AudioClip oneShotClip;
        [Range(0f, 1f)] public float oneShotVolume = 1f;

        [Header("Visual")]
        public GameObject graphicItem;

        private void OnTriggerEnter(Collider collision)
        {
            if (collision.transform.CompareTag(compareTag))
            {
                Collect();
            }
        }

        protected virtual void Collect()
        {
            if (graphicItem != null) graphicItem.SetActive(false);
            Debug.Log($"Collect: {name}");
            OnCollect();
        }

        protected virtual void OnCollect()
        {
            
            if (particles != null)
            {
                particles.transform.SetParent(null, true);
                particles.Play();

                float life = 0f;
                var main = particles.main;
                float maxLifetime = 0f;
                if (main.startLifetime.mode == ParticleSystemCurveMode.Constant)
                    maxLifetime = main.startLifetime.constant;
                else
                    maxLifetime = main.startLifetime.constantMax;

                life = main.duration + maxLifetime;
                if (life <= 0f) life = 2f;
                Destroy(particles.gameObject, life + 0.1f);
                particles = null;
            }

            
            AudioClip clipToPlay = null;
            float volume = Mathf.Clamp01(oneShotVolume);

            
            if (audioSource != null && audioSource.clip != null)
            {
                clipToPlay = audioSource.clip;
                volume = audioSource.volume;
            }
            else if (oneShotClip != null)
            {
                clipToPlay = oneShotClip;
            }

            if (clipToPlay != null)
            {
                
                if (audioSource != null && audioSource.clip != null)
                {
                    StartCoroutine(PlayTempAudioSource(clipToPlay, transform.position, volume,
                        audioSource.spatialBlend, audioSource.minDistance, audioSource.maxDistance, audioSource.rolloffMode, audioSource.outputAudioMixerGroup));
                }
                else
                {
                    
                    AudioSource.PlayClipAtPoint(clipToPlay, transform.position, volume);
                }
            }
            else
            {
                 
                if (audioSource != null && audioSource.clip == null)
                {
                    audioSource.Play();
                }
            }
        }

        private IEnumerator PlayTempAudioSource(AudioClip clip, Vector3 position, float volume,
            float spatialBlend, float minDistance, float maxDistance, AudioRolloffMode rolloffMode, UnityEngine.Audio.AudioMixerGroup mixerGroup)
        {
            if (clip == null) yield break;

            GameObject go = new GameObject("OneShotAudio");
            go.transform.position = position;
            var src = go.AddComponent<AudioSource>();
            src.clip = clip;
            src.volume = Mathf.Clamp01(volume);
            src.playOnAwake = false;

            
            src.spatialBlend = spatialBlend;
            if (minDistance > 0f) src.minDistance = minDistance;
            if (maxDistance > 0f) src.maxDistance = maxDistance;
            src.rolloffMode = rolloffMode;
            if (mixerGroup != null) src.outputAudioMixerGroup = mixerGroup;

            src.Play();
            
            yield return new WaitForSeconds(clip.length + 0.05f);
            if (src.isPlaying) src.Stop();
            Destroy(go);
        }
    }
}
