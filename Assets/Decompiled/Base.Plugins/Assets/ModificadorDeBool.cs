using System;
using UnityEngine;

namespace Assets
{
	[Serializable]
	public class ModificadorDeBool : ISingleOwnerValuable<ModificadorDeBool.Data>, IValuable<ModificadorDeBool.Data>
	{
		[Serializable]
		public struct Data : IValorModificable<Data>
		{
			public bool valor;

			public void Adicionar(ref Data other)
			{
				valor = valor || other.valor;
			}

			public void DividorPor(float dividendo)
			{
				throw new NotSupportedException();
			}

			public void DividorPor(ref Data dividendo)
			{
				throw new NotImplementedException();
			}

			public void Max(ref Data other)
			{
				valor = valor || other.valor;
			}

			public void Min(ref Data other)
			{
				valor = valor && other.valor;
			}

			public void MaxAbs(ref Data other)
			{
				throw new NotSupportedException();
			}

			public void Modificar(ref Data other)
			{
				valor = valor || other.valor;
			}
		}

		private IModificable m_owner;

		[SerializeField]
		[ReadOnlyUI]
		private int m_id;

		public Data valor;

		public IModificable owner => m_owner;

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

		IModificable ISingleOwnerValuable<Data>.owner => owner;

		void IValuable<Data>.EditorOverrideKey(int overridingKey)
		{
			if (!Application.isEditor)
			{
				throw new NotSupportedException();
			}
			m_id = overridingKey;
		}

		public ModificadorDeBool(int id, bool defaultValue, IModificable ow)
		{
			if (ow == null)
			{
				throw new ArgumentNullException("owner", "owner null reference.");
			}
			m_id = id;
			m_owner = ow;
			valor = new Data
			{
				valor = defaultValue
			};
		}

		public bool Removido()
		{
			if (owner == null)
			{
				return true;
			}
			return owner.Contiene(this);
		}

		public bool TryRemoverDeOwner(bool limpiarOwner = true)
		{
			if (owner == null)
			{
				return true;
			}
			if (owner.TryRemoverModificador(this))
			{
				if (limpiarOwner)
				{
					m_owner = null;
				}
				return true;
			}
			return false;
		}
	}
}
