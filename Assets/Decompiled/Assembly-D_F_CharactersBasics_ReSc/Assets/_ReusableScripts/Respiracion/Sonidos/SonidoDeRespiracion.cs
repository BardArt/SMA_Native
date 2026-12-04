using System;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using UnityEngine;

namespace Assets._ReusableScripts.Respiracion.Sonidos
{
	public class SonidoDeRespiracion : CustomUpdatedMonobehaviourBase
	{
		public delegate void SourceChangingHandler(ModoDeRespiracion modo, TipoDeRespiracion tipo, int index, ref Transform parent, SonidoDeRespiracion sender);

		[Serializable]
		public class Config
		{
			[Serializable]
			public class SoundConfig
			{
				public float velocidadToMinVol;

				public float velocidadToMaxVol = 1f;

				public float minVol;

				public float defaultVol = 1f;

				public float maxVol = 1.5f;

				public bool cambiarPitch = true;

				public float velocidadToMinPitch;

				public float velocidadToMaxPitch = 1f;

				public float minPitch = 0.666f;

				public float defaultPitch = 1f;

				public float maxPitch = 1.5f;
			}

			public bool startFromRandomPoint = true;

			public SoundConfig inConfig = new SoundConfig
			{
				velocidadToMinVol = 0f,
				velocidadToMaxVol = 1f,
				minVol = 0f,
				defaultVol = 0.333f,
				maxVol = 0.666f,
				cambiarPitch = true,
				velocidadToMinPitch = 0f,
				velocidadToMaxPitch = 1f,
				minPitch = 0.99f,
				defaultPitch = 1f,
				maxPitch = 1.01f
			};

			public SoundConfig outConfig = new SoundConfig
			{
				velocidadToMinVol = 0f,
				velocidadToMaxVol = 1f,
				minVol = 0f,
				defaultVol = 0.333f,
				maxVol = 0.666f,
				cambiarPitch = true,
				velocidadToMinPitch = 0f,
				velocidadToMaxPitch = 1f,
				minPitch = 0.99f,
				defaultPitch = 1f,
				maxPitch = 1.01f
			};

			public SoundConfig constanteConfig = new SoundConfig
			{
				velocidadToMinVol = 0.125f,
				velocidadToMaxVol = 8f,
				minVol = 0.333f,
				defaultVol = 1f,
				maxVol = 3f,
				cambiarPitch = true,
				velocidadToMinPitch = 0.125f,
				velocidadToMaxPitch = 8f,
				minPitch = 0.98f,
				defaultPitch = 1f,
				maxPitch = 1.02f
			};
		}

		[ReadOnlyUI]
		[SerializeField]
		private RespiracionSonidosColleccion.Source @in;

		[ReadOnlyUI]
		[SerializeField]
		private RespiracionSonidosColleccion.Source @out;

		public float modificadorDeVolumenGeneralDefaultNasal = 1f;

		public float modificadorDePitchGeneralDefaultNasal = 1f;

		public float modificadorDeVolumenGeneralDefaultBocal = 1f;

		public float modificadorDePitchGeneralDefaultBocal = 1f;

		[SerializeField]
		private ModificableDeFloat m_volumenModificableNasal = new ModificableDeFloat(1f);

		[SerializeField]
		private ModificableDeFloat m_pitchModificableNasal = new ModificableDeFloat(1f);

		[SerializeField]
		private ModificableDeFloat m_volumenModificableVocal = new ModificableDeFloat(1f);

		[SerializeField]
		private ModificableDeFloat m_pitchModificableBocal = new ModificableDeFloat(1f);

		public int inhalacionIndex;

		public int exhalacionIndex;

		[NonSerialized]
		private ModoDeRespiracion? m_usando_inhalacionModo;

		[NonSerialized]
		private ModoDeRespiracion? m_usando_exhalacionModo;

		[NonSerialized]
		private int? m_usando_inhalacionIndex;

		[NonSerialized]
		private int? m_usando_exhalacionIndex;

		public Config config = new Config();

		private RespiracionEngine m_RespiracionEngine;

		public ModificableDeFloat volumenModificableNasal => m_volumenModificableNasal;

		public ModificableDeFloat pitchModificableNasal => m_pitchModificableNasal;

		public ModificableDeFloat volumenModificableVocal => m_volumenModificableVocal;

		public ModificableDeFloat pitchModificableBocal => m_pitchModificableBocal;

		public ModoDeRespiracion inhalacionModo => m_RespiracionEngine.inhalacionModoUsando;

		public ModoDeRespiracion exhalacionModo => m_RespiracionEngine.exhalacionModoUsando;

		public RespiracionEngine respiracionEngine => m_RespiracionEngine;

		public event SourceChangingHandler sourceChanging;

		public event Action<SonidoDeRespiracion> updating;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_RespiracionEngine = this.GetComponentEnRoot<RespiracionEngine>();
			if (m_RespiracionEngine == null)
			{
				throw new ArgumentNullException("m_RespiracionEngine", "m_RespiracionEngine null reference.");
			}
			Clear();
		}

		private void Clear()
		{
			@in = null;
			@out = null;
			m_usando_inhalacionModo = null;
			m_usando_exhalacionModo = null;
			m_usando_inhalacionIndex = null;
			m_usando_exhalacionIndex = null;
		}

		protected override void OnEnableUnityEvent()
		{
			base.OnEnableUnityEvent();
			MuteAll();
			m_RespiracionEngine.updated += M_RespiracionEngine_updated;
			m_RespiracionEngine.onDisabled += M_RespiracionEngine_onDisabled;
		}

		protected override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			MuteAll();
			if ((bool)m_RespiracionEngine)
			{
				m_RespiracionEngine.updated -= M_RespiracionEngine_updated;
				m_RespiracionEngine.onDisabled -= M_RespiracionEngine_onDisabled;
			}
		}

		private void MuteAll()
		{
			Mute(@in?.source);
			Mute(@out?.source);
		}

		private static void Mute(AudioSource t)
		{
			if (!(t == null))
			{
				if (t.isPlaying)
				{
					t.Stop();
				}
				if (t.enabled)
				{
					t.enabled = false;
				}
			}
		}

		private void CheckStartIn()
		{
			CheckStart(@in.source);
		}

		private void CheckStartOut()
		{
			CheckStart(@out.source);
		}

		private void CheckStart(AudioSource audioSource)
		{
			if (!audioSource.enabled)
			{
				audioSource.enabled = true;
			}
			if (!audioSource.isPlaying)
			{
				if (config.startFromRandomPoint)
				{
					audioSource.time = UnityEngine.Random.Range(0f, audioSource.clip.length);
				}
				audioSource.Play();
			}
		}

		private void SetTargets()
		{
			try
			{
				bool num = !m_usando_inhalacionModo.HasValue || m_usando_inhalacionModo.Value != inhalacionModo;
				bool flag = !m_usando_inhalacionIndex.HasValue || m_usando_inhalacionIndex.Value != inhalacionIndex;
				if (num || flag)
				{
					@in?.Destruir();
					Transform parent = base.transform;
					this.sourceChanging?.Invoke(inhalacionModo, TipoDeRespiracion.inhalacion, inhalacionIndex, ref parent, this);
					@in = Singleton<RespiracionSonidosColleccion>.instance.ObtenerInstanciaDeSource(inhalacionModo, TipoDeRespiracion.inhalacion, inhalacionIndex, parent);
				}
				bool num2 = !m_usando_exhalacionModo.HasValue || m_usando_exhalacionModo.Value != exhalacionModo;
				bool flag2 = !m_usando_exhalacionIndex.HasValue || m_usando_exhalacionIndex.Value != exhalacionIndex;
				if (num2 || flag2)
				{
					@out?.Destruir();
					Transform parent2 = base.transform;
					this.sourceChanging?.Invoke(exhalacionModo, TipoDeRespiracion.exhalacion, exhalacionIndex, ref parent2, this);
					@out = Singleton<RespiracionSonidosColleccion>.instance.ObtenerInstanciaDeSource(exhalacionModo, TipoDeRespiracion.exhalacion, exhalacionIndex, parent2);
				}
			}
			finally
			{
				m_usando_inhalacionModo = inhalacionModo;
				m_usando_inhalacionIndex = inhalacionIndex;
				m_usando_exhalacionModo = exhalacionModo;
				m_usando_exhalacionIndex = exhalacionIndex;
			}
		}

		private void M_RespiracionEngine_updated(float deltaTime, RespiracionEngine sender)
		{
			this.updating?.Invoke(this);
			float num = 1f;
			float num2 = 1f;
			float num3 = 1f;
			float num4 = 1f;
			switch (sender.exhalacionModoUsando)
			{
			case ModoDeRespiracion.nasal:
				num = m_volumenModificableNasal.ModificarValor(modificadorDeVolumenGeneralDefaultNasal);
				num2 = m_pitchModificableNasal.ModificarValor(modificadorDePitchGeneralDefaultNasal);
				break;
			case ModoDeRespiracion.boca:
				num = m_volumenModificableVocal.ModificarValor(modificadorDeVolumenGeneralDefaultBocal);
				num2 = m_pitchModificableBocal.ModificarValor(modificadorDePitchGeneralDefaultBocal);
				break;
			default:
				throw new ArgumentOutOfRangeException(sender.exhalacionModoUsando.ToString());
			}
			switch (sender.inhalacionModoUsando)
			{
			case ModoDeRespiracion.nasal:
				num3 = m_volumenModificableNasal.ModificarValor(modificadorDeVolumenGeneralDefaultNasal);
				num4 = m_pitchModificableNasal.ModificarValor(modificadorDePitchGeneralDefaultNasal);
				break;
			case ModoDeRespiracion.boca:
				num3 = m_volumenModificableVocal.ModificarValor(modificadorDeVolumenGeneralDefaultBocal);
				num4 = m_pitchModificableBocal.ModificarValor(modificadorDePitchGeneralDefaultBocal);
				break;
			default:
				throw new ArgumentOutOfRangeException(sender.inhalacionModoUsando.ToString());
			}
			SetTargets();
			switch (sender.estado)
			{
			case TipoDeRespiracion.reposo:
				MuteAll();
				break;
			case TipoDeRespiracion.inhalacion:
			{
				Mute(@out.source);
				Config.SoundConfig inConfig = config.inConfig;
				Config.SoundConfig constanteConfig2 = config.constanteConfig;
				float num9 = LerpAlMedio(constanteConfig2.velocidadToMinVol, 1f, constanteConfig2.velocidadToMaxVol, constanteConfig2.minVol, constanteConfig2.defaultVol, constanteConfig2.maxVol, 1f, 1f, sender.currentFrecuenciaDeRespiracion);
				float num10 = LerpAlMedio(inConfig.velocidadToMinVol, sender.currentConfig.velovidadMaximaLlenado, inConfig.velocidadToMaxVol, inConfig.minVol, inConfig.defaultVol, inConfig.maxVol, 1f, 1f, Mathf.Abs(sender.capacidadVelocity));
				@in.source.volume = num10 * num9 * num * @in.volumenMod;
				if (inConfig.cambiarPitch)
				{
					float num11 = LerpAlMedio(inConfig.velocidadToMinPitch, sender.currentConfig.velovidadMaximaLlenado, inConfig.velocidadToMaxPitch, inConfig.minPitch, inConfig.defaultPitch, inConfig.maxPitch, 1f, 1f, Mathf.Abs(sender.capacidadVelocity));
					float num12 = 1f;
					if (constanteConfig2.cambiarPitch)
					{
						num12 = LerpAlMedio(constanteConfig2.velocidadToMinPitch, 1f, constanteConfig2.velocidadToMaxPitch, constanteConfig2.minPitch, constanteConfig2.defaultPitch, constanteConfig2.maxPitch, 1f, 1f, sender.currentFrecuenciaDeRespiracion);
					}
					@in.source.pitch = num11 * num12 * num2 * @in.pitchMod;
				}
				else
				{
					@in.source.pitch = 1f * num2 * @in.pitchMod;
				}
				CheckStartIn();
				break;
			}
			case TipoDeRespiracion.exhalacion:
			{
				Mute(@in.source);
				Config.SoundConfig outConfig = config.outConfig;
				Config.SoundConfig constanteConfig = config.constanteConfig;
				float num5 = LerpAlMedio(constanteConfig.velocidadToMinVol, 1f, constanteConfig.velocidadToMaxVol, constanteConfig.minVol, constanteConfig.defaultVol, constanteConfig.maxVol, 1f, 1f, sender.currentFrecuenciaDeRespiracion);
				float num6 = LerpAlMedio(outConfig.velocidadToMinVol, sender.currentConfig.velovidadMaximaLlenado, outConfig.velocidadToMaxVol, outConfig.minVol, outConfig.defaultVol, outConfig.maxVol, 1f, 1f, Mathf.Abs(sender.capacidadVelocity));
				@out.source.volume = num6 * num5 * num3 * @out.volumenMod;
				if (outConfig.cambiarPitch)
				{
					float num7 = LerpAlMedio(outConfig.velocidadToMinPitch, sender.currentConfig.velovidadMaximaLlenado, outConfig.velocidadToMaxPitch, outConfig.minPitch, outConfig.defaultPitch, outConfig.maxPitch, 1f, 1f, Mathf.Abs(sender.capacidadVelocity));
					float num8 = 1f;
					if (constanteConfig.cambiarPitch)
					{
						num8 = LerpAlMedio(constanteConfig.velocidadToMinPitch, 1f, constanteConfig.velocidadToMaxPitch, constanteConfig.minPitch, constanteConfig.defaultPitch, constanteConfig.maxPitch, 1f, 1f, sender.currentFrecuenciaDeRespiracion);
					}
					@out.source.pitch = num7 * num8 * num4 * @out.pitchMod;
				}
				else
				{
					@out.source.pitch = 1f * num4 * @out.pitchMod;
				}
				CheckStartOut();
				break;
			}
			default:
				throw new ArgumentOutOfRangeException(sender.estado.ToString());
			}
		}

		private void M_RespiracionEngine_onDisabled(object sender)
		{
			MuteAll();
			Clear();
		}

		public static float LerpAlMedio(float valueToMin, float valueToMedio, float valueToMax, float min, float medio, float max, float outPower, float inPower, float currentValue)
		{
			float x = MathfExtension.InverseLerpConMedio(valueToMin, valueToMedio, valueToMax, currentValue);
			x = x.OutPow(outPower);
			x = x.InPow(inPower);
			return MathfExtension.LerpConMedio(min, medio, max, x);
		}

		public static float Lerp(float valueToMin, float valueToMax, float min, float max, float outPower, float inPower, float currentValue)
		{
			float x = Mathf.InverseLerp(valueToMin, valueToMax, currentValue);
			x = x.OutPow(outPower);
			x = x.InPow(inPower);
			return Mathf.Lerp(min, max, x);
		}
	}
}
