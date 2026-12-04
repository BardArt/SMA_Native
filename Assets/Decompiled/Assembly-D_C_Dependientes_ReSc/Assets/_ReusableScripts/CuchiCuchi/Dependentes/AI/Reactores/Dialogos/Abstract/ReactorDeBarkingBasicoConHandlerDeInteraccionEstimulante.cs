using System;
using System.Collections.Generic;
using Assets._ReusableScripts.CuchiCuchi.AI;
using Assets._ReusableScripts.CuchiCuchi.AI.Emociones.Handlers;
using Assets._ReusableScripts.CuchiCuchi.AI.ReactoresDeEstimulos;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Ai.Reactores.Dialogos.Clases;
using Assets._ReusableScripts.CuchiCuchi.Dialogos;
using Assets._ReusableScripts.CuchiCuchi.Dialogos.Genericos;
using Assets._ReusableScripts.CuchiCuchi.Dialogos.Genericos.Objetos;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Ai.Reactores.Dialogos.Abstract
{
	public abstract class ReactorDeBarkingBasicoConHandlerDeInteraccionEstimulante : ReactorACalculoDeEstimulo<ICalculoDeInteracionEstimulante>
	{
		public bool debugLogConHandler;

		[Header("Condiciones Estimulo")]
		public bool soloSiEsConsentido;

		[Header("Condiciones Para Personalidad")]
		public Personalidad.Tipo paraTipoDePersonalidad = Personalidad.Tipo.All;

		[Header("De Interaccion Estimulante")]
		[SerializeField]
		protected ReactorDeBarkingHandler m_handler = new ReactorDeBarkingHandler();

		public float prioridadModParaController = 1f;

		[SerializeField]
		[ReadOnlyUI]
		protected float m_internalPrioridadMod = 1f;

		[Header("Dialogos Util")]
		public bool autoIgnoreDialogosNoEncontrados = true;

		[SerializeField]
		private ObtenerDialogosUtil m_actualizacionUtil;

		private ConsentNecesario m_ConsentNecesario;

		protected IFemaleCharacterIdleable m_ownerCharacterIdleable;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_ownerCharacterIdleable = this.GetComponentEnRoot<IFemaleCharacterIdleable>();
			if (m_ownerCharacterIdleable == null)
			{
				throw new ArgumentNullException("m_ownerCharacterIdleable", "m_ownerCharacterIdleable null reference.");
			}
			IControlladorDeBark componentEnCharacter = this.GetComponentEnCharacter<IControlladorDeBark>();
			Personalidad componentEnCharacter2 = this.GetComponentEnCharacter<Personalidad>();
			m_ConsentNecesario = this.GetComponentEnCharacter<ConsentNecesario>();
			if (m_ConsentNecesario == null)
			{
				throw new ArgumentNullException("m_ConsentNecesario", "m_ConsentNecesario null reference.");
			}
			if (componentEnCharacter == null)
			{
				throw new ArgumentNullException("m_Controller", "m_Controller null reference.");
			}
			if (componentEnCharacter2 == null)
			{
				throw new ArgumentNullException("m_Personalidad", "m_Personalidad null reference.");
			}
			m_actualizacionUtil = new ObtenerDialogosUtil(this.GetComponentEnRoot<ICharacter>());
			m_actualizacionUtil.contexto = this;
			m_handler.Init(componentEnCharacter, componentEnCharacter2, LoadDialogosHandler, DialogosEsValidoHandler, DialogosElegidoHandler);
		}

		protected sealed override bool CalculoEsValido(ICalculoDeInteracionEstimulante calculo)
		{
			if (!EsCalculoEsValido(calculo))
			{
				return false;
			}
			int enumValue = (int)m_handler.personalidad.ObtenerTipoMayorDeCurrentFrame(IgnorarEmociones: false);
			if (!((int)paraTipoDePersonalidad).HasFlag(enumValue))
			{
				return false;
			}
			if (soloSiEsConsentido)
			{
				if (!(calculo is ICalculoDeInteracionEstimulanteDeParteEstimulante calculo2))
				{
					return false;
				}
				if (!m_ConsentNecesario.EsConsentidoConJerarquia(calculo2))
				{
					return false;
				}
			}
			return true;
		}

		protected abstract bool EsCalculoEsValido(ICalculoDeInteracionEstimulante calculo);

		protected abstract void LoadDialogosHandler(out object productor, List<DialogoInfo> resultado, ICalculoDeEstimulo calculo, Localizacion cultura, object lastProductor, ReactorDeBarkingHandler handler);

		protected virtual bool DialogosEsValidoHandler(object productor, DialogoInfo dialogo, ICalculoDeEstimulo calculo, Localizacion cultura, ReactorDeBarkingHandler handler)
		{
			if (!(dialogo is DialogoInfoGenerico dialogoInfo))
			{
				return dialogo != null;
			}
			ICalculoDeEstimuloConEstado calculoDeEstimuloConEstado = calculo as ICalculoDeEstimuloConEstado;
			int? intensidad = null;
			if (calculoDeEstimuloConEstado != null)
			{
				intensidad = ObtenerIntensidad(calculoDeEstimuloConEstado);
			}
			return m_actualizacionUtil.DialogoGenericoSePuedeActualizar(productor, dialogoInfo, (ICalculoDeInteracionEstimulante)calculo, intensidad, ignorarRedundancia: false, ignorarContextoErrado: false);
		}

		protected virtual bool DialogosElegidoHandler(object productor, DialogoInfo dialogo, ICalculoDeEstimulo calculo, Localizacion cultura, ReactorDeBarkingHandler handl)
		{
			ICalculoDeEstimuloConEstado calculoDeEstimuloConEstado = calculo as ICalculoDeEstimuloConEstado;
			int? intensidad = null;
			if (calculoDeEstimuloConEstado != null)
			{
				intensidad = ObtenerIntensidad(calculoDeEstimuloConEstado);
			}
			Personalidad.TipoDeRespuestaDeDialogoDeHeroina tipoDeRespuesta = m_handler.personalidad.ObtenerTipoDeRespuestaSegunPersonalidadYEmociones();
			(ObtenerDialogosUtil.Resultado, TipoDePalabraGenerica) tuple = m_actualizacionUtil.ActualizarDialogoGenerico(productor, (DialogoInfoGenerico)dialogo, (ICalculoDeInteracionEstimulante)calculo, m_handler.last, intensidad, tipoDeRespuesta);
			if (autoIgnoreDialogosNoEncontrados && tuple.Item1 == ObtenerDialogosUtil.Resultado.noExisteDialogo && productor != null)
			{
				if (productor == null)
				{
					Debug.LogWarning("No se pudo ignorar palabra generica, productor es nullo", this);
				}
				else
				{
					m_actualizacionUtil.AddIgnoracionDeProducor(productor, tuple.Item2);
				}
			}
			return tuple.Item1 == ObtenerDialogosUtil.Resultado.exito;
		}

		protected abstract int ObtenerIntensidad(ICalculoDeEstimuloConEstado calculoConEstado);

		protected abstract int ObtenerDuracionMod(ICalculoDeInteracionEstimulante calculoConEstado);

		protected override float CoolDownModificadorParaCalculo(ICalculoDeInteracionEstimulante calculo)
		{
			return 1f / m_handler.ModificadorTotal(calculo);
		}

		protected override float ProbabilidadPorSegundoModificadorParaCalculo(ICalculoDeInteracionEstimulante calculo)
		{
			return m_handler.ModificadorTotal(calculo);
		}

		protected override bool ReaccionarCalculo(ICalculoDeInteracionEstimulante calculo)
		{
			int prioridad = ReactorSegundario.PrioridadParcer(calculo, baseConfig.prioridad, m_internalPrioridadMod * prioridadModParaController);
			if (calculo is ICalculoDeEstimuloReaccionable { ignorarCoolDown: not false })
			{
				prioridad = int.MaxValue;
			}
			int intensidad = ((calculo is ICalculoDeEstimuloConEstado) ? ObtenerIntensidad((ICalculoDeEstimuloConEstado)calculo) : 0);
			bool flag = m_handler.ReaccionarCalculo(calculo, m_actualizacionUtil, intensidad, prioridad, ObtenerDuracionMod(calculo));
			OnCalculoReaccionado(calculo, flag);
			if (debugLogConHandler)
			{
				Debug.Log("Reacciono: " + flag, this);
			}
			return flag;
		}

		protected abstract void OnCalculoReaccionado(ICalculoDeInteracionEstimulante calculoReaccionado, bool reaccionadoResultado);
	}
}
