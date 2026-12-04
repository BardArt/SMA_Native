using System;
using System.Collections.Generic;
using Assets._ReusableScripts.CuchiCuchi.AI.Estimulos;
using Assets._ReusableScripts.CuchiCuchi.AI.Ropa.Estimulos;
using Assets._ReusableScripts.CuchiCuchi.AI.UmbralesV2;
using Assets._ReusableScripts.CuchiCuchi.Estimulos;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.AI.Emociones.Handlers.FrameCalculos
{
	[Obsolete("hay una version mejor q funciona con deshielo", true)]
	public class FearPorCambioDeEmociones : CalculoDeEstimuloEnFrame<FearPorCambioDeEmociones.Configuracion>
	{
		[Serializable]
		public class Configuracion
		{
			public float modPorVisuales = 2f;

			public float modPorVerbales = 1.5f;

			public float modPorTactiles = 1f;

			public float modPorCoitales = 0.25f;

			public float modPorTagHit = 2f;

			public float aumentoPorEstimulacionGenerada = 2f;

			public float disminucionPorDesHieloMax = 0.1f;
		}

		private DesHielo m_DesHielo;

		private Fear m_fear;

		private ConsentCorrupted m_ConsentForzado;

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

		private Dictionary<ICalculadorDeEstimulo, ICalculoDeEstimulo> m_resultadosSegunCalculadores = new Dictionary<ICalculadorDeEstimulo, ICalculoDeEstimulo>();

		private List<(ICalculoDeEstimulo, float)> m_resultados = new List<(ICalculoDeEstimulo, float)>();

		private ICalculoDeEstimulo m_masFuerte;

		public override TipoDeEstimulo tipoDeEstimulo => TipoDeEstimulo.None;

		public override bool puedeSerUsadoPorAI => true;

		public bool estimuloExisteEnFrame => m_masFuerte != null;

		public ICalculoDeEstimulo calculoMasFuerteBase => m_masFuerte;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_DesHielo = this.GetComponentEnRoot<DesHielo>();
			m_fear = this.GetComponentEnRoot<Fear>();
			m_ConsentForzado = this.GetComponentEnRoot<ConsentCorrupted>();
			if (m_DesHielo == null)
			{
				throw new ArgumentNullException("m_DesHielo", "m_DesHielo null reference.");
			}
			if (m_ConsentForzado == null)
			{
				throw new ArgumentNullException("m_ConsentCorrupted", "m_ConsentCorrupted null reference.");
			}
			if (m_fear == null)
			{
				throw new ArgumentNullException("m_fear", "m_fear null reference.");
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
		}

		public static void LoadLista<T>(ref List<T> target, EmocionesFemeninas emocionesDeOwner, ref List<UnityEngine.Object> debug) where T : ICalculadorDeEstimulo
		{
			target = new List<T>();
			emocionesDeOwner.GetComponentsInChildren(includeInactive: false, target);
			target.RemoveAll((T c) => c.tipo != TipoDeCalculadorDeEstimulo.frame || (c.emo.reaccion != ReaccionHumana.dolor && c.emo.reaccion != ReaccionHumana.rabia));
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
			return emo is Fear;
		}

		protected override float GetNextCoolDown()
		{
			return 0f;
		}

		protected override void Updating(float deltaTime)
		{
		}

		protected override void DoUpdate(ref float generadoNoLimitado, ref float generadoLimitado, ref float cambiarValorDeEmocionDespuesDeTiempoMod, float deltaTime)
		{
			for (int i = 0; i < m_resultados.Count; i++)
			{
				(m_resultados[i].Item1 as IClearable)?.Clear();
			}
			m_resultados.Clear();
			m_masFuerte = null;
			float generadoNoLimitadoNested = 0f;
			float generadoLimitadoNested = 0f;
			ProcesarCalculadores<ICalculadorDeEstimuloCoital, ICalculoDeEstimuloCoitalHole, EstimuloPenetrante>(m_calculadoresCoitales, m_ConsentForzado, m_DesHielo, config, m_resultadosSegunCalculadores, m_fear, m_resultados, ref generadoNoLimitadoNested, ref generadoLimitadoNested);
			ProcesarCalculadores<ICalculadorDeEstimuloVisual, ICalculoDeEstimuloVisual, EstimuloVisual>(m_calculadoresVisuales, m_ConsentForzado, m_DesHielo, config, m_resultadosSegunCalculadores, m_fear, m_resultados, ref generadoNoLimitadoNested, ref generadoLimitadoNested);
			ProcesarCalculadores<ICalculadorDeEstimuloTactil, ICalculoDeEstimuloTactil, EstimuloTactil>(m_calculadoresTactiles, m_ConsentForzado, m_DesHielo, config, m_resultadosSegunCalculadores, m_fear, m_resultados, ref generadoNoLimitadoNested, ref generadoLimitadoNested);
			ProcesarCalculadores<ICalculadorDeEstimuloPorDesvestir, ICalculoDeEstimuloPorDesvestir, EstimuloPorDesvestir>(m_calculadoresDesvestir, m_ConsentForzado, m_DesHielo, config, m_resultadosSegunCalculadores, m_fear, m_resultados, ref generadoNoLimitadoNested, ref generadoLimitadoNested);
			if (m_fear.value.total >= 100f)
			{
				generadoLimitadoNested = 0f;
			}
			generadoNoLimitado = generadoNoLimitadoNested;
			generadoLimitado = generadoLimitadoNested;
			float num = 0f;
			ICalculoDeEstimulo calculoDeEstimulo = null;
			for (int j = 0; j < m_resultados.Count; j++)
			{
				(ICalculoDeEstimulo, float) tuple = m_resultados[j];
				float item = tuple.Item2;
				if (item > num)
				{
					calculoDeEstimulo = tuple.Item1;
					num = item;
				}
			}
			if (num > 0f && calculoDeEstimulo != null)
			{
				m_masFuerte = calculoDeEstimulo;
			}
		}

		public static void ProcesarCalculadores<T_Calculador, TCalculo, TEstimulo>(IReadOnlyList<T_Calculador> m_calculadores, ConsentCorrupted consentForzado, DesHielo desHielo, Configuracion config, Dictionary<ICalculadorDeEstimulo, ICalculoDeEstimulo> resultadosSegunCalculadores, Fear fear, List<(ICalculoDeEstimulo, float)> resultados, ref float generadoNoLimitadoNested, ref float generadoLimitadoNested) where T_Calculador : ICalculadorDeEstimulo<TCalculo> where TCalculo : ICalculoDeEstimulo, IClearable, ICalculoDeEstimuloConEstado, ICalculoDeEstimulo<TEstimulo> where TEstimulo : InteracionEstimulanteBasica
		{
			for (int i = 0; i < m_calculadores.Count; i++)
			{
				T_Calculador val = m_calculadores[i];
				if (!val.estimuloExisteEnFrame)
				{
					continue;
				}
				TCalculo calculoMasFuerte = val.calculoMasFuerte;
				UmbralBasico.Estado estado = calculoMasFuerte.EstadoMasFuerte();
				float valor = GetValor(consentForzado, desHielo, config, estado, calculoMasFuerte);
				if (!(valor <= 0f))
				{
					if (calculoMasFuerte.estimulo.tipoDeEstimulo == TipoDeEstimulo.None)
					{
						throw new NotSupportedException();
					}
					if (resultadosSegunCalculadores.TryGetValue(val, out var value))
					{
						(calculoMasFuerte as ICopiableA).CopiarA(value);
						UmbralBasico.Estado masFuerte = estado;
						masFuerte.SobreEscribirEstimulacionGeneradaEnFrame(valor, valor, 1f);
						(value as ICalculoDeEstimuloConEstado).SobreEscribirEstadoMasFuerte(masFuerte);
						value.emocion = fear;
						resultados.Add((value, valor));
					}
					float num = valor;
					generadoLimitadoNested += num;
					generadoNoLimitadoNested += num;
				}
			}
		}

		public static float GetValor(ConsentCorrupted consentForzado, DesHielo desHielo, Configuracion config, UmbralBasico.Estado estado, ICalculoDeInteracionEstimulante calculo)
		{
			if (calculo?.emocion == null)
			{
				return 0f;
			}
			float num = calculo.estimuloBasico.tipoDeEstimulo.GetTipoBasico() switch
			{
				TipoDeEstimuloBasico.visual => config.modPorVisuales, 
				TipoDeEstimuloBasico.verbal => config.modPorVerbales, 
				TipoDeEstimuloBasico.tactil => config.modPorTactiles, 
				TipoDeEstimuloBasico.coital => config.modPorCoitales, 
				_ => throw new ArgumentOutOfRangeException(calculo.estimuloBasico.tipoDeEstimulo.GetTipoBasico().ToString()), 
			};
			float num2 = (consentForzado.EsCorrupted(calculo) ? 0.1f : 1f);
			float num3 = ((calculo.tag == "golpe") ? config.modPorTagHit : 1f);
			(int, int, int, int) key;
			float num4 = Mathf.Lerp(1f, config.disminucionPorDesHieloMax, (desHielo.ObtenerValor(calculo, out key) / 100f).InPow(3f));
			return estado.estimulacionGeneradaEnFrame * config.aumentoPorEstimulacionGenerada * num * num3 * num2 * num4;
		}
	}
}
