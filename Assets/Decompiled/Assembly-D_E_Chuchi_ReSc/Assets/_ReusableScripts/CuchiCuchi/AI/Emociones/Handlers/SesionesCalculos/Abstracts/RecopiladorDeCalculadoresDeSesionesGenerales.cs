using System;
using System.Collections.Generic;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.AI.Emociones.Handlers.SesionesCalculos.Abstracts
{
	[Obsolete("NO RECUERDO PARA Q SON", true)]
	public abstract class RecopiladorDeCalculadoresDeSesionesGenerales<T_TipoDeEstimuloEnumerable> : CustomUpdatedMonobehaviourBase where T_TipoDeEstimuloEnumerable : struct
	{
		private Dictionary<int, ICalculadorDeSessionDeTipo<T_TipoDeEstimuloEnumerable>> dicc = new Dictionary<int, ICalculadorDeSessionDeTipo<T_TipoDeEstimuloEnumerable>>();

		[ReadOnlyUI]
		[SerializeField]
		private List<UnityEngine.Object> m_debug = new List<UnityEngine.Object>();

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			ICalculadorDeSessionDeTipo<T_TipoDeEstimuloEnumerable>[] componentsInChildren = GetComponentsInChildren<ICalculadorDeSessionDeTipo<T_TipoDeEstimuloEnumerable>>(includeInactive: false);
			foreach (ICalculadorDeSessionDeTipo<T_TipoDeEstimuloEnumerable> calculadorDeSessionDeTipo in componentsInChildren)
			{
				if (calculadorDeSessionDeTipo.tipo != TipoDeCalculadorDeEstimulo.sesionGeneral)
				{
					continue;
				}
				int key = Parce(calculadorDeSessionDeTipo.tipoDeEstimuloEnumerable);
				if (dicc.ContainsKey(key))
				{
					Debug.LogError("no se puede agregar session: " + calculadorDeSessionDeTipo.name + " a recompilador. ya esxiste session general de: " + calculadorDeSessionDeTipo.tipoDeEstimuloEnumerable, this);
					continue;
				}
				dicc.Add(key, calculadorDeSessionDeTipo);
				if (Application.isEditor)
				{
					m_debug.Add(calculadorDeSessionDeTipo as UnityEngine.Object);
				}
			}
		}

		public bool Contiene(T_TipoDeEstimuloEnumerable enumerable)
		{
			int key = Parce(enumerable);
			return dicc.ContainsKey(key);
		}

		public bool EstaSession(T_TipoDeEstimuloEnumerable enumerable)
		{
			int key = Parce(enumerable);
			if (!dicc.TryGetValue(key, out var value))
			{
				return false;
			}
			return value.enSession;
		}

		protected abstract int Parce(T_TipoDeEstimuloEnumerable enumerable);

		protected abstract T_TipoDeEstimuloEnumerable Parce(int valor);
	}
}
