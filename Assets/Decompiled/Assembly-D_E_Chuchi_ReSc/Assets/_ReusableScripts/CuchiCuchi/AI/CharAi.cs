using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.AI
{
	public abstract class CharAi : CustomUpdatedMonobehaviourBase
	{
		private Dictionary<(ParteDelCuerpoHumano, TipoDeSemen, Side), int> m_currentPartesCubiertasDeSemen = new Dictionary<(ParteDelCuerpoHumano, TipoDeSemen, Side), int>();

		private List<(ParteDelCuerpoHumano, TipoDeSemen, Side, int)> m_registrosTemporalesSingle = new List<(ParteDelCuerpoHumano, TipoDeSemen, Side, int)>();

		private CoroutineCapsule m_updateCorutina;

		public abstract Vector3 ConvertirParteEnumEnWorldPosition(PartesHumanasParaAi parte);

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_updateCorutina = new CoroutineCapsule(UpdateRutina(), this, new CoroutineCapsuleConfig
			{
				autoRestart = true,
				autoStart = true
			});
		}

		private IEnumerator UpdateRutina()
		{
			WaitForSeconds w = new WaitForSeconds(5f.Random(0.2f));
			while (true)
			{
				yield return w;
				for (int i = 0; i < m_registrosTemporalesSingle.Count; i++)
				{
					(ParteDelCuerpoHumano, TipoDeSemen, Side, int) tuple = m_registrosTemporalesSingle[i];
					UnRegistrarSemenSobre(tuple.Item1, tuple.Item2, tuple.Item3, tuple.Item4);
				}
				m_registrosTemporalesSingle.Clear();
			}
		}

		public void RegistrarSemenSobreTemporal(ParteDelCuerpoHumano parte, TipoDeSemen tipo, Side side, int cantidadARegistrar = 1)
		{
			RegistrarSemenSobre(parte, tipo, side, cantidadARegistrar);
			m_registrosTemporalesSingle.Add((parte, tipo, side, cantidadARegistrar));
		}

		public void RegistrarSemenSobre(ParteDelCuerpoHumano parte, TipoDeSemen tipo, Side side, int cantidadARegistrar = 1)
		{
			if (cantidadARegistrar > 0)
			{
				(ParteDelCuerpoHumano, TipoDeSemen, Side) key = (parte, tipo, side);
				if (!m_currentPartesCubiertasDeSemen.TryGetValue(key, out var value))
				{
					value = 0;
					m_currentPartesCubiertasDeSemen.Add(key, value);
				}
				m_currentPartesCubiertasDeSemen[key] = Mathf.Clamp(value + cantidadARegistrar, 0, int.MaxValue);
			}
		}

		public void UnRegistrarSemenSobre(ParteDelCuerpoHumano parte, TipoDeSemen tipo, Side side, int cantidadAUnRegistrar = 1)
		{
			if (cantidadAUnRegistrar <= 0)
			{
				return;
			}
			(ParteDelCuerpoHumano, TipoDeSemen, Side) key = (parte, tipo, side);
			if (m_currentPartesCubiertasDeSemen.TryGetValue(key, out var value))
			{
				if (value < 0)
				{
					m_currentPartesCubiertasDeSemen[key] = 0;
				}
				else if (value != 0)
				{
					m_currentPartesCubiertasDeSemen[key] = Mathf.Clamp(value - cantidadAUnRegistrar, 0, int.MaxValue);
				}
			}
		}

		public bool SemenSobre(ParteDelCuerpoHumano parte, TipoDeSemen tipo, Side side)
		{
			(ParteDelCuerpoHumano, TipoDeSemen, Side) key = (parte, tipo, side);
			if (!m_currentPartesCubiertasDeSemen.TryGetValue(key, out var value))
			{
				return false;
			}
			return value > 0;
		}

		public int SemenSobreCantidad(ParteDelCuerpoHumano parte, TipoDeSemen tipo, Side side)
		{
			(ParteDelCuerpoHumano, TipoDeSemen, Side) key = (parte, tipo, side);
			if (!m_currentPartesCubiertasDeSemen.TryGetValue(key, out var value))
			{
				return 0;
			}
			if (value < 0)
			{
				return 0;
			}
			return value;
		}

		public bool SemenSobreAny(ParteDelCuerpoHumano parte, Side side)
		{
			IReadOnlyList<int> enumValoresInt = typeof(TipoDeSemen).GetEnumValoresInt();
			for (int i = 0; i < enumValoresInt.Count; i++)
			{
				if (SemenSobre(parte, (TipoDeSemen)enumValoresInt[i], side))
				{
					return true;
				}
			}
			return false;
		}

		public int SemenSobreCantidadAny(ParteDelCuerpoHumano parte, Side side)
		{
			IReadOnlyList<int> enumValoresInt = typeof(TipoDeSemen).GetEnumValoresInt();
			int num = 0;
			for (int i = 0; i < enumValoresInt.Count; i++)
			{
				num += SemenSobreCantidad(parte, (TipoDeSemen)enumValoresInt[i], side);
			}
			if (num < 0)
			{
				return 0;
			}
			return num;
		}
	}
}
