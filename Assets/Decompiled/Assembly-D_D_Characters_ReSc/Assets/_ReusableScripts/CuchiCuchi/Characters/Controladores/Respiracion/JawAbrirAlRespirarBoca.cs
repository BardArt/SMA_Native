using System;
using Assets._ReusableScripts.Controllers;
using Assets._ReusableScripts.CuchiCuchi.Chars.Controladores;
using Assets._ReusableScripts.Respiracion;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Characters.Controladores.Respiracion
{
	public class JawAbrirAlRespirarBoca : CustomUpdatedMonobehaviourBase
	{
		[Serializable]
		public class Config
		{
			[Serializable]
			public class ConfigDeTipo
			{
				public float freqToMinApertura = 0.5f;

				public float freqToMaxApertura = 8f;

				public float minApertura;

				public float maxApertura;

				public float outPowerVol = 1.5f;
			}

			public float velocidadDeCambioV2 = 100f;

			public ConfigDeTipo reposo = new ConfigDeTipo
			{
				minApertura = 1.25f,
				maxApertura = 2.5f,
				outPowerVol = 2f
			};

			public ConfigDeTipo inhalacion = new ConfigDeTipo
			{
				minApertura = 1.5f,
				maxApertura = 3f,
				outPowerVol = 2f
			};

			public ConfigDeTipo exhalacion = new ConfigDeTipo
			{
				minApertura = 1f,
				maxApertura = 2f,
				outPowerVol = 2f
			};
		}

		private ModificadorDeFloat m_xModificador;

		private ControladorDeJawV2 m_controlladorDeJaw;

		private RespiracionEngine m_RespiracionEngine;

		public Config config = new Config();

		[ReadOnlyUI]
		[SerializeField]
		private float m_targetX;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_controlladorDeJaw = this.GetComponentEnRoot<ControladorDeJawV2>();
			if (m_controlladorDeJaw == null)
			{
				throw new ArgumentNullException("m_controlladorDeJaw", "m_controlladorDeJaw null reference.");
			}
			if (m_controlladorDeJaw.isStared)
			{
				throw new InvalidOperationException();
			}
			m_controlladorDeJaw.stared += M_controlladorDeJaw_stared;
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
			m_xModificador.TryRemoverDeOwner();
			m_RespiracionEngine.updated -= M_RespiracionEngine_updated;
		}

		private void M_controlladorDeJaw_stared(object obj)
		{
			ControllerMultipleDirectoModificableDeUnSoloFloat.OrdenesDeID ordenesDeID = m_controlladorDeJaw.ObtenerOrdenesDeID(0, ControllerMultipleDirectoModificableDeUnSoloFloat.TipoDeOrden.obtenerMaximoAbsoluto);
			m_xModificador = ordenesDeID.modificable.ObtenerModificadorNotNull(this);
		}

		private void M_RespiracionEngine_updated(float deltaTime, RespiracionEngine sender)
		{
			m_targetX = 0f;
			switch (sender.estado)
			{
			case TipoDeRespiracion.reposo:
				if (sender.exhalacionModoUsando == ModoDeRespiracion.boca)
				{
					m_targetX = MathfExtension.LerpMinToMax(config.reposo.freqToMinApertura, config.reposo.freqToMaxApertura, config.reposo.minApertura, config.reposo.maxApertura, config.reposo.outPowerVol, sender.currentFrecuenciaDeRespiracion);
				}
				break;
			case TipoDeRespiracion.inhalacion:
				if (sender.inhalacionModoUsando == ModoDeRespiracion.boca)
				{
					m_targetX = MathfExtension.LerpMinToMax(config.inhalacion.freqToMinApertura, config.inhalacion.freqToMaxApertura, config.inhalacion.minApertura, config.inhalacion.maxApertura, config.inhalacion.outPowerVol, sender.currentFrecuenciaDeRespiracion);
				}
				break;
			case TipoDeRespiracion.exhalacion:
				if (sender.exhalacionModoUsando == ModoDeRespiracion.boca)
				{
					m_targetX = MathfExtension.LerpMinToMax(config.exhalacion.freqToMinApertura, config.exhalacion.freqToMaxApertura, config.exhalacion.minApertura, config.exhalacion.maxApertura, config.exhalacion.outPowerVol, sender.currentFrecuenciaDeRespiracion);
				}
				break;
			default:
				throw new ArgumentOutOfRangeException(sender.estado.ToString());
			}
			float num = Mathf.Lerp(1f, 2f, Mathf.InverseLerp(0.5f, 8f, sender.currentFrecuenciaDeRespiracion));
			m_xModificador.valor.valor = MathfExtension.MoveTowardsAngleSmooth(m_xModificador.valor.valor, m_targetX, deltaTime * config.velocidadDeCambioV2 * num, 30f, 3f);
		}
	}
}
