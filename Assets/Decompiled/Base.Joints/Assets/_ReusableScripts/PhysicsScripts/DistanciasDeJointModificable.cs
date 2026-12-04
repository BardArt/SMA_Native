using System;

namespace Assets._ReusableScripts.PhysicsScripts
{
	[Serializable]
	public class DistanciasDeJointModificable : MultipleModificable<ModificadorDeDistanciasDeJoint, ModificadorDeDistanciasDeJoint.Data>
	{
		public IFixableEstirableJointAdmin owner { get; private set; }

		public DistanciasDeJointModificable(IFixableEstirableJointAdmin owner)
		{
			if (owner == null)
			{
				throw new ArgumentNullException("owner", "owner null reference.");
			}
			this.owner = owner;
		}

		protected override ModificadorDeDistanciasDeJoint InstanciarModificador(int id)
		{
			return new ModificadorDeDistanciasDeJoint(owner, id);
		}
	}
}
