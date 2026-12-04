using System;
using System.Collections.Generic;
using Assets._ReusableScripts.CuchiCuchi.AI;
using Assets._ReusableScripts.CuchiCuchi.AI.Emociones;
using Assets._ReusableScripts.CuchiCuchi.AI.Emociones.Handlers;
using Assets._ReusableScripts.CuchiCuchi.AI.Emociones.Handlers.FrameCalculos;
using Assets._ReusableScripts.CuchiCuchi.AI.Emociones.Handlers.FrameCalculos.Modificadores;
using Assets._ReusableScripts.CuchiCuchi.AI.Estimulos;
using Assets._ReusableScripts.CuchiCuchi.Estimulos;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Controllers.Interacciones.AI.Emociones.Handlers.FrameCalculos
{
	[RequireComponent(typeof(DesHieloPorCambioDeEmociones))]
	public sealed class DesHieloPorCambioDeEmocionesDependientes : CalculoDeEstimuloEnFrame<DesHieloPorCambioDeEmociones.Configuracion>, ICalculadorDeEstimuloConCalculosDeHielo, ICalculadorDeEstimuloConCalculos, ICalculadorDeEstimulo, IComponentAwakeable
	{
		public bool generarPoses = true;

		public bool generarManipulacion = true;

		private List<ICalculadorDeEstimuloDeCambioDePose> m_calculadoresCambioDePose;

		private List<ICalculadorDeEstimuloDeMovimientoDeBones> m_calculadoresMovimientoDeBone;

		[ReadOnlyUI]
		[SerializeField]
		private List<UnityEngine.Object> m_calculadoresCambioDePoseDEbug;

		[ReadOnlyUI]
		[SerializeField]
		private List<UnityEngine.Object> m_calculadoresMovimientoDeBoneDEbug;

		private DesHieloPorCambioDeEmociones m_DesHieloPorCambioDeEmociones;

		private DesHielo m_deshielo;

		private Personalidad m_Personalidad;

		private Dictionary<ICalculadorDeEstimulo, ICalculoDeInteracionEstimulanteConEstado> m_resultadosSegunCalculadores = new Dictionary<ICalculadorDeEstimulo, ICalculoDeInteracionEstimulanteConEstado>();

		[SerializeReference]
		private List<ICalculoDeInteracionEstimulanteConEstado> m_calculosEnFrameMasFuerteADebil = new List<ICalculoDeInteracionEstimulanteConEstado>();

		private Dictionary<ICalculoDeInteracionEstimulanteConEstado, (float, (int estimulado, int tipoDeEstimulo, int direccion, int subTipoDeEstimulo))> m_hieloValorBeforeUpdating = new Dictionary<ICalculoDeInteracionEstimulanteConEstado, (float, (int, int, int, int))>();

		private HashSet<(int, int, int, int)> m_estimuloRepetidoEnFrame = new HashSet<(int, int, int, int)>();

		[Obsolete("", true)]
		private List<(ICalculoDeEstimulo, float)> m_resultados = new List<(ICalculoDeEstimulo, float)>();

		[Obsolete("", true)]
		private ICalculoDeEstimulo m_masFuerte;

		private ModifiicablesDeDamageAndIntervalsEnEmocionDeInteraccion m_modificablesDeInteraccio;

		[Obsolete("", true)]
		public bool estimuloExisteEnFrame
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		[Obsolete("", true)]
		public ICalculoDeEstimulo calculoMasFuerteBase
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		public int cantidadDeCalculoConEstimulosEnFrameMasFuerteAMasDebil => m_calculosEnFrameMasFuerteADebil.Count;

		public int cantidadDeCalculosEnFrame => m_calculosEnFrameMasFuerteADebil.Count;

		public override TipoDeEstimulo tipoDeEstimulo => TipoDeEstimulo.None;

		[Obsolete("", true)]
		public override bool puedeSerUsadoPorAI => true;

		public ICalculoDeEstimulo GetCalculoConEstimulosEnFrameMasFuerteAMasDebilBase(int index)
		{
			return m_calculosEnFrameMasFuerteADebil[index];
		}

		public ICalculoDeEstimulo GetCalculoEnFrameBase(int index)
		{
			return m_calculosEnFrameMasFuerteADebil[index];
		}

		public bool TryInstantiateCalculoBase(out ICalculoDeEstimulo calculo)
		{
			calculo = null;
			return false;
		}

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_DesHieloPorCambioDeEmociones = GetComponent<DesHieloPorCambioDeEmociones>();
			DesHieloPorCambioDeEmociones.LoadLista(ref m_calculadoresCambioDePose, m_emocionesDeOwner, ref m_calculadoresCambioDePoseDEbug);
			DesHieloPorCambioDeEmociones.LoadLista(ref m_calculadoresMovimientoDeBone, m_emocionesDeOwner, ref m_calculadoresMovimientoDeBoneDEbug);
			foreach (ICalculadorDeEstimuloDeCambioDePose item in m_calculadoresCambioDePose)
			{
				if (item.TryInstantiateCalculo(out var calculo) && calculo is ICopiableA && calculo != null && calculo != null)
				{
					m_resultadosSegunCalculadores.Add(item, calculo);
					calculo.Clear();
				}
			}
			foreach (ICalculadorDeEstimuloDeMovimientoDeBones item2 in m_calculadoresMovimientoDeBone)
			{
				if (item2.TryInstantiateCalculo(out var calculo2) && calculo2 is ICopiableA && calculo2 != null && calculo2 != null)
				{
					m_resultadosSegunCalculadores.Add(item2, calculo2);
					calculo2.Clear();
				}
			}
			m_modificablesDeInteraccio = base.emo.GetComponentNotNull<ModifiicablesDeDamageAndIntervalsEnEmocionDeInteraccion>();
			config = m_DesHieloPorCambioDeEmociones.config;
		}

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			m_deshielo = GetComponentInParent<DesHielo>();
			m_Personalidad = this.GetComponentEnRoot<Personalidad>();
		}

		protected override bool EmocionPadreEsValida(Emocion emo)
		{
			return emo is DesHielo;
		}

		protected sealed override void Updating(float deltaTime)
		{
		}

		public float GetLastValue(ICalculoDeInteracionEstimulanteConEstado calculo, out (int estimulado, int tipoDeEstimulo, int direccion, int subTipoDeEstimulo) key)
		{
			(float, (int, int, int, int)) tuple = m_hieloValorBeforeUpdating[calculo];
			key = tuple.Item2;
			return tuple.Item1;
		}

		protected sealed override void DoUpdate(ref float generadoNoLimitado, ref float generadoLimitado, ref float cambiarValorDeEmocionDespuesDeTiempoMod, float deltaTime)
		{
			for (int i = 0; i < m_calculosEnFrameMasFuerteADebil.Count; i++)
			{
				(m_calculosEnFrameMasFuerteADebil[i] as IClearable)?.Clear();
			}
			m_calculosEnFrameMasFuerteADebil.Clear();
			m_hieloValorBeforeUpdating.Clear();
			m_estimuloRepetidoEnFrame.Clear();
			float generadoNoLimitadoNested = 0f;
			float generadoLimitadoNested = 0f;
			if (generarPoses)
			{
				DesHieloPorCambioDeEmociones.ProcesarCalculadores<ICalculadorDeEstimuloDeCambioDePose, ICalculoDeEstimuloPorCambioDePose, EstimuloPorCambiarPose>(this, m_deshielo, m_calculadoresCambioDePose, config, m_modificablesDeInteraccio, m_resultadosSegunCalculadores, m_hieloValorBeforeUpdating, m_estimuloRepetidoEnFrame, m_calculosEnFrameMasFuerteADebil, ref generadoNoLimitadoNested, ref generadoLimitadoNested);
			}
			if (generarManipulacion)
			{
				DesHieloPorCambioDeEmociones.ProcesarCalculadores<ICalculadorDeEstimuloDeMovimientoDeBones, ICalculoDeEstimuloPorMovimientoDeBones, EstimuloPorManipulacionDeBone>(this, m_deshielo, m_calculadoresMovimientoDeBone, config, m_modificablesDeInteraccio, m_resultadosSegunCalculadores, m_hieloValorBeforeUpdating, m_estimuloRepetidoEnFrame, m_calculosEnFrameMasFuerteADebil, ref generadoNoLimitadoNested, ref generadoLimitadoNested);
			}
			if (m_deshielo.value.total >= 100f)
			{
				generadoLimitadoNested = 0f;
			}
			generadoNoLimitado = generadoNoLimitadoNested;
			generadoLimitado = generadoLimitadoNested;
			m_calculosEnFrameMasFuerteADebil.SortMasFuerteAlMasDebil();
		}

		protected override float GetNextCoolDown()
		{
			return 0f;
		}
	}
}
