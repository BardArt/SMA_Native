using System;

namespace Assets._ReusableScripts.PhysicsScripts
{
	public interface IColisionableContraColliders : ICollisionable
	{
		event Action<ColisionBasicaV2> collisionEnterBase;

		event Action<ColisionBasicaV2> collisionStayBase;

		event Action<ColisionBasicaV2> collisionExitBase;
	}
	public interface IColisionableContraColliders<TColision> where TColision : ColisionBasicaV2
	{
		event Action<TColision> collisionEnter;

		event Action<TColision> collisionStay;

		event Action<TColision> collisionExit;
	}
}
