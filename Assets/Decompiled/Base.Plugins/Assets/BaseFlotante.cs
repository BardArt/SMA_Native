using System;
using UnityEngine;

namespace Assets
{
	[Serializable]
	public abstract class BaseFlotante
	{
		public bool silenciarAlertaDeRangos;

		[SerializeField]
		protected ModificableDeFloat m_modificable = new ModificableDeFloat(1f);

		[SerializeField]
		protected ModificableDeFloat m_promediable = new ModificableDeFloat(0f);

		[SerializeField]
		protected ModificableDeFloat m_adicionable = new ModificableDeFloat(0f);

		[SerializeField]
		protected ModificableDeFloat m_minValorable = new ModificableDeFloat(float.MinValue);

		[SerializeField]
		protected ModificableDeFloat m_maxValorable = new ModificableDeFloat(float.MaxValue);

		public ModificableDeFloat adicionable => m_adicionable;

		public ModificableDeFloat promediable => m_promediable;

		public ModificableDeFloat modificable => m_modificable;

		public ModificableDeFloat minValorable => m_minValorable;

		public ModificableDeFloat maxValorable => m_maxValorable;

		protected abstract ClampRange Range { get; }

		protected virtual float Clamp(float valor)
		{
			float num = Mathf.Clamp(valor, Range.minValue, Range.maxValue);
			if (!silenciarAlertaDeRangos && !Mathf.Approximately(num, valor))
			{
				Debug.LogWarning("valor: " + valor + " fuera de rango: " + Range.minValue + " -> " + Range.maxValue);
			}
			return num;
		}

		public ModificadorDeFloat ObtenerPromediadorNotNull(UnityEngine.Object obj)
		{
			return m_promediable.ObtenerModificadorNotNull(obj);
		}

		public ModificadorDeFloat ObtenerModificadorNotNull(UnityEngine.Object obj)
		{
			return m_modificable.ObtenerModificadorNotNull(obj);
		}

		public ModificadorDeFloat ObtenerMinValorableNotNull(UnityEngine.Object obj)
		{
			return m_minValorable.ObtenerModificadorNotNull(obj);
		}

		public ModificadorDeFloat ObtenerMaxValorableNotNull(UnityEngine.Object obj)
		{
			return m_maxValorable.ObtenerModificadorNotNull(obj);
		}

		public abstract void InitBaseTodas(float val);

		public abstract float PromedioDeTodosLosLastValores();

		public abstract float MayorDeTodosLosLastValores();
	}
}
