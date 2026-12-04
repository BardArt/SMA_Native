using System;
using UnityEngine;

namespace Assets
{
	public abstract class ModificadorDeFloatBase : IValuable<ModificadorDeFloatBase.Data>
	{
		[Serializable]
		public struct Data : IValorModificable<Data>
		{
			public float valor;

			public void Adicionar(ref Data other)
			{
				valor += other.valor;
			}

			public void DividorPor(float dividendo)
			{
				valor /= dividendo;
			}

			public void DividorPor(ref Data dividendo)
			{
				valor /= dividendo.valor;
			}

			public void Max(ref Data other)
			{
				valor = Mathf.Max(valor, other.valor);
			}

			public void Min(ref Data other)
			{
				valor = Mathf.Min(valor, other.valor);
			}

			public void MaxAbs(ref Data other)
			{
				if (Mathf.Abs(valor) < Mathf.Abs(other.valor))
				{
					valor = other.valor;
				}
			}

			public void Modificar(ref Data other)
			{
				valor *= other.valor;
			}
		}

		[ReadOnlyUI]
		[SerializeField]
		private int m_id;

		public Data valor;

		public int id => m_id;

		Data IValuable<Data>.valor
		{
			get
			{
				return valor;
			}
			set
			{
				valor = value;
			}
		}

		void IValuable<Data>.EditorOverrideKey(int overridingKey)
		{
			if (!Application.isEditor)
			{
				throw new NotSupportedException();
			}
			m_id = overridingKey;
		}

		public ModificadorDeFloatBase(int id, float defaultValue)
		{
			m_id = id;
			valor = new Data
			{
				valor = defaultValue
			};
		}
	}
}
