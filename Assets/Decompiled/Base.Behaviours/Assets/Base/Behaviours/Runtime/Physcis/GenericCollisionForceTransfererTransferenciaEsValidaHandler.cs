using UnityEngine;

namespace Assets.Base.Behaviours.Runtime.Physcis
{
	public delegate bool GenericCollisionForceTransfererTransferenciaEsValidaHandler(Rigidbody target, Rigidbody sourceRigidbody, Collider sourceCollider, Collision collision, GenericCollisionForceTransferer sender);
}
