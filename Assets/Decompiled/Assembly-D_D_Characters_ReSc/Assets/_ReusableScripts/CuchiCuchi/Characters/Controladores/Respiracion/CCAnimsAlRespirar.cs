using System;
using Assets._ReusableScripts.Controllers;
using Assets._ReusableScripts.CuchiCuchi.Chars.Controladores;
using Assets._ReusableScripts.Globales.Mapas;
using Assets._ReusableScripts.Respiracion;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Characters.Controladores.Respiracion
{
	public class CCAnimsAlRespirar : CustomUpdatedMonobehaviourBase
	{
		[Serializable]
		public class Config
		{
			[Serializable]
			public class ConfigDeTipo
			{
				public float freqToMinWeight = 0.5f;

				public float freqToMaxWeight = 8f;

				public float minApertura;

				public float maxApertura;

				public float outPowerVol = 1.5f;
			}

			public float velocidadDeCambioBocaV2 = 50f;

			public float velocidadDeCambioNarizV2 = 50f;

			public ConfigDeTipo reposo = new ConfigDeTipo
			{
				minApertura = 30f,
				maxApertura = 90f,
				outPowerVol = 3f
			};

			public ConfigDeTipo inhalacion = new ConfigDeTipo
			{
				minApertura = 30f,
				maxApertura = 90f,
				outPowerVol = 3f
			};

			public ConfigDeTipo exhalacion = new ConfigDeTipo
			{
				minApertura = 15f,
				maxApertura = 45f,
				outPowerVol = 3f
			};

			public ConfigDeTipo inhalacionNasal = new ConfigDeTipo
			{
				minApertura = 0f,
				maxApertura = 20f,
				outPowerVol = 3f
			};
		}

		private ControladorDeCCAnimationBlendShapes m_controllador;

		private RespiracionEngine m_RespiracionEngine;

		private ModificadorDeFloat MouthOpen;

		private ModificadorDeFloat LipsJutOpen;

		private ModificadorDeFloat NoseFlankRaise;

		public Config config = new Config();

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_controllador = this.GetComponentEnRoot<ControladorDeCCAnimationBlendShapes>();
			if (m_controllador == null)
			{
				throw new ArgumentNullException("m_RespiracionEngine", "m_RespiracionEngine null reference.");
			}
			if (m_controllador.isStared)
			{
				throw new InvalidOperationException();
			}
			m_controllador.stared += M_controlladorDeJaw_stared;
			m_RespiracionEngine = this.GetComponentEnRoot<RespiracionEngine>();
			if (m_RespiracionEngine == null)
			{
				throw new ArgumentNullException("m_SonidoDeRespiracion", "m_SonidoDeRespiracion null reference.");
			}
			m_RespiracionEngine.updated += M_RespiracionEngine_updated;
		}

		protected override void OnDestroyUnityEvent(bool quitting)
		{
			base.OnDestroyUnityEvent(quitting);
			MouthOpen.TryRemoverDeOwner();
			LipsJutOpen.TryRemoverDeOwner();
			NoseFlankRaise.TryRemoverDeOwner();
			m_RespiracionEngine.updated -= M_RespiracionEngine_updated;
		}

		private void M_controlladorDeJaw_stared(object obj)
		{
			MapaDeCCAnimationBlendShapes instance = MapaSingleton<MapaDeCCAnimationBlendShapes>.instance;
			ControllerMultipleDirectoModificableDeUnSoloFloat.OrdenesDeID ordenesDeID = m_controllador.ObtenerOrdenesDeID(instance.Expresion_Mouth_Open__RL_44__, ControllerMultipleDirectoModificableDeUnSoloFloat.TipoDeOrden.obtenerPromedio);
			ControllerMultipleDirectoModificableDeUnSoloFloat.OrdenesDeID ordenesDeID2 = m_controllador.ObtenerOrdenesDeID(instance.Expresion_Lips_Jut_Open__RL_39__, ControllerMultipleDirectoModificableDeUnSoloFloat.TipoDeOrden.obtenerPromedio);
			ControllerMultipleDirectoModificableDeUnSoloFloat.OrdenesDeID ordenesDeID3 = m_controllador.ObtenerOrdenesDeID(instance.Expresion_Nose_Flank_Raise__RL_30__, ControllerMultipleDirectoModificableDeUnSoloFloat.TipoDeOrden.obtenerPromedio);
			ordenesDeID.modificable.LoadModificador(ref MouthOpen, this);
			ordenesDeID2.modificable.LoadModificador(ref LipsJutOpen, this);
			ordenesDeID3.modificable.LoadModificador(ref NoseFlankRaise, this);
		}

		private void M_RespiracionEngine_updated(float deltaTime, RespiracionEngine sender)
		{
			ActualizarMouthOpen(deltaTime, sender);
			ActualizarLipsJutOpen(deltaTime, sender);
			ActualizarNoseFlankRaise(deltaTime, sender);
		}

		private void ActualizarMouthOpen(float deltaTime, RespiracionEngine sender)
		{
			float target = 0f;
			switch (sender.estado)
			{
			case TipoDeRespiracion.reposo:
				if (sender.exhalacionModoUsando == ModoDeRespiracion.boca)
				{
					target = MathfExtension.LerpMinToMax(config.reposo.freqToMinWeight, config.reposo.freqToMaxWeight, config.reposo.minApertura, config.reposo.maxApertura, config.reposo.outPowerVol, sender.currentFrecuenciaDeRespiracion);
				}
				break;
			case TipoDeRespiracion.inhalacion:
				if (sender.inhalacionModoUsando == ModoDeRespiracion.boca)
				{
					target = MathfExtension.LerpMinToMax(config.inhalacion.freqToMinWeight, config.inhalacion.freqToMaxWeight, config.inhalacion.minApertura, config.inhalacion.maxApertura, config.inhalacion.outPowerVol, sender.currentFrecuenciaDeRespiracion);
				}
				break;
			default:
				throw new ArgumentOutOfRangeException(sender.estado.ToString());
			case TipoDeRespiracion.exhalacion:
				break;
			}
			float num = Mathf.Lerp(1f, 4f, Mathf.InverseLerp(0.5f, 8f, sender.currentFrecuenciaDeRespiracion));
			MouthOpen.valor.valor = MathfExtension.MoveTowardsAngleSmooth(MouthOpen.valor.valor, target, deltaTime * config.velocidadDeCambioBocaV2 * num, 50f, 1.5f);
		}

		private void ActualizarLipsJutOpen(float deltaTime, RespiracionEngine sender)
		{
			float target = 0f;
			switch (sender.estado)
			{
			case TipoDeRespiracion.exhalacion:
				if (sender.exhalacionModoUsando == ModoDeRespiracion.boca)
				{
					target = MathfExtension.LerpMinToMax(config.exhalacion.freqToMinWeight, config.exhalacion.freqToMaxWeight, config.exhalacion.minApertura, config.exhalacion.maxApertura, config.exhalacion.outPowerVol, sender.currentFrecuenciaDeRespiracion);
				}
				break;
			default:
				throw new ArgumentOutOfRangeException(sender.estado.ToString());
			case TipoDeRespiracion.reposo:
			case TipoDeRespiracion.inhalacion:
				break;
			}
			float num = Mathf.Lerp(1f, 4f, Mathf.InverseLerp(0.5f, 8f, sender.currentFrecuenciaDeRespiracion));
			LipsJutOpen.valor.valor = MathfExtension.MoveTowardsAngleSmooth(LipsJutOpen.valor.valor, target, deltaTime * config.velocidadDeCambioBocaV2 * num, 50f, 1.5f);
		}

		private void ActualizarNoseFlankRaise(float deltaTime, RespiracionEngine sender)
		{
			float target = 0f;
			switch (sender.estado)
			{
			case TipoDeRespiracion.inhalacion:
				if (sender.inhalacionModoUsando == ModoDeRespiracion.nasal)
				{
					target = MathfExtension.LerpMinToMax(config.inhalacionNasal.freqToMinWeight, config.inhalacionNasal.freqToMaxWeight, config.inhalacionNasal.minApertura, config.inhalacionNasal.maxApertura, config.inhalacionNasal.outPowerVol, sender.currentFrecuenciaDeRespiracion);
				}
				break;
			default:
				throw new ArgumentOutOfRangeException(sender.estado.ToString());
			case TipoDeRespiracion.reposo:
			case TipoDeRespiracion.exhalacion:
				break;
			}
			float num = Mathf.Lerp(1f, 4f, Mathf.InverseLerp(0.5f, 8f, sender.currentFrecuenciaDeRespiracion));
			NoseFlankRaise.valor.valor = MathfExtension.MoveTowardsAngleSmooth(NoseFlankRaise.valor.valor, target, deltaTime * config.velocidadDeCambioNarizV2 * num, 50f, 1.5f);
		}
	}
}
