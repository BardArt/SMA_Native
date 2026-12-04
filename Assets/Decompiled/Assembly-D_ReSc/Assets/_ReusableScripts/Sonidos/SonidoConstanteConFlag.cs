using System;
using UnityEngine;

namespace Assets._ReusableScripts.Sonidos
{
	[RequireComponent(typeof(AudioSource))]
	public class SonidoConstanteConFlag : CustomUpdatedMonobehaviourBase, ISonidoConstanteConFlag, ISonido
	{
		[Serializable]
		public class Config
		{
			[Serializable]
			public class Smooth
			{
				public bool usar;

				public float velocidad = 1f;
			}

			public bool updatePosition = true;

			public bool puedeAutoInvertirse = true;

			public float rangoParaInvertir = -0.666f;

			public float pitchModNoInverted = 0.96f;

			public float pitchModOnInverted = 1.04f;

			public Smooth smoothVolumen = new Smooth();

			public Smooth smoothPitch = new Smooth();
		}

		public bool invertido;

		public Vector3 virtualWorldPosition;

		public float selfVolumen = 1f;

		public float selfPitch = 1f;

		public bool selfInvertido;

		[Range(0f, 1f)]
		public float weight = 1f;

		public bool continuarFlag;

		private bool m_lastContinuarFlag;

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

		private Vector3 m_lastPosition;

		public Config config = new Config();

		[NonSerialized]
		private SmoothVectors m_trayectoria = new SmoothVectors(10);

		private bool m_firstUpdate = true;

		private float m_currentPitch = 1f;

		private float m_currentVol;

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

		bool ISonido.invertido
		{
			get
			{
				return invertido;
			}
			set
			{
				invertido = value;
			}
		}

		bool ISonidoConstanteConFlag.continuarFlag
		{
			get
			{
				return continuarFlag;
			}
			set
			{
				continuarFlag = value;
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
				return virtualWorldPosition;
			}
			set
			{
				virtualWorldPosition = value;
			}
		}

		bool ISonido.autoActualizandose => EstaAutoActualizandose();

		protected virtual bool EstaAutoActualizandose()
		{
			return false;
		}

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_AudioSource = GetComponent<AudioSource>();
			m_AudioSource.loop = true;
			m_AudioSource.playOnAwake = false;
			m_AudioSource.volume = 0f;
			m_AudioSource.enabled = false;
		}

		protected override void OnEnableUnityEvent()
		{
			base.OnEnableUnityEvent();
			m_firstUpdate = true;
			m_AudioSource.enabled = true;
			m_lastUpdateTime = Time.time;
			virtualWorldPosition = (m_lastPosition = base.transform.position);
			m_trayectoria.Clear();
		}

		protected override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			continuarFlag = false;
			Actualizar();
			m_AudioSource.enabled = false;
			m_AudioSource.volume = 0f;
			m_VolumenWeight = 0f;
		}

		public void Actualizar(float volMod = 1f, float pitchMod = 1f)
		{
			if (!base.isActiveAndEnabled)
			{
				return;
			}
			float num = Time.time - m_lastUpdateTime;
			m_lastUpdateTime = Time.time;
			Vector3 vector = virtualWorldPosition - m_lastPosition;
			try
			{
				if (continuarFlag && !m_lastContinuarFlag)
				{
					UpdateInversion(vector);
					OnSonidoStart(num, volMod);
				}
				else if (!continuarFlag && m_lastContinuarFlag)
				{
					UpdateInversion(vector);
					OnSonidoEnd(num, volMod);
				}
				else if (continuarFlag && m_lastContinuarFlag)
				{
					UpdateInversion(vector);
					OnSonidoStay(num, volMod);
				}
				else
				{
					OnSonidoInactivo(num, volMod);
				}
				float num2 = pitch * selfPitch;
				if (!m_firstUpdate && config.smoothPitch.usar)
				{
					m_currentPitch = Mathf.MoveTowards(m_currentPitch, num2, num * config.smoothPitch.velocidad);
				}
				else
				{
					m_currentPitch = num2;
				}
				bool flag = (selfInvertido ? (!invertido) : invertido);
				m_AudioSource.pitch = m_currentPitch * (flag ? (-1f * config.pitchModOnInverted) : (1f * config.pitchModNoInverted)) * pitchMod;
			}
			finally
			{
				m_trayectoria.Add(vector);
				m_lastPosition = virtualWorldPosition;
				if (config.updatePosition)
				{
					base.transform.position = virtualWorldPosition;
				}
				m_lastContinuarFlag = continuarFlag;
				continuarFlag = false;
				m_firstUpdate = false;
			}
		}

		private void UpdateInversion(Vector3 currentDirection)
		{
			if (config.puedeAutoInvertirse)
			{
				Vector3 suma = m_trayectoria.suma;
				float num = Vector3.Dot(currentDirection.normalized, suma.normalized);
				if (num < 0f && num <= config.rangoParaInvertir)
				{
					m_trayectoria.Clear();
					invertido = !invertido;
				}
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
			float num = m_TargetVolumen * m_VolumenWeight * weight * selfVolumen;
			if (!m_firstUpdate && config.smoothVolumen.usar)
			{
				m_currentVol = Mathf.MoveTowards(m_currentVol, num, deltaTime * config.smoothVolumen.velocidad);
			}
			else
			{
				m_currentVol = num;
			}
			m_AudioSource.volume = m_currentVol * volMod;
		}

		protected void OnSonidoStart(float deltaTime, float volMod)
		{
			if (startFormRandomTime)
			{
				m_AudioSource.time = UnityEngine.Random.Range(0f, m_AudioSource.clip.length);
			}
			TurnOn();
			m_TargetVolumen = volumen;
			m_TargetVolumenWeight = 1f;
			Fade(deltaTime, volMod);
		}

		protected void OnSonidoStay(float deltaTime, float volMod)
		{
			if (!m_AudioSource.isPlaying)
			{
				TurnOn();
			}
			m_TargetVolumen = volumen;
			m_TargetVolumenWeight = 1f;
			Fade(deltaTime, volMod);
		}

		protected void OnSonidoEnd(float deltaTime, float volMod)
		{
			m_TargetVolumenWeight = (m_TargetVolumen = 0f);
			Fade(deltaTime, volMod);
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
