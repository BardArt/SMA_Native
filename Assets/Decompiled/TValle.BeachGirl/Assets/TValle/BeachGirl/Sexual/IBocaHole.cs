using Assets.Base.Joints;
using UnityEngine;

namespace Assets.TValle.BeachGirl.Sexual
{
	public interface IBocaHole : IFemaleHole, IHole, IPenetrable, IComponentStartable, IPhysicsHole
	{
		TipoDeOralSex currentOralSexTipo { get; }

		Rigidbody rootParaNoPenetracionSuckJoints { get; }
	}
}
