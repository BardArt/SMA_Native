using System;
using System.Collections.Generic;
using Assets._ReusableScripts.CuchiCuchi.AI;
using Assets._ReusableScripts.CuchiCuchi.AI.ReactoresDeEstimulos;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Ai.Reactores.Dialogos.Clases;
using Assets._ReusableScripts.CuchiCuchi.Dialogos;
using Assets._ReusableScripts.CuchiCuchi.Dialogos.Genericos;
using Assets._ReusableScripts.CuchiCuchi.Dialogos.Genericos.Objetos;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Ai.Reactores.Dialogos.Abstract
{
	public abstract class ReactorDeBarkingBasicoConMultipleBarks : ReactorACalculoDeEstimulo<ICalculoDeEstimulo>
	{
		[Header("De Interaccion Estimulante")]
		[SerializeField]
		protected ReactorDeBarkingHandler m_handler = new ReactorDeBarkingHandler();

		public bool esMaxPrioridadParaController;

		public float prioridadModParaController = 1f;

		[SerializeField]
		[ReadOnlyUI]
		protected float m_internalPrioridadMod = 1f;

		[SerializeField]
		[ReadOnlyUI]
		private int m_currentBarkIndex = -1;

		[Header("Dialogos Util")]
		public bool autoIgnoreDialogosNoEncontrados = true;

		[SerializeField]
		private ObtenerDialogosUtil m_actualizacionUtil;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			IControlladorDeBark componentEnCharacter = this.GetComponentEnCharacter<IControlladorDeBark>();
			Personalidad componentEnCharacter2 = this.GetComponentEnCharacter<Personalidad>();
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

		protected override float CoolDownModificadorParaCalculo(ICalculoDeEstimulo calculo)
		{
			return 1f / m_handler.ModificadorTotal(calculo);
		}

		protected override float ProbabilidadPorSegundoModificadorParaCalculo(ICalculoDeEstimulo calculo)
		{
			return m_handler.ModificadorTotal(calculo);
		}

		protected void LoadDialogosHandler(out object productor, List<DialogoInfo> resultado, ICalculoDeEstimulo calculo, Localizacion cultura, object lastProductor, ReactorDeBarkingHandler handler)
		{
			LoadDialogosHandler(m_currentBarkIndex, out productor, resultado, calculo, cultura, lastProductor, handler);
		}

		protected bool DialogosEsValidoHandler(object productor, DialogoInfo dialogo, ICalculoDeEstimulo calculo, Localizacion cultura, ReactorDeBarkingHandler handler)
		{
			return DialogosEsValidoHandler(m_currentBarkIndex, productor, dialogo, calculo, cultura, handler);
		}

		protected virtual bool DialogosElegidoHandler(object productor, DialogoInfo dialogo, ICalculoDeEstimulo calculo, Localizacion cultura, ReactorDeBarkingHandler handl)
		{
			return DialogosElegidoHandler(m_currentBarkIndex, productor, dialogo, calculo, cultura, handl);
		}

		protected abstract void LoadDialogosHandler(int barkIndex, out object productor, List<DialogoInfo> resultado, ICalculoDeEstimulo calculo, Localizacion cultura, object lastProductor, ReactorDeBarkingHandler handler);

		protected virtual bool DialogosEsValidoHandler(int barkIndex, object productor, DialogoInfo dialogo, ICalculoDeEstimulo calculo, Localizacion cultura, ReactorDeBarkingHandler handler)
		{
			if (!(dialogo is DialogoInfoGenerico dialogoInfo))
			{
				return dialogo != null;
			}
			ICalculoDeEstimuloConEstado calculoDeEstimuloConEstado = calculo as ICalculoDeEstimuloConEstado;
			int? intensidad = null;
			if (calculoDeEstimuloConEstado != null)
			{
				intensidad = ObtenerIntensidad(m_currentBarkIndex, calculoDeEstimuloConEstado);
			}
			return m_actualizacionUtil.DialogoGenericoSePuedeActualizar(productor, dialogoInfo, calculo, intensidad, ignorarRedundancia: false, ignorarContextoErrado: false);
		}

		protected virtual bool DialogosElegidoHandler(int barkIndex, object productor, DialogoInfo dialogo, ICalculoDeEstimulo calculo, Localizacion cultura, ReactorDeBarkingHandler handl)
		{
			ICalculoDeEstimuloConEstado calculoDeEstimuloConEstado = calculo as ICalculoDeEstimuloConEstado;
			int? intensidad = null;
			if (calculoDeEstimuloConEstado != null)
			{
				intensidad = ObtenerIntensidad(m_currentBarkIndex, calculoDeEstimuloConEstado);
			}
			Personalidad.TipoDeRespuestaDeDialogoDeHeroina tipoDeRespuesta = m_handler.personalidad.ObtenerTipoDeRespuestaSegunPersonalidadYEmociones();
			(ObtenerDialogosUtil.Resultado, TipoDePalabraGenerica) tuple = m_actualizacionUtil.ActualizarDialogoGenerico(productor, (DialogoInfoGenerico)dialogo, calculo, m_handler.last, intensidad, tipoDeRespuesta);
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

		protected abstract int ObtenerIntensidad(int barkIndex, ICalculoDeEstimuloConEstado calculo);

		protected abstract float ObtenerPrioridadMod(int barkIndex, ICalculoDeEstimulo calculo);

		protected abstract float DelayParaIndex(int barkIndex, ICalculoDeEstimulo calculo);

		protected abstract float DuracionModParaIndex(int barkIndex, ICalculoDeEstimulo calculo);

		protected abstract int PrioridadOverrideParaIndex(int barkIndex, int calculada, ICalculoDeEstimulo calculo);

		protected abstract int BarksParaCalculo(ICalculoDeEstimulo calculo);

		protected override bool ReaccionarCalculo(ICalculoDeEstimulo calculo)
		{
			try
			{
				int num = BarksParaCalculo(calculo);
				bool flag = false;
				if (num <= 0)
				{
					flag = OnCalculoZeroBarksParaCalculo(calculo) || flag;
				}
				for (int i = 0; i < num; i++)
				{
					m_currentBarkIndex = i;
					int calculada = (esMaxPrioridadParaController ? int.MaxValue : ReactorSegundario.PrioridadParcer(calculo, baseConfig.prioridad, m_internalPrioridadMod * prioridadModParaController * ObtenerPrioridadMod(m_currentBarkIndex, calculo)));
					calculada = PrioridadOverrideParaIndex(m_currentBarkIndex, calculada, calculo);
					float delay = DelayParaIndex(m_currentBarkIndex, calculo);
					int intensidad = ((calculo is ICalculoDeEstimuloConEstado) ? ObtenerIntensidad(m_currentBarkIndex, (ICalculoDeEstimuloConEstado)calculo) : 0);
					flag = m_handler.ReaccionarCalculoDelayed(calculo, m_actualizacionUtil, intensidad, calculada, delay, forzarPuedePonerEnCola: true, DuracionModParaIndex(m_currentBarkIndex, calculo)) || flag;
				}
				OnCalculoReaccionado(calculo, flag);
				return flag;
			}
			finally
			{
				m_currentBarkIndex = -1;
			}
		}

		protected abstract bool OnCalculoZeroBarksParaCalculo(ICalculoDeEstimulo calculoReaccionado);

		protected abstract void OnCalculoReaccionado(ICalculoDeEstimulo calculoReaccionado, bool reaccionadoResultado);
	}
}
