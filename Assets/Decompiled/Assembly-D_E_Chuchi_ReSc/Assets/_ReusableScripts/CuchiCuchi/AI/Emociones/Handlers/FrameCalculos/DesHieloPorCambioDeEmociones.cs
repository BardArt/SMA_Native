using System;
using System.Collections.Generic;
using Assets._ReusableScripts.CuchiCuchi.AI.Emociones.Handlers.FrameCalculos.Modificadores;
using Assets._ReusableScripts.CuchiCuchi.AI.Estimulos;
using Assets._ReusableScripts.CuchiCuchi.AI.Ropa.Estimulos;
using Assets._ReusableScripts.CuchiCuchi.AI.UmbralesV2;
using Assets._ReusableScripts.CuchiCuchi.Estimulos;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.AI.Emociones.Handlers.FrameCalculos
{
	public sealed class DesHieloPorCambioDeEmociones : CalculoDeEstimuloEnFrame<DesHieloPorCambioDeEmociones.Configuracion>, ICalculadorDeEstimuloConCalculosDeHielo, ICalculadorDeEstimuloConCalculos, ICalculadorDeEstimulo, IComponentAwakeable
	{
		[Serializable]
		public class Configuracion
		{
			[HideInInspector]
			[Obsolete("", true)]
			public float modVisual = 150f;

			[HideInInspector]
			[Obsolete("", true)]
			public float modTactil = 8f;

			[HideInInspector]
			[Obsolete("", true)]
			public float modCoital = 6f;

			public float modPorVisuales = 1f;

			public float modPorVerbales = 5f / 6f;

			public float modPorTactiles = 0.6666666f;

			public float modPorCoitales = 0.5f;

			public float modPorRecibidas = 1f;

			public float modPorDadas = 4f;

			public float modPorRecibidasTagHit = 0.125f;

			public float modPorDadasTagHit = 8f;

			public float aumentoPorEstimulacionGenerada = 0.01f;

			public float aumentoPorSegundo = 5f;

			[HideInInspector]
			[Obsolete("", true)]
			public float aumentoPorDecepcion = 0.1f;

			[HideInInspector]
			[Obsolete("", true)]
			public float aumentoPorDolor = 0.1f;

			[HideInInspector]
			[Obsolete("", true)]
			public float aumentoPorRage = 0.2f;

			[HideInInspector]
			[Obsolete("", true)]
			public float aumentoPorArousal = 2f;

			[HideInInspector]
			[Obsolete("", true)]
			public float aumentoPorAlegria = 3f;

			[HideInInspector]
			[Obsolete("", true)]
			public float aumentoPorPlacer = 6f;

			[HideInInspector]
			[Obsolete("", true)]
			public float aumentoPorConcent = 8f;
		}

		public bool generarVisuales = true;

		public bool generarTactil = true;

		public bool generarCoitales = true;

		public bool generarDesvestidura = true;

		private List<ICalculadorDeEstimuloCoital> m_calculadoresCoitales;

		private List<ICalculadorDeEstimuloVisual> m_calculadoresVisuales;

		private List<ICalculadorDeEstimuloTactil> m_calculadoresTactiles;

		private List<ICalculadorDeEstimuloPorDesvestir> m_calculadoresDesvestir;

		[ReadOnlyUI]
		[SerializeField]
		private List<UnityEngine.Object> m_calculadoresCoitalesDEbug;

		[ReadOnlyUI]
		[SerializeField]
		private List<UnityEngine.Object> m_calculadoresVisualesDEbug;

		[ReadOnlyUI]
		[SerializeField]
		private List<UnityEngine.Object> m_calculadoresTactilesDEbug;

		[ReadOnlyUI]
		[SerializeField]
		private List<UnityEngine.Object> m_calculadoresDesvestirDEbug;

		private DesHielo m_deshielo;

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

		public int cantidadDeCalculoConEstimulosEnFrameMasFuerteAMasDebil => m_calculosEnFrameMasFuerteADebil.Count;

		public int cantidadDeCalculosEnFrame => m_calculosEnFrameMasFuerteADebil.Count;

		public override TipoDeEstimulo tipoDeEstimulo => TipoDeEstimulo.None;

		[Obsolete("", true)]
		public ICalculoDeEstimulo calculoMasFuerteBase => m_masFuerte;

		[Obsolete("", true)]
		public bool estimuloExisteEnFrame => m_masFuerte != null;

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

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			m_deshielo = GetComponentInParent<DesHielo>();
			if (m_deshielo == null)
			{
				throw new ArgumentNullException("m_deshielo", "m_deshielo null reference.");
			}
			LoadLista(ref m_calculadoresCoitales, m_emocionesDeOwner, ref m_calculadoresCoitalesDEbug);
			LoadLista(ref m_calculadoresVisuales, m_emocionesDeOwner, ref m_calculadoresVisualesDEbug);
			LoadLista(ref m_calculadoresTactiles, m_emocionesDeOwner, ref m_calculadoresTactilesDEbug);
			LoadLista(ref m_calculadoresDesvestir, m_emocionesDeOwner, ref m_calculadoresDesvestirDEbug);
			foreach (ICalculadorDeEstimuloCoital calculadoresCoitale in m_calculadoresCoitales)
			{
				if (calculadoresCoitale.TryInstantiateCalculo(out var calculo) && calculo is ICopiableA && calculo != null && calculo != null)
				{
					m_resultadosSegunCalculadores.Add(calculadoresCoitale, calculo);
					calculo.Clear();
				}
			}
			foreach (ICalculadorDeEstimuloVisual calculadoresVisuale in m_calculadoresVisuales)
			{
				if (calculadoresVisuale.TryInstantiateCalculo(out var calculo2) && calculo2 is ICopiableA && calculo2 != null && calculo2 != null)
				{
					m_resultadosSegunCalculadores.Add(calculadoresVisuale, calculo2);
					calculo2.Clear();
				}
			}
			foreach (ICalculadorDeEstimuloTactil calculadoresTactile in m_calculadoresTactiles)
			{
				if (calculadoresTactile.TryInstantiateCalculo(out var calculo3) && calculo3 is ICopiableA && calculo3 != null && calculo3 != null)
				{
					m_resultadosSegunCalculadores.Add(calculadoresTactile, calculo3);
					calculo3.Clear();
				}
			}
			foreach (ICalculadorDeEstimuloPorDesvestir item in m_calculadoresDesvestir)
			{
				if (item.TryInstantiateCalculo(out var calculo4) && calculo4 is ICopiableA && calculo4 != null && calculo4 != null)
				{
					m_resultadosSegunCalculadores.Add(item, calculo4);
					calculo4.Clear();
				}
			}
			m_modificablesDeInteraccio = base.emo.GetComponentNotNull<ModifiicablesDeDamageAndIntervalsEnEmocionDeInteraccion>();
		}

		public static void LoadLista<T>(ref List<T> target, EmocionesFemeninas emocionesDeOwner, ref List<UnityEngine.Object> debug) where T : ICalculadorDeEstimulo
		{
			target = new List<T>();
			emocionesDeOwner.GetComponentsInChildren(includeInactive: false, target);
			target.RemoveAll((T c) => c.tipo != TipoDeCalculadorDeEstimulo.frame || (c.emo.reaccion != ReaccionHumana.dolor && c.emo.reaccion != ReaccionHumana.rabia && c.emo.reaccion != ReaccionHumana.placer && c.emo.reaccion != ReaccionHumana.decepcion));
			if (Application.isEditor)
			{
				debug = new List<UnityEngine.Object>();
				for (int num = 0; num < target.Count; num++)
				{
					debug.Add(target[num] as UnityEngine.Object);
				}
			}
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

		public static void ProcesarCalculadores<T_Calculadores, T_Calculo, T_Estimulo>(ICalculadorDeEstimulo calculadorDesHielo, DesHielo desHielo, List<T_Calculadores> calculadores, Configuracion config, ModifiicablesDeDamageAndIntervalsEnEmocionDeInteraccion m_modificablesDeInteraccio, Dictionary<ICalculadorDeEstimulo, ICalculoDeInteracionEstimulanteConEstado> resultadosSegunCalculadores, Dictionary<ICalculoDeInteracionEstimulanteConEstado, (float, (int estimulado, int tipoDeEstimulo, int direccion, int subTipoDeEstimulo))> m_hieloValorBeforeUpdating, HashSet<(int, int, int, int)> m_estimuloRepetidoEnFrame, List<ICalculoDeInteracionEstimulanteConEstado> calculosEnFrameMasFuerteADebilResultado, ref float generadoNoLimitadoNested, ref float generadoLimitadoNested) where T_Calculadores : ICalculadorDeEstimulo<T_Calculo> where T_Calculo : ICalculoDeEstimuloConEstado, ICalculoDeEstimulo<T_Estimulo>, ICalculoDeEstimuloDeParteEstimulante, IClearable where T_Estimulo : InteracionEstimulanteBasica
		{
			for (int i = 0; i < calculadores.Count; i++)
			{
				T_Calculadores val = calculadores[i];
				if (val.cantidadDeCalculoConEstimulosEnFrameMasFuerteAMasDebil == 0)
				{
					continue;
				}
				T_Calculo calculoConEstimulosEnFrameMasFuerteAMasDebil = val.GetCalculoConEstimulosEnFrameMasFuerteAMasDebil(0);
				if (!calculoConEstimulosEnFrameMasFuerteAMasDebil.esSingleEstado)
				{
					Debug.LogError("Procesador generico solo es compatible con calculos de un solo estado", calculoConEstimulosEnFrameMasFuerteAMasDebil as UnityEngine.Object);
					continue;
				}
				calculoConEstimulosEnFrameMasFuerteAMasDebil.GetSingleEstado(out var estado);
				if (calculoConEstimulosEnFrameMasFuerteAMasDebil.estimulo.tipoDeEstimulo == TipoDeEstimulo.None)
				{
					throw new NotSupportedException();
				}
				(int, int, int, int) key;
				float item = desHielo.ObtenerValor(calculoConEstimulosEnFrameMasFuerteAMasDebil, out key);
				(ParteDelCuerpoHumano, TipoDeEstimulo, DireccionDeEstimulo, ParteQuePuedeEstimular) key2 = ((ParteDelCuerpoHumano)key.Item1, (TipoDeEstimulo)key.Item2, (DireccionDeEstimulo)key.Item3, calculoConEstimulosEnFrameMasFuerteAMasDebil.estimulanteParte);
				if (!m_estimuloRepetidoEnFrame.Add(key))
				{
					continue;
				}
				float valor = GetValor(config, ref estado, calculoConEstimulosEnFrameMasFuerteAMasDebil, m_modificablesDeInteraccio, ref key2);
				valor = desHielo.SimularAumento(valor);
				if (!(valor <= 0f))
				{
					if (resultadosSegunCalculadores.TryGetValue(val, out var value))
					{
						(calculoConEstimulosEnFrameMasFuerteAMasDebil as ICopiableA).CopiarA(value);
						UmbralBasico.Estado estado2 = estado;
						estado2.SobreEscribirEstimulacionGeneradaEnFrame(valor, valor, 1f);
						value.SobreEscribirSingleEstado(ref estado2);
						value.emocion = desHielo;
						value.producidoPorSegundario = value.producidoPor;
						value.producidoPor = calculadorDesHielo;
						calculosEnFrameMasFuerteADebilResultado.Add(value);
						m_hieloValorBeforeUpdating[value] = (item, key);
					}
					desHielo.RegistrarEstimuloGenerico(calculoConEstimulosEnFrameMasFuerteAMasDebil.estimulo, valor, 0.01f, ref generadoNoLimitadoNested, ref generadoLimitadoNested);
				}
			}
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
			float generadoNoLimitado2 = 0f;
			float generadoLimitado2 = 0f;
			if (generarCoitales)
			{
				for (int j = 0; j < m_calculadoresCoitales.Count; j++)
				{
					ICalculadorDeEstimuloCoital calculadorDeEstimuloCoital = m_calculadoresCoitales[j];
					if (calculadorDeEstimuloCoital.cantidadDeCalculoConEstimulosEnFrameMasFuerteAMasDebil == 0)
					{
						continue;
					}
					ICalculoDeEstimuloCoitalHole calculoConEstimulosEnFrameMasFuerteAMasDebil = calculadorDeEstimuloCoital.GetCalculoConEstimulosEnFrameMasFuerteAMasDebil(0);
					calculoConEstimulosEnFrameMasFuerteAMasDebil.GetPenetracionEstado(out var penetracion);
					if (calculoConEstimulosEnFrameMasFuerteAMasDebil.estimulo.tipoDeEstimulo == TipoDeEstimulo.None)
					{
						throw new NotSupportedException();
					}
					(int, int, int, int) key;
					float item = m_deshielo.ObtenerValor(calculoConEstimulosEnFrameMasFuerteAMasDebil, out key);
					(ParteDelCuerpoHumano, TipoDeEstimulo, DireccionDeEstimulo, ParteQuePuedeEstimular) key2 = ((ParteDelCuerpoHumano)key.Item1, (TipoDeEstimulo)key.Item2, (DireccionDeEstimulo)key.Item3, calculoConEstimulosEnFrameMasFuerteAMasDebil.estimulanteParte);
					if (!m_estimuloRepetidoEnFrame.Add(key))
					{
						continue;
					}
					float valor = GetValor(config, ref penetracion, calculoConEstimulosEnFrameMasFuerteAMasDebil, m_modificablesDeInteraccio, ref key2);
					if (!(valor <= 0f))
					{
						if (m_resultadosSegunCalculadores.TryGetValue(calculadorDeEstimuloCoital, out var value))
						{
							ICalculoDeEstimuloCoitalHole calculoDeEstimuloCoitalHole = (ICalculoDeEstimuloCoitalHole)value;
							(calculoConEstimulosEnFrameMasFuerteAMasDebil as ICopiableA).CopiarA(calculoDeEstimuloCoitalHole);
							UmbralBasico.Estado estado = penetracion;
							estado.SobreEscribirEstimulacionGeneradaEnFrame(valor, valor, 1f);
							calculoDeEstimuloCoitalHole.SetEstadoAny(ref estado);
							value.emocion = m_deshielo;
							value.producidoPorSegundario = value.producidoPor;
							value.producidoPor = this;
							m_calculosEnFrameMasFuerteADebil.Add(value);
							m_hieloValorBeforeUpdating[value] = (item, key);
						}
						m_deshielo.RegistrarEstimulo(calculoConEstimulosEnFrameMasFuerteAMasDebil.estimulo, valor, 0.01f, ref generadoNoLimitado2, ref generadoLimitado2);
					}
				}
			}
			if (generarVisuales)
			{
				ProcesarCalculadores<ICalculadorDeEstimuloVisual, ICalculoDeEstimuloVisual, EstimuloVisual>(this, m_deshielo, m_calculadoresVisuales, config, m_modificablesDeInteraccio, m_resultadosSegunCalculadores, m_hieloValorBeforeUpdating, m_estimuloRepetidoEnFrame, m_calculosEnFrameMasFuerteADebil, ref generadoNoLimitado2, ref generadoLimitado2);
			}
			if (generarTactil)
			{
				ProcesarCalculadores<ICalculadorDeEstimuloTactil, ICalculoDeEstimuloTactil, EstimuloTactil>(this, m_deshielo, m_calculadoresTactiles, config, m_modificablesDeInteraccio, m_resultadosSegunCalculadores, m_hieloValorBeforeUpdating, m_estimuloRepetidoEnFrame, m_calculosEnFrameMasFuerteADebil, ref generadoNoLimitado2, ref generadoLimitado2);
			}
			if (generarDesvestidura)
			{
				ProcesarCalculadores<ICalculadorDeEstimuloPorDesvestir, ICalculoDeEstimuloPorDesvestir, EstimuloPorDesvestir>(this, m_deshielo, m_calculadoresDesvestir, config, m_modificablesDeInteraccio, m_resultadosSegunCalculadores, m_hieloValorBeforeUpdating, m_estimuloRepetidoEnFrame, m_calculosEnFrameMasFuerteADebil, ref generadoNoLimitado2, ref generadoLimitado2);
			}
			if (m_deshielo.value.total >= 100f)
			{
				generadoLimitado2 = 0f;
			}
			generadoNoLimitado = generadoNoLimitado2;
			generadoLimitado = generadoLimitado2;
			m_calculosEnFrameMasFuerteADebil.SortMasFuerteAlMasDebil();
		}

		public static float GetValor(Configuracion config, ref UmbralBasico.Estado estado, ICalculoDeInteracionEstimulante calculo, ModifiicablesDeDamageAndIntervalsEnEmocionDeInteraccion m_modificablesDeInteraccio, ref (ParteDelCuerpoHumano estimulado, TipoDeEstimulo tipoDeEstimulo, DireccionDeEstimulo direccion, ParteQuePuedeEstimular estimulanteParte) key)
		{
			if (calculo?.emocion == null)
			{
				return 0f;
			}
			float num = config.aumentoPorSegundo;
			ModifiicablesDeDamageAndIntervalsEnEmocionDeInteraccion.ModificablesMix modificador = m_modificablesDeInteraccio.GetModificador(calculo.estimuloBasico, key.estimulado, key.estimulanteParte);
			ModifiicablesDeDamageAndIntervalsEnEmocionDeInteraccion.ModificablesAdvanced advanced = modificador.advanced;
			if (advanced != null)
			{
				num *= advanced.gainModificable.ModificarValor(1f);
			}
			ModifiicablesDeDamageAndIntervalsEnEmocionDeInteraccion.ModificablesTradicional tradicional = modificador.tradicional;
			if (tradicional != null)
			{
				num *= tradicional.gainModificable.ModificarValor(1f);
			}
			float num2 = calculo.estimuloBasico.tipoDeEstimulo.GetTipoBasico() switch
			{
				TipoDeEstimuloBasico.visual => config.modPorVisuales, 
				TipoDeEstimuloBasico.verbal => config.modPorVerbales, 
				TipoDeEstimuloBasico.tactil => config.modPorTactiles, 
				TipoDeEstimuloBasico.coital => config.modPorCoitales, 
				_ => throw new ArgumentOutOfRangeException(calculo.estimuloBasico.tipoDeEstimulo.GetTipoBasico().ToString()), 
			};
			float num3;
			float num4;
			switch (calculo.estimuloBasico.tipo)
			{
			case DireccionDeEstimulo.recibida:
				num3 = config.modPorRecibidas;
				num4 = ((calculo.tag == "golpe") ? config.modPorRecibidasTagHit : 1f);
				break;
			case DireccionDeEstimulo.dada:
				num3 = config.modPorDadas;
				num4 = ((calculo.tag == "golpe") ? config.modPorDadasTagHit : 1f);
				break;
			default:
				throw new ArgumentOutOfRangeException(calculo.estimuloBasico.tipo.ToString());
			}
			float num5 = num * (calculo.estimuloBasico.esUnaVez ? 2.5f : Time.deltaTime);
			float num6 = estado.estimulacionGeneradaEnFrame * config.aumentoPorEstimulacionGenerada;
			return (num5 + num6) * num2 * num3 * num4;
		}

		protected override float GetNextCoolDown()
		{
			return 0f;
		}

		public bool TryInstantiateCalculoBase(out ICalculoDeEstimulo calculo)
		{
			calculo = null;
			return false;
		}

		bool ICalculadorDeEstimulo.isActiveAndEnabled => base.isActiveAndEnabled;

		bool ICalculadorDeEstimulo.enabled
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

		string ICalculadorDeEstimulo.name => base.name;

		bool IComponentAwakeable.isAwaken => base.isAwaken;

		void IComponentAwakeable.ManualAwake()
		{
			ManualAwake();
		}
	}
}
