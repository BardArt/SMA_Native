using UnityEngine;

public interface IStepVelocitySaver
{
	string name { get; }

	bool enabled { get; set; }

	bool usaRigidBody { get; }

	Rigidbody rigid { get; }

	Transform transform { get; }

	Vector3 physicsMetrosPorSegundo { get; }

	IMassModifier massModifier { get; }
}
