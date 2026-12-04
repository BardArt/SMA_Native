using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using UnityEngine;

namespace Assets
{
	[RequireComponent(typeof(AudioSource))]
	public class AmbienteSonidoModSegunConfig : MonoBehaviour
	{
		private AudioSource m_AudioSource;

		[SerializeField]
		private float m_initialVolumen;

		private void Awake()
		{
			m_AudioSource = GetComponent<AudioSource>();
			m_initialVolumen = m_AudioSource.volume;
			m_AudioSource.Stop();
			float time = Random.Range(0f, m_AudioSource.clip.length);
			m_AudioSource.time = time;
			m_AudioSource.Play();
		}

		private void Update()
		{
			m_AudioSource.volume = m_initialVolumen * Singleton<ConfiguracionGeneralDeAudio>.instance.ambiente;
		}
	}
}
