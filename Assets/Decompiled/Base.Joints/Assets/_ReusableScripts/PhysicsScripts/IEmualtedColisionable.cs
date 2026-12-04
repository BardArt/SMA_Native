using System;

namespace Assets._ReusableScripts.PhysicsScripts
{
	public interface IEmualtedColisionable
	{
		event Action<IColisionEmuladaData> onContact;
	}
}
