using UnityEngine;

namespace Assets._ReusableScripts.Sonidos
{
	[RequireComponent(typeof(AudioSource))]
	public class SonidoUnaVez : CustomUpdatedMonobehaviourBase, ISonidoUnaVez, ISonido
	{
		[Range(0f, 1f)]
		public float weight = 1f;

		public bool playing;

		public float selfVolumen = 1f;

		public float selfPitch = 1f;

		private bool m_lastPlaying;

		public bool startFormRandomTime;

		public float fadeInSpeed = float.MaxValue;

		public float fadeOutSpeed = float.MaxValue;

		public float volumen = 1f;

		public float pitch = 1f;

		private float m_lastUpdateTime;

		[ReadOnlyUI]
		[SerializeField]
		private float m_TargetVolumen;

		[ReadOnlyUI]
		[SerializeField]
		private float m_TargetVolumenWeight;

		[ReadOnlyUI]
		[SerializeField]
		private float m_VolumenWeight;

		private AudioSource m_AudioSource;

		bool ISonido.invertido
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		float ISonido.weight
		{
			get
			{
				return weight;
			}
			set
			{
				weight = value;
			}
		}

		bool ISonido.startFormRandomTime
		{
			get
			{
				return startFormRandomTime;
			}
			set
			{
				startFormRandomTime = value;
			}
		}

		float ISonido.fadeInSpeed
		{
			get
			{
				return fadeInSpeed;
			}
			set
			{
				fadeInSpeed = value;
			}
		}

		float ISonido.fadeOutSpeed
		{
			get
			{
				return fadeOutSpeed;
			}
			set
			{
				fadeOutSpeed = value;
			}
		}

		float ISonido.volumen
		{
			get
			{
				return volumen;
			}
			set
			{
				volumen = value;
			}
		}

		float ISonido.pitch
		{
			get
			{
				return pitch;
			}
			set
			{
				pitch = value;
			}
		}

		Vector3 ISonido.position
		{
			get
			{
				return base.transform.position;
			}
			set
			{
				base.transform.position = value;
			}
		}

		bool ISonido.autoActualizandose => EstaAutoActualizandose();

		public bool sonando => playing;

		protected virtual bool EstaAutoActualizandose()
		{
			return false;
		}

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_AudioSource = GetComponent<AudioSource>();
			m_AudioSource.loop = false;
			m_AudioSource.playOnAwake = false;
			m_AudioSource.volume = 0f;
			m_AudioSource.enabled = false;
		}

		protected override void OnEnableUnityEvent()
		{
			base.OnEnableUnityEvent();
			m_AudioSource.enabled = true;
			m_lastUpdateTime = Time.time;
		}

		protected override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			playing = false;
			Actualizar();
			m_AudioSource.enabled = false;
			m_AudioSource.volume = 0f;
			m_VolumenWeight = 0f;
		}

		public void Actualizar(float volMod = 1f, float pitchMod = 1f)
		{
			float deltaTime = Time.time - m_lastUpdateTime;
			m_lastUpdateTime = Time.time;
			try
			{
				if (playing && !m_lastPlaying)
				{
					OnSonidoStart(deltaTime, volMod);
				}
				else if (!playing && m_lastPlaying)
				{
					OnSonidoEnd(deltaTime, volMod);
				}
				else if (playing && m_lastPlaying)
				{
					OnSonidoStay(deltaTime, volMod);
				}
				else
				{
					OnSonidoInactivo(deltaTime, volMod);
				}
				m_AudioSource.pitch = pitch * selfPitch * pitchMod;
			}
			finally
			{
				m_lastPlaying = playing;
				playing = m_AudioSource.isPlaying;
			}
		}

		protected void TurnOff()
		{
			if (m_AudioSource.isPlaying)
			{
				m_AudioSource.Stop();
			}
		}

		protected void TurnOn()
		{
			if (!m_AudioSource.isPlaying)
			{
				m_AudioSource.Play();
			}
		}

		protected void Fade(float deltaTime, float volMod)
		{
			if (m_AudioSource.volume > m_TargetVolumen)
			{
				m_VolumenWeight = Mathf.MoveTowards(m_VolumenWeight, m_TargetVolumenWeight, fadeOutSpeed * deltaTime);
			}
			else
			{
				m_VolumenWeight = Mathf.MoveTowards(m_VolumenWeight, m_TargetVolumenWeight, fadeInSpeed * deltaTime);
			}
			m_AudioSource.volume = m_TargetVolumen * m_VolumenWeight * weight * selfVolumen * volMod;
		}

		protected void OnSonidoStart(float deltaTime, float volMod)
		{
			if (startFormRandomTime)
			{
				m_AudioSource.time = Random.Range(0f, m_AudioSource.clip.length);
			}
			m_TargetVolumen = volumen;
			m_TargetVolumenWeight = 1f;
			Fade(deltaTime, volMod);
			TurnOn();
		}

		protected void OnSonidoStay(float deltaTime, float volMod)
		{
			m_TargetVolumen = volumen;
			m_TargetVolumenWeight = 1f;
			Fade(deltaTime, volMod);
		}

		protected void OnSonidoEnd(float deltaTime, float volMod)
		{
			OnSonidoInactivo(deltaTime, volMod);
		}

		protected void OnSonidoInactivo(float deltaTime, float volMod)
		{
			m_TargetVolumenWeight = (m_TargetVolumen = 0f);
			Fade(deltaTime, volMod);
			if (m_AudioSource.isPlaying && Mathf.Approximately(m_AudioSource.volume, 0f))
			{
				TurnOff();
			}
		}

		public void Stop()
		{
			playing = false;
		}

		public void Play()
		{
			playing = true;
		}

		public void StopImmediate()
		{
			Stop();
			m_TargetVolumenWeight = (m_TargetVolumen = 0f);
			m_VolumenWeight = 0f;
			TurnOff();
		}

		bool ISonido.enabled
		{
			get
			{
				return base.enabled;
			}

			set
			{
				base.enabled = value;
			}
		}

	}
}
