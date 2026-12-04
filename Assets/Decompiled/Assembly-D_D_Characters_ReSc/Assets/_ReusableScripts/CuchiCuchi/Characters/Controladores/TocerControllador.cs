using System;
using System.Collections;
using Assets._ReusableScripts.Controllers;
using Assets._ReusableScripts.CuchiCuchi.Chars.Controladores;
using Assets._ReusableScripts.Globales.Mapas;
using Assets._ReusableScripts.Globales.Updater;
using Assets._ReusableScripts.Respiracion;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Characters.Controladores
{
	public sealed class TocerControllador : ControllerColaDePrioridadBase<TocerControllador.Stado, TocerControllador.Orden, TocerControllador.Colas, TocerControllador, int>
	{
		public delegate bool OnTociendoHandler();

		public delegate void OnTocerHandler();

		[Serializable]
		public sealed class Orden : OrdenBaseDeControllador
		{
			[SerializeField]
			private bool m_puedeTocerEstandoPenetrada;

			[SerializeField]
			private bool m_puedeRespirarPorBoca;

			[SerializeField]
			private TipoDeTocer m_tipoDeTocer;

			private OnTocerHandler m_onTocerBeforeStarting;

			private OnTociendoHandler m_onTocerStarting;

			private OnTocerHandler m_onTocerStared;

			private OnTocerHandler m_onTocer;

			private OnTociendoHandler m_onTociendo;

			private OnTocerHandler m_onTocio;

			[SerializeField]
			private bool m_capacidadPulmonesCheckeado;

			[SerializeField]
			private bool m_CambioDeEstadosEfectuados;

			[SerializeField]
			private bool m_capacidadPulmonesCheckeado2;

			[SerializeField]
			private bool m_aperturaDeBocaCheckeada;

			public Orden(OnTocerHandler onTocerBeforeStarting, OnTociendoHandler onTocerStarting, OnTocerHandler onTocerStared, OnTocerHandler onTocer, OnTociendoHandler onTociendo, OnTocerHandler onTocio, TipoDeTocer tipoDeTocer, bool puedeRespirarPorBoca, int prioridad, ControllerPrioridadConfig priConfig)
				: base(0, prioridad, -1f, priConfig, duracionEsFixed: true)
			{
				m_puedeRespirarPorBoca = puedeRespirarPorBoca;
				m_tipoDeTocer = tipoDeTocer;
				m_onTocerBeforeStarting = onTocerBeforeStarting;
				m_onTocerStarting = onTocerStarting;
				m_onTocerStared = onTocerStared;
				m_onTocer = onTocer;
				m_onTociendo = onTociendo;
				m_onTocio = onTocio;
			}

			protected override void OnStart(TocerControllador dataUpdate)
			{
				if (!m_puedeRespirarPorBoca)
				{
					dataUpdate.m_puedeRespirarBocaMod.valor.valor = false;
				}
			}

			protected override bool UpdateOrden(TocerControllador dataUpdate, bool esPrimerUpdate)
			{
				m_onTocerBeforeStarting?.Invoke();
				m_onTocerBeforeStarting = null;
				if (m_onTocerStarting != null)
				{
					if (m_onTocerStarting())
					{
						return true;
					}
					m_onTocerStarting = null;
				}
				m_onTocerStared?.Invoke();
				m_onTocerStared = null;
				if (Termino())
				{
					return false;
				}
				if (!m_capacidadPulmonesCheckeado)
				{
					if (dataUpdate.m_RespiracionEngine.capacidad < 0.9f)
					{
						dataUpdate.m_frecuenciaMinimaMod.valor.valor = 6.6666665f;
						dataUpdate.m_nextCambioFrecuenciaMod.valor.valor = 10f;
						dataUpdate.m_RespiracionEngine.ForzarLlenado();
						return true;
					}
					m_capacidadPulmonesCheckeado = true;
				}
				if (!m_CambioDeEstadosEfectuados)
				{
					dataUpdate.m_puedeRespirarNarizMod.valor.valor = false;
					dataUpdate.m_puedeRespirarBocaMod.valor.valor = true;
					dataUpdate.m_nextCambioFrecuenciaMod.valor.valor = 20f;
					dataUpdate.m_frecuenciaMinimaMod.valor.valor = 20f;
					dataUpdate.m_RespiracionEngine.ForzarVaciado();
					dataUpdate.m_xJawMod.valor.valor = 0f;
					dataUpdate.m_xLenguaMod.valor.valor = 0f;
					dataUpdate.m_MouthOpenMod.valor.valor = 0f;
					dataUpdate.m_TongueNarrowMod.valor.valor = 0f;
					dataUpdate.m_TongueOutMod.valor.valor = 0f;
					m_CambioDeEstadosEfectuados = true;
				}
				ConfigPara configPara = dataUpdate.ConfigDeTipo(m_tipoDeTocer);
				dataUpdate.m_xJawMod.valor.valor = MathfExtension.MoveTowardsAngleSmooth(dataUpdate.m_xJawMod.valor.valor, configPara.aperturaDeMandibula, base.estadoDeltaTime * dataUpdate.config.inVelocity * Mathf.Abs(configPara.aperturaDeMandibula), Mathf.Abs(configPara.aperturaDeMandibula) / 10f, 3f);
				dataUpdate.m_xLenguaMod.valor.valor = MathfExtension.MoveTowardsAngleSmooth(dataUpdate.m_xLenguaMod.valor.valor, configPara.rotationDeBaseDeLengua, base.estadoDeltaTime * dataUpdate.config.inVelocity * Mathf.Abs(configPara.rotationDeBaseDeLengua), Mathf.Abs(configPara.rotationDeBaseDeLengua) / 10f, 3f);
				dataUpdate.m_MouthOpenMod.valor.valor = MathfExtension.MoveTowardsAngleSmooth(dataUpdate.m_MouthOpenMod.valor.valor, configPara.shapeMouthOpen, base.estadoDeltaTime * dataUpdate.config.inVelocity * Mathf.Abs(configPara.shapeMouthOpen), Mathf.Abs(configPara.shapeMouthOpen) / 10f, 3f);
				dataUpdate.m_TongueNarrowMod.valor.valor = MathfExtension.MoveTowardsAngleSmooth(dataUpdate.m_TongueNarrowMod.valor.valor, configPara.shapeTongueNarrow, base.estadoDeltaTime * dataUpdate.config.inVelocity * Mathf.Abs(configPara.shapeTongueNarrow), Mathf.Abs(configPara.shapeTongueNarrow) / 10f, 3f);
				dataUpdate.m_TongueOutMod.valor.valor = MathfExtension.MoveTowardsAngleSmooth(dataUpdate.m_TongueOutMod.valor.valor, configPara.shapeTongueOut, base.estadoDeltaTime * dataUpdate.config.inVelocity * Mathf.Abs(configPara.shapeTongueOut), Mathf.Abs(configPara.shapeTongueOut) / 10f, 3f);
				if (!m_capacidadPulmonesCheckeado2)
				{
					if (dataUpdate.m_RespiracionEngine.capacidad > 0.1f)
					{
						return true;
					}
					dataUpdate.m_puedeRespirarNarizMod.valor.valor = false;
					dataUpdate.m_puedeRespirarBocaMod.valor.valor = false;
					m_capacidadPulmonesCheckeado2 = true;
				}
				if (ExtendedMonoBehaviour.AlmostEqual(dataUpdate.m_xJawMod.valor.valor, configPara.aperturaDeMandibula) && ExtendedMonoBehaviour.AlmostEqual(dataUpdate.m_xLenguaMod.valor.valor, configPara.rotationDeBaseDeLengua) && ExtendedMonoBehaviour.AlmostEqual(dataUpdate.m_MouthOpenMod.valor.valor, configPara.shapeMouthOpen) && ExtendedMonoBehaviour.AlmostEqual(dataUpdate.m_TongueNarrowMod.valor.valor, configPara.shapeTongueNarrow) && ExtendedMonoBehaviour.AlmostEqual(dataUpdate.m_TongueOutMod.valor.valor, configPara.shapeTongueOut))
				{
					m_onTocer?.Invoke();
					m_onTocer = null;
					bool valueOrDefault = m_onTociendo?.Invoke() == true;
					if (!valueOrDefault)
					{
						m_onTociendo = null;
						m_onTocio?.Invoke();
						m_onTocio = null;
					}
					return valueOrDefault;
				}
				return true;
			}

			protected override void OnDetenidaPorUsuario(TocerControllador dataUpdate)
			{
			}

			protected override bool OnTerminando(TocerControllador dataUpdate, bool primerUpdate, Orden ordenEsperandoDetencion)
			{
				ConfigPara configPara = dataUpdate.ConfigDeTipo(m_tipoDeTocer);
				dataUpdate.m_xJawMod.valor.valor = MathfExtension.MoveTowardsAngleSmooth(dataUpdate.m_xJawMod.valor.valor, 0f, base.estadoDeltaTime * dataUpdate.config.outVelocity * Mathf.Abs(configPara.aperturaDeMandibula), Mathf.Abs(configPara.aperturaDeMandibula) / 10f, 3f);
				dataUpdate.m_xLenguaMod.valor.valor = MathfExtension.MoveTowardsAngleSmooth(dataUpdate.m_xLenguaMod.valor.valor, 0f, base.estadoDeltaTime * dataUpdate.config.outVelocity * Mathf.Abs(configPara.rotationDeBaseDeLengua), Mathf.Abs(configPara.rotationDeBaseDeLengua) / 10f, 3f);
				dataUpdate.m_MouthOpenMod.valor.valor = MathfExtension.MoveTowardsAngleSmooth(dataUpdate.m_MouthOpenMod.valor.valor, 0f, base.estadoDeltaTime * dataUpdate.config.outVelocity * Mathf.Abs(configPara.shapeMouthOpen), Mathf.Abs(configPara.shapeMouthOpen) / 10f, 3f);
				dataUpdate.m_TongueNarrowMod.valor.valor = MathfExtension.MoveTowardsAngleSmooth(dataUpdate.m_TongueNarrowMod.valor.valor, 0f, base.estadoDeltaTime * dataUpdate.config.outVelocity * Mathf.Abs(configPara.shapeTongueNarrow), Mathf.Abs(configPara.shapeTongueNarrow) / 10f, 3f);
				dataUpdate.m_TongueOutMod.valor.valor = MathfExtension.MoveTowardsAngleSmooth(dataUpdate.m_TongueOutMod.valor.valor, 0f, base.estadoDeltaTime * dataUpdate.config.outVelocity * Mathf.Abs(configPara.shapeTongueOut), Mathf.Abs(configPara.shapeTongueOut) / 10f, 3f);
				if (ExtendedMonoBehaviour.AlmostEqual(dataUpdate.m_xJawMod.valor.valor, 0f) && ExtendedMonoBehaviour.AlmostEqual(dataUpdate.m_xLenguaMod.valor.valor, 0f) && ExtendedMonoBehaviour.AlmostEqual(dataUpdate.m_MouthOpenMod.valor.valor, 0f) && ExtendedMonoBehaviour.AlmostEqual(dataUpdate.m_TongueNarrowMod.valor.valor, 0f))
				{
					return ExtendedMonoBehaviour.AlmostEqual(dataUpdate.m_TongueOutMod.valor.valor, 0f);
				}
				return false;
			}

			protected override void OnTerminada(TocerControllador dataUpdate, bool abruptamente)
			{
				dataUpdate.m_puedeRespirarBocaMod.valor.valor = true;
				dataUpdate.m_puedeRespirarNarizMod.valor.valor = true;
				dataUpdate.m_frecuenciaMinimaMod.valor.valor = 0.5f;
				dataUpdate.m_xJawMod.valor.valor = 0f;
				dataUpdate.m_xLenguaMod.valor.valor = 0f;
				dataUpdate.m_MouthOpenMod.valor.valor = 0f;
				dataUpdate.m_TongueNarrowMod.valor.valor = 0f;
				dataUpdate.m_TongueOutMod.valor.valor = 0f;
			}
		}

		public enum TipoDeTocer
		{
			expulsion,
			expulsionSexy
		}

		[Serializable]
		public class Config
		{
			public float inVelocity = 4f;

			public float outVelocity = 3f;

			public ConfigPara expulsion = new ConfigPara
			{
				aperturaDeMandibula = 15f,
				rotationDeBaseDeLengua = -5f,
				shapeMouthOpen = 100f,
				shapeTongueOut = 75f,
				shapeTongueNarrow = -40f
			};

			public ConfigPara expulsionSexy = new ConfigPara
			{
				aperturaDeMandibula = 15f,
				rotationDeBaseDeLengua = -5f,
				shapeMouthOpen = 100f,
				shapeTongueOut = 150f,
				shapeTongueNarrow = -80f
			};
		}

		[Serializable]
		public class ConfigPara
		{
			public float aperturaDeMandibula;

			public float rotationDeBaseDeLengua;

			public float shapeMouthOpen;

			public float shapeTongueOut;

			public float shapeTongueNarrow;
		}

		public sealed class Colas : ColasBase
		{
		}

		public sealed class Stado : StadoBase
		{
		}

		private ControladorDeJawV2 m_controlladorDeJaw;

		private ModificadorDeFloat m_xJawMod;

		private IControladorDeBaseDeLengua m_ControladorDeBaseDeLengua;

		private ModificadorDeFloat m_xLenguaMod;

		private ControladorDeCCAnimationBlendShapes m_controllador;

		private ModificadorDeFloat m_MouthOpenMod;

		private ModificadorDeFloat m_TongueOutMod;

		private ModificadorDeFloat m_TongueNarrowMod;

		private RespiracionEngine m_RespiracionEngine;

		[SerializeField]
		private ModificadorDeBool m_puedeRespirarBocaMod;

		[SerializeField]
		private ModificadorDeBool m_puedeRespirarNarizMod;

		[SerializeField]
		private ModificadorDeFloat m_nextCambioFrecuenciaMod;

		[SerializeField]
		private ModificadorDeFloat m_frecuenciaMinimaMod;

		public Config config = new Config();

		protected override GlobalUpdater.UpdateType? updateTypeAutomatico => GlobalUpdater.UpdateType.updateAfterPupetMaster;

		protected override int cantidadDeEstados => 1;

		public override int cantidadMaximaEnCola => 100;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_controlladorDeJaw = this.GetComponentEnRoot<ControladorDeJawV2>();
			if (m_controlladorDeJaw == null)
			{
				throw new ArgumentNullException("m_controlladorDeJaw", "m_controlladorDeJaw null reference.");
			}
			m_RespiracionEngine = this.GetComponentEnRoot<RespiracionEngine>();
			if (m_RespiracionEngine == null)
			{
				throw new ArgumentNullException("m_SonidoDeRespiracion", "m_SonidoDeRespiracion null reference.");
			}
			m_controllador = this.GetComponentEnRoot<ControladorDeCCAnimationBlendShapes>();
			if (m_controllador == null)
			{
				throw new ArgumentNullException("m_RespiracionEngine", "m_RespiracionEngine null reference.");
			}
			m_ControladorDeBaseDeLengua = this.GetComponentEnRoot<IControladorDeBaseDeLengua>();
			if (m_ControladorDeBaseDeLengua == null)
			{
				throw new ArgumentNullException("m_ControladorDeBaseDeLengua", "m_ControladorDeBaseDeLengua null reference.");
			}
			SetYieldStart();
		}

		protected override IEnumerator YieldStartUnityEvent()
		{
			while (!m_controlladorDeJaw.isStared)
			{
				yield return null;
			}
			while (!m_RespiracionEngine.isStared)
			{
				yield return null;
			}
			while (!m_controllador.isStared)
			{
				yield return null;
			}
			while (!m_ControladorDeBaseDeLengua.isStared)
			{
				yield return null;
			}
			ControllerMultipleDirectoModificableDeUnSoloFloat.OrdenesDeID ordenesDeID = m_controlladorDeJaw.ObtenerOrdenesDeID(0, ControllerMultipleDirectoModificableDeUnSoloFloat.TipoDeOrden.obtenerMaximoAbsoluto);
			m_xJawMod = ordenesDeID.modificable.ObtenerModificadorNotNull(this);
			m_puedeRespirarBocaMod = m_RespiracionEngine.puedeRespirarPorBocaAND.ObtenerModificadorNotNull(this);
			m_puedeRespirarNarizMod = m_RespiracionEngine.puedeRespirarPorNarizAND.ObtenerModificadorNotNull(this);
			m_nextCambioFrecuenciaMod = m_RespiracionEngine.velocidadDeCambioDeFrecuenciaModificableNext.ObtenerModificadorNotNull(this);
			m_frecuenciaMinimaMod = m_RespiracionEngine.forzadorDeFrecuenciaDeRespiracionModificableMin.ObtenerModificadorNotNull(this);
			MapaDeCCAnimationBlendShapes instance = MapaSingleton<MapaDeCCAnimationBlendShapes>.instance;
			ControllerMultipleDirectoModificableDeUnSoloFloat.OrdenesDeID ordenesDeID2 = m_controllador.ObtenerOrdenesDeID(instance.Expresion_Mouth_Open__RL_44__, ControllerMultipleDirectoModificableDeUnSoloFloat.TipoDeOrden.obtenerMaximoAbsoluto);
			ControllerMultipleDirectoModificableDeUnSoloFloat.OrdenesDeID ordenesDeID3 = m_controllador.ObtenerOrdenesDeID(instance.ExpresionTongue_Out__RL_11__, ControllerMultipleDirectoModificableDeUnSoloFloat.TipoDeOrden.obtenerMaximoAbsoluto);
			ControllerMultipleDirectoModificableDeUnSoloFloat.OrdenesDeID ordenesDeID4 = m_controllador.ObtenerOrdenesDeID(instance.ExpresionTongue_Narrow__RL_12__, ControllerMultipleDirectoModificableDeUnSoloFloat.TipoDeOrden.obtenerMaximoAbsoluto);
			ordenesDeID2.modificable.LoadModificador(ref m_MouthOpenMod, this);
			ordenesDeID3.modificable.LoadModificador(ref m_TongueOutMod, this);
			ordenesDeID4.modificable.LoadModificador(ref m_TongueNarrowMod, this);
			ControllerMultipleDirectoModificableDeUnSoloFloat.OrdenesDeID ordenesDeID5 = m_ControladorDeBaseDeLengua.ObtenerOrdenesDeID(0, ControllerMultipleDirectoModificableDeUnSoloFloat.TipoDeOrden.obtenerMaximoAbsoluto);
			m_xLenguaMod = ordenesDeID5.modificable.ObtenerModificadorNotNull(this);
		}

		protected override void OnDestroyUnityEvent(bool quitting)
		{
			base.OnDestroyUnityEvent(quitting);
			m_puedeRespirarBocaMod?.TryRemoverDeOwner();
			m_puedeRespirarNarizMod?.TryRemoverDeOwner();
			m_nextCambioFrecuenciaMod?.TryRemoverDeOwner();
			m_frecuenciaMinimaMod?.TryRemoverDeOwner();
			m_xJawMod?.TryRemoverDeOwner();
			m_xLenguaMod?.TryRemoverDeOwner();
			m_MouthOpenMod?.TryRemoverDeOwner();
			m_TongueOutMod?.TryRemoverDeOwner();
			m_TongueNarrowMod?.TryRemoverDeOwner();
		}

		public bool TryTocer(OnTocerHandler onTocerBeforeStarting, OnTociendoHandler onTocerStarting, OnTocerHandler onTocerStared, OnTocerHandler onTocer, OnTociendoHandler onTociendo, OnTocerHandler onTocio, TipoDeTocer tipoDeTocer, bool puedeRespirarPorBoca, int prioridad, ControllerPrioridadConfig priConfig)
		{
			bool puedePonerEnCola = true;
			if (!VerificarSiPuedeEjecutarse(out var ordenOcupandoSlot, out var librePorquePrioridadEsMayor, 0, prioridad, priConfig, out var entraraACola, ref puedePonerEnCola))
			{
				return false;
			}
			if (entraraACola && !puedePonerEnCola)
			{
				return false;
			}
			Orden o = new Orden(onTocerBeforeStarting, onTocerStarting, onTocerStared, onTocer, onTociendo, onTocio, tipoDeTocer, puedeRespirarPorBoca, prioridad, priConfig);
			Procesar(ordenOcupandoSlot == null, librePorquePrioridadEsMayor, priConfig, o, interrumpirOrdenAbrutamente: false);
			return true;
		}

		public override int ParseIndexToTipoId(int index)
		{
			return 0;
		}

		public override int ParseTipoIdToindex(int tipoId)
		{
			return 0;
		}

		protected override TocerControllador ObtenerUpdateData()
		{
			return this;
		}

		private ConfigPara ConfigDeTipo(TipoDeTocer tipo)
		{
			return tipo switch
			{
				TipoDeTocer.expulsion => config.expulsion, 
				TipoDeTocer.expulsionSexy => config.expulsionSexy, 
				_ => throw new ArgumentOutOfRangeException(tipo.ToString()), 
			};
		}
	}
}
