using System;

namespace Assets
{
	[Serializable]
	public class ModificadorDeFloat : ModificadorDeFloatBase, ISingleOwnerValuable<ModificadorDeFloatBase.Data>, IValuable<ModificadorDeFloatBase.Data>
	{
		private IModificable m_owner;

		public IModificable owner => m_owner;

		IModificable ISingleOwnerValuable<Data>.owner => owner;

		public ModificadorDeFloat(int id, float defaultValue, IModificable ow)
			: base(id, defaultValue)
		{
			if (ow == null)
			{
				throw new ArgumentNullException("owner", "owner null reference.");
			}
			m_owner = ow;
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

		public bool TryLoadToOwner()
		{
			if (owner == null)
			{
				return false;
			}
			return owner.TryLoadModificador(this);
		}
	}
}
