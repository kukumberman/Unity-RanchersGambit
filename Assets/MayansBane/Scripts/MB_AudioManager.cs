using UnityEngine;
using UnityEngine.Audio;

namespace MayansBane
{
    public sealed class MB_AudioManager : MonoBehaviour
    {
        private const float kAudioMixerMutedValue = -80;
        private const float kAudioMixerDefaultValue = 0;

        private const string kAudioMasterVolumeName = "MasterVolume";
        private const string kAudioSfxVolumeName = "SfxVolume";
        private const string kAudioMusicVolumeName = "MusicVolume";

        [SerializeField]
        private AudioMixer _audioMixer;

        [SerializeField]
        private AudioSource _audioSource;

        public void PlayOneShot(AudioClip clip)
        {
            _audioSource.PlayOneShot(clip);
        }

        public void SetMasterVolume(float value01)
        {
            var value = ConvertToAudioMixer(value01);
            _audioMixer.SetFloat(kAudioMasterVolumeName, value);
        }

        public void SetMusicVolume(float value01)
        {
            var value = ConvertToAudioMixer(value01);
            _audioMixer.SetFloat(kAudioMusicVolumeName, value);
        }

        public void SetSfxVolume(float value01)
        {
            var value = ConvertToAudioMixer(value01);
            _audioMixer.SetFloat(kAudioSfxVolumeName, value);
        }

        private static float ConvertToAudioMixer(float value01)
        {
            return LogarithmicIsBetter(value01);
        }

        private static float LogarithmicIsBetter(float value01)
        {
            float value = Mathf.Clamp(value01, (float)1e-6, 1);
            return Mathf.Log10(value) * 20;
        }
    }
}
