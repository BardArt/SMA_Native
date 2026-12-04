using System;
using System.Linq;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets.TValle.BeachGirl.Runtime;
using Assets.TValle.BeachGirl.Runtime.Sonidos.Characters;
using Assets.TValle.BeachGirl.Runtime.Sonidos.Characters.Mapas;
using Assets._ReusableScripts.Globales.Updater;
using Assets._ReusableScripts.Respiracion;
using Assets._ReusableScripts.Respiracion.Sonidos;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Characters.Controlladores.Sonido.Expresiones
{
	public sealed class ControlladorDeExpresionesVerbalesConSonido : ControllerColaDePrioridadBase<ControlladorDeExpresionesVerbalesConSonido.Stado, ControlladorDeExpresionesVerbalesConSonido.Orden, ControlladorDeExpresionesVerbalesConSonido.Colas, ControlladorDeExpresionesVerbalesConSonido, int>, ICharacterPuedeHablar
	{
		[Serializable]
		public sealed class Orden : OrdenBaseDeControllador
		{
			[ReadOnlyUI]
			[SerializeField]
			private bool m_usarGestosBucalesSegundarios;

			[ReadOnlyUI]
			[SerializeField]
			private ExpresionVerbalData m_mapa;

			[ReadOnlyUI]
			[SerializeField]
			private ExpresionVerbalData.ExprecionDeBocaEnTiempo m_lastExpresion;

			[NonSerialized]
			private bool m_usoBark;

			public Orden(ExpresionVerbalData mapa, int prioridad, float duracion, ControllerPrioridadConfig priConfig, bool usarGestosSegundarios)
				: base(0, prioridad, duracion, priConfig, duracionEsFixed: true)
			{
				if (mapa == null)
				{
					throw new ArgumentNullException("mapa", "mapa null reference.");
				}
				m_mapa = mapa;
				m_usarGestosBucalesSegundarios = usarGestosSegundarios;
				usarUnscaledTime = true;
			}

			protected override void OnDetenidaPorUsuario(ControlladorDeExpresionesVerbalesConSonido dataUpdate)
			{
			}

			protected override bool OnTerminando(ControlladorDeExpresionesVerbalesConSonido dataUpdate, bool primerUpdate, Orden ordenEsperandoDetencion)
			{
				return true;
			}

			protected override void OnTerminada(ControlladorDeExpresionesVerbalesConSonido dataUpdate, bool abruptamente)
			{
				m_lastExpresion = null;
				dataUpdate.m_narizSource.Stop();
				dataUpdate.m_bocaSource.Stop();
				AudioSource narizSource = dataUpdate.m_narizSource;
				bool enabled = (dataUpdate.m_bocaSource.enabled = false);
				narizSource.enabled = enabled;
				AudioSource narizSource2 = dataUpdate.m_narizSource;
				enabled = (dataUpdate.m_bocaSource.playOnAwake = false);
				narizSource2.playOnAwake = enabled;
				AudioSource narizSource3 = dataUpdate.m_narizSource;
				enabled = (dataUpdate.m_bocaSource.loop = false);
				narizSource3.loop = enabled;
				AudioSource narizSource4 = dataUpdate.m_narizSource;
				AudioClip clip = (dataUpdate.m_bocaSource.clip = null);
				narizSource4.clip = clip;
				if (m_usoBark)
				{
					dataUpdate.m_barkUI.Hide();
				}
				dataUpdate.m_RespiracionEngine.modoManualActivado = false;
			}

			protected override bool EsperandoFrameParaComenzar(ControlladorDeExpresionesVerbalesConSonido dataUpdate)
			{
				bool flag = base.EsperandoFrameParaComenzar(dataUpdate);
				dataUpdate.m_ControladorDeGestosDeBoca.DetenerGestos();
				dataUpdate.m_modificadorDeIgnorarOrdenesDeGestosDeBoca.valor.valor = true;
				dataUpdate.m_modificadorDeVelocidadDeDetencionDeGestosDeBoca.valor.valor = 3f;
				return dataUpdate.m_ControladorDeGestosDeBoca.AlgunaOrndeDeteniendose() || flag;
			}

			protected override void OnStart(ControlladorDeExpresionesVerbalesConSonido dataUpdate)
			{
				dataUpdate.m_modificadorDeIgnorarOrdenesDeGestosDeBoca.valor.valor = false;
				dataUpdate.m_modificadorDeVelocidadDeDetencionDeGestosDeBoca.valor.valor = 1f;
				m_lastExpresion = null;
				dataUpdate.m_narizSource.Stop();
				dataUpdate.m_bocaSource.Stop();
				AudioSource narizSource = dataUpdate.m_narizSource;
				bool playOnAwake = (dataUpdate.m_bocaSource.playOnAwake = false);
				narizSource.playOnAwake = playOnAwake;
				AudioSource narizSource2 = dataUpdate.m_narizSource;
				playOnAwake = (dataUpdate.m_bocaSource.loop = false);
				narizSource2.loop = playOnAwake;
				dataUpdate.m_bocaSource.clip = m_mapa.clip;
				dataUpdate.m_bocaSource.pitch = dataUpdate.m_CharacterPitchDeExpulsiones.pitchDeVocal * m_mapa.pitchMod;
				dataUpdate.m_bocaSource.volume = Singleton<ConfiguracionGeneralDeAudio>.instance.voice * m_mapa.volMod;
				AudioSource narizSource3 = dataUpdate.m_narizSource;
				playOnAwake = (dataUpdate.m_bocaSource.enabled = true);
				narizSource3.enabled = playOnAwake;
				dataUpdate.m_bocaSource.Play();
				m_usoBark = dataUpdate.m_barkUI.BarkPermanente(m_mapa.expresionEnTexto, string.Empty);
				if (m_usoBark)
				{
					dataUpdate.m_barkUI.barkText.color = dataUpdate.m_colorDeLetras;
				}
			}

			protected override bool UpdateOrden(ControlladorDeExpresionesVerbalesConSonido dataUpdate, bool esPrimerUpdate)
			{
				if (Termino())
				{
					return false;
				}
				if (dataUpdate.m_Conversador.estaConversando)
				{
					return false;
				}
				if (!dataUpdate.m_otrosPuedeHalbarIgnorandoEste.PuedeHablarConClaridad(out var _))
				{
					return false;
				}
				ExpresionVerbalData.ExprecionDeBocaEnTiempo exprecionDeBocaEnTiempo = m_mapa.ObtenerExpresionEnTiempo(base.currentUnscaledTime * dataUpdate.m_CharacterPitchDeExpulsiones.pitchDeVocal * m_mapa.pitchMod);
				if (exprecionDeBocaEnTiempo == null)
				{
					throw new ArgumentNullException("currentExpresion", "currentExpresion null reference.");
				}
				if (m_lastExpresion != exprecionDeBocaEnTiempo)
				{
					_ = m_lastExpresion;
					float duracionDeTipoDeRespiracion = exprecionDeBocaEnTiempo.duration / (dataUpdate.m_CharacterPitchDeExpulsiones.pitchDeVocal * m_mapa.pitchMod);
					TiposDeGestosDeBoca tiposDeGestosDeBoca = ((m_usarGestosBucalesSegundarios && exprecionDeBocaEnTiempo.gestoSegundario != TiposDeGestosDeBoca.None) ? exprecionDeBocaEnTiempo.gestoSegundario : exprecionDeBocaEnTiempo.gestoPrimario);
					if (tiposDeGestosDeBoca != TiposDeGestosDeBoca.None)
					{
						dataUpdate.m_ControladorDeGestosDeBoca.Gestuar(tiposDeGestosDeBoca, UnityEngine.Random.Range(0.7f, 1f).OutPow(2f), int.MaxValue, ControllerPrioridadConfig.interrumpir, duracionDeTipoDeRespiracion, puedePonerEnCola: false, () => !Termino(), dataUpdate.gestosBucalesInVel, dataUpdate.gestosBucalesOutVel);
					}
					else if (m_lastExpresion != null)
					{
						TiposDeGestosDeBoca tiposDeGestosDeBoca2 = ((m_usarGestosBucalesSegundarios && m_lastExpresion.gestoSegundario != TiposDeGestosDeBoca.None) ? m_lastExpresion.gestoSegundario : m_lastExpresion.gestoPrimario);
						if (tiposDeGestosDeBoca2 != TiposDeGestosDeBoca.None)
						{
							dataUpdate.m_ControladorDeGestosDeBoca.DetenerGesto(tiposDeGestosDeBoca2);
						}
					}
					m_lastExpresion = exprecionDeBocaEnTiempo;
					dataUpdate.m_RespiracionEngine.modoManualActivado = true;
					dataUpdate.m_RespiracionEngine.modoManualConfig = new RespiracionEngine.ModoManualConfig
					{
						duracionDeTipoDeRespiracion = duracionDeTipoDeRespiracion,
						modo = ((exprecionDeBocaEnTiempo.modoDeRespiracion == ExpresionVerbalData.ModoDeRespiracion.bucal) ? ModoDeRespiracion.boca : ModoDeRespiracion.nasal),
						tipo = ((exprecionDeBocaEnTiempo.tipoDeRespiracion != ExpresionVerbalData.TipoDeRespiracion.exhalacion) ? TipoDeRespiracion.inhalacion : TipoDeRespiracion.exhalacion),
						frequenciaDeRespiracion = 1f
					};
				}
				return true;
			}
		}

		public sealed class Colas : ColasBase
		{
		}

		public sealed class Stado : StadoBase
		{
		}

		[SerializeField]
		private AudioSource m_narizSource;

		[SerializeField]
		private AudioSource m_bocaSource;

		[NonSerialized]
		private Color m_colorDeLetras = new Color(0.9f, 0.72f, 0.72f, 1f);

		private ICharacterBarkUI m_barkUI;

		private ICharacterConversador m_Conversador;

		private RespiracionEngine m_RespiracionEngine;

		private IControladorDeGestosDeBoca m_ControladorDeGestosDeBoca;

		private CharacterPitchDeExpulsiones m_CharacterPitchDeExpulsiones;

		private SonidoDeRespiracion m_SonidoDeRespiracion;

		private ModificadorDeFloat m_modDeVolumenRespiracionNasal;

		private ModificadorDeFloat m_modDeVolumenRespiracionBucal;

		private ICharacterPuedeHablar[] m_otrosPuedeHalbarIgnorandoEste;

		public float gestosBucalesInVel = 0.85f;

		public float gestosBucalesOutVel = 0.333f;

		private ModificadorDeBool m_modificadorDeIgnorarOrdenesDeGestosDeBoca;

		private ModificadorDeFloat m_modificadorDeVelocidadDeDetencionDeGestosDeBoca;

		[Header("Testing")]
		[SerializeField]
		private ExpresionVerbalData m_mapaTesting;

		[SerializeField]
		private bool m_usarGestosSegundariosTesting;

		protected override GlobalUpdater.UpdateType? updateTypeAutomatico => GlobalUpdater.UpdateType.update1;

		protected override int cantidadDeEstados => 1;

		public override int cantidadMaximaEnCola => 0;

		public bool estaExpresando => base.currentStado.AlgunaEjecutandose();

		public bool PuedeIntentarHablar(out bool duracionEsIndefinida)
		{
			duracionEsIndefinida = false;
			return !base.currentStado.AlgunaEjecutandose();
		}

		public bool PuedeHablarConClaridad(out bool duracionEsIndefinida)
		{
			duracionEsIndefinida = false;
			return !base.currentStado.AlgunaEjecutandose();
		}

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_barkUI = this.GetComponentEnCharacter<ICharacterBarkUI>();
			if (m_barkUI == null)
			{
				throw new ArgumentNullException("m_barkUI", "m_barkUI null reference.");
			}
			m_RespiracionEngine = this.GetComponentEnRoot<RespiracionEngine>();
			if (m_RespiracionEngine == null)
			{
				throw new ArgumentNullException("m_RespiracionEngine", "m_RespiracionEngine null reference.");
			}
			m_ControladorDeGestosDeBoca = this.GetComponentEnRoot<IControladorDeGestosDeBoca>();
			if (m_ControladorDeGestosDeBoca == null)
			{
				throw new ArgumentNullException("m_ControladorDeGestosDeBoca", "m_ControladorDeGestosDeBoca null reference.");
			}
			m_Conversador = this.GetComponentEnRoot<ICharacterConversador>();
			if (m_Conversador == null)
			{
				throw new ArgumentNullException("m_Conversador", "m_Conversador null reference.");
			}
			m_SonidoDeRespiracion = this.GetComponentEnRoot<SonidoDeRespiracion>();
			if (m_SonidoDeRespiracion == null)
			{
				throw new ArgumentNullException("m_SonidoDeRespiracion", "m_SonidoDeRespiracion null reference.");
			}
			m_CharacterPitchDeExpulsiones = this.GetComponentEnRoot<CharacterPitchDeExpulsiones>();
			if (m_CharacterPitchDeExpulsiones == null)
			{
				throw new ArgumentNullException("m_CharacterPitchDeExpulsiones", "m_CharacterPitchDeExpulsiones null reference.");
			}
			if (m_narizSource == null)
			{
				throw new ArgumentNullException("m_narizSource", "m_narizSource null reference.");
			}
			if (m_bocaSource == null)
			{
				throw new ArgumentNullException("m_bocaSource", "m_bocaSource null reference.");
			}
			AudioSource narizSource = m_narizSource;
			bool playOnAwake = (m_bocaSource.playOnAwake = false);
			narizSource.playOnAwake = playOnAwake;
			AudioSource narizSource2 = m_narizSource;
			playOnAwake = (m_bocaSource.loop = false);
			narizSource2.loop = playOnAwake;
			m_otrosPuedeHalbarIgnorandoEste = (from item in this.GetComponentsEnRoot<ICharacterPuedeHablar>()
				where item != this
				select item).ToArray();
		}

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			m_modDeVolumenRespiracionNasal = m_SonidoDeRespiracion.volumenModificableNasal.ObtenerModificadorNotNull(this);
			m_modDeVolumenRespiracionBucal = m_SonidoDeRespiracion.volumenModificableVocal.ObtenerModificadorNotNull(this);
			m_modificadorDeVelocidadDeDetencionDeGestosDeBoca = m_ControladorDeGestosDeBoca.modificableDeVelocidadDeDetencion.ObtenerModificadorNotNull(this);
			m_modificadorDeIgnorarOrdenesDeGestosDeBoca = m_ControladorDeGestosDeBoca.modificableIgnorarOrdenes.ObtenerModificadorNotNull(this);
		}

		protected override void OnDestroyUnityEvent(bool quitting)
		{
			base.OnDestroyUnityEvent(quitting);
			m_modDeVolumenRespiracionNasal?.TryRemoverDeOwner();
			m_modDeVolumenRespiracionBucal?.TryRemoverDeOwner();
			m_modificadorDeVelocidadDeDetencionDeGestosDeBoca?.TryRemoverDeOwner();
			m_modificadorDeIgnorarOrdenesDeGestosDeBoca?.TryRemoverDeOwner();
		}

		protected override void ControllerUpdated()
		{
			if (base.currentStado.AlgunaEjecutandose())
			{
				m_modDeVolumenRespiracionNasal.valor.valor = 0f;
				m_modDeVolumenRespiracionBucal.valor.valor = 0f;
			}
			else
			{
				m_modDeVolumenRespiracionNasal.valor.valor = 1f;
				m_modDeVolumenRespiracionBucal.valor.valor = 1f;
			}
		}

		public bool PuedeExpresar()
		{
			if (!m_otrosPuedeHalbarIgnorandoEste.PuedeHablarConClaridad(out var _))
			{
				return false;
			}
			if (m_ControladorDeGestosDeBoca.Gestuandose().EsDeseoOral())
			{
				return false;
			}
			return true;
		}

		public bool Expresar(ExpresionVerbalData mapa, int prioridad, ControllerPrioridadConfig priConfig, bool usarGestosSegundarios = false)
		{
			if (mapa == null)
			{
				throw new ArgumentNullException("mapa", "mapa null reference.");
			}
			if (!PuedeExpresar())
			{
				return false;
			}
			bool puedePonerEnCola = false;
			if (!VerificarSiPuedeEjecutarse(out var ordenOcupandoSlot, out var librePorquePrioridadEsMayor, 0, prioridad, priConfig, out var entraraACola, ref puedePonerEnCola))
			{
				return false;
			}
			if (entraraACola && !puedePonerEnCola)
			{
				return false;
			}
			float duracion = mapa.Length(m_CharacterPitchDeExpulsiones.pitchDeVocal);
			Orden o = new Orden(mapa, prioridad, duracion, priConfig, usarGestosSegundarios);
			Procesar(ordenOcupandoSlot == null, librePorquePrioridadEsMayor, priConfig, o, interrumpirOrdenAbrutamente: false);
			return true;
		}

		protected override void OnAplicar2()
		{
			Expresar(m_mapaTesting, 1, ControllerPrioridadConfig.prioridad, m_usarGestosSegundariosTesting);
		}

		protected override CustomMonobehaviourBotonConfig Boton2()
		{
			return new CustomMonobehaviourBotonConfig
			{
				text = "Test",
				editorTimeVisible = false
			};
		}

		public override int ParseIndexToTipoId(int index)
		{
			return 0;
		}

		public override int ParseTipoIdToindex(int tipoId)
		{
			return 0;
		}

		protected override ControlladorDeExpresionesVerbalesConSonido ObtenerUpdateData()
		{
			return this;
		}
	}
}
