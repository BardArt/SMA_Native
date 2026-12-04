using System;

namespace Assets._ReusableScripts.PhysicsScripts
{
	[Serializable]
	public class DriversDeJointModificable : MultipleModificable<ModificadorDeDriversDeJoint, ModificadorDeDriversDeJoint.Data>
	{
		public IFixableSuavisableJointAdmin owner { get; private set; }

		public DriversDeJointModificable(IFixableSuavisableJointAdmin owner)
		{
			if (owner == null)
			{
				throw new ArgumentNullException("admin", "admin null reference.");
			}
			this.owner = owner;
		}

		protected override ModificadorDeDriversDeJoint InstanciarModificador(int id)
		{
			return new ModificadorDeDriversDeJoint(owner, id);
		}
	}
}
