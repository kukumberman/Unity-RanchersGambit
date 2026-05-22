using UnityEngine;

namespace MayansBane
{
    public sealed class MB_AudioManager : MonoBehaviour
    {
        [SerializeField]
        private AudioSource _audioSource;

        public void PlayOneShot(AudioClip clip)
        {
            _audioSource.PlayOneShot(clip);
        }
    }
}
