using RootMotion.Dynamics;
using UnityEngine;

namespace Assets
{
	public static class MuscleUtilities
	{
		public static ConfigurableJoint GenerateFollowerJoint(this Muscle muscle, Transform jointParent)
		{
			Transform transform = muscle.rigidbody.transform;
			Transform target = muscle.target;
			Vector3 position = transform.position;
			Quaternion rotation = transform.rotation;
			Transform transform2 = jointParent.CreateChild(muscle.name);
			transform2.SetPositionAndRotation(target.position, target.rotation);
			Rigidbody rigidbody = transform2.gameObject.AddComponent<Rigidbody>();
			rigidbody.isKinematic = true;
			transform.SetPositionAndRotation(target.position, target.rotation);
			ConfigurableJoint configurableJoint = rigidbody.gameObject.AddComponent<ConfigurableJoint>();
			configurableJoint.autoConfigureConnectedAnchor = false;
			Vector3 anchor = (configurableJoint.connectedAnchor = Vector3.zero);
			configurableJoint.anchor = anchor;
			configurableJoint.projectionMode = JointProjectionMode.PositionAndRotation;
			configurableJoint.xMotion = ConfigurableJointMotion.Free;
			configurableJoint.yMotion = ConfigurableJointMotion.Free;
			configurableJoint.zMotion = ConfigurableJointMotion.Free;
			configurableJoint.angularXMotion = ConfigurableJointMotion.Free;
			configurableJoint.angularYMotion = ConfigurableJointMotion.Free;
			configurableJoint.angularZMotion = ConfigurableJointMotion.Free;
			configurableJoint.connectedBody = muscle.rigidbody;
			transform.SetPositionAndRotation(position, rotation);
			return configurableJoint;
		}

		public static void UpdateDrivers(this ConfigurableJoint joint, bool usarDamp, Muscle muscle, float currentValue, float deltaTime, bool lockIfMax, ref float currentForceVelocity, float targetJointForce, float maxJointForce, float timeMod = 1f)
		{
			float num = maxJointForce * muscle.rigidbody.mass;
			float target = targetJointForce * muscle.rigidbody.mass;
			JointDrive jointDrive = default(JointDrive);
			float num2 = (jointDrive.positionSpring = ((!usarDamp) ? Mathf.MoveTowards(currentValue, target, deltaTime * 0.25f * num * (1f / timeMod)) : Mathf.SmoothDamp(currentValue, target, ref currentForceVelocity, 3f * timeMod, float.MaxValue, deltaTime)));
			jointDrive.positionDamper = num2 * 0.002f;
			jointDrive.maximumForce = 3.402823E+38f;
			joint.xDrive = jointDrive;
			joint.yDrive = jointDrive;
			joint.zDrive = jointDrive;
			if (lockIfMax && num.AlmostEqualV2(num2, num * 0.01f))
			{
				joint.xMotion = ConfigurableJointMotion.Locked;
				joint.yMotion = ConfigurableJointMotion.Locked;
				joint.zMotion = ConfigurableJointMotion.Locked;
			}
			else
			{
				joint.xMotion = ConfigurableJointMotion.Free;
				joint.yMotion = ConfigurableJointMotion.Free;
				joint.zMotion = ConfigurableJointMotion.Free;
			}
		}

		public static void UpdateAngularDrivers(this ConfigurableJoint joint, bool usarDamp, Muscle muscle, float currentValue, float deltaTime, bool lockIfMax, ref float currentAngularForceVelocity, float targetJointAngularForce, float maxJointAngularForce, float timeMod = 1f)
		{
			float num = maxJointAngularForce * muscle.rigidbody.mass;
			float target = targetJointAngularForce * muscle.rigidbody.mass;
			JointDrive jointDrive = default(JointDrive);
			float num2 = (jointDrive.positionSpring = ((!usarDamp) ? Mathf.MoveTowards(currentValue, target, deltaTime * 0.25f * num * (1f / timeMod)) : Mathf.SmoothDamp(currentValue, target, ref currentAngularForceVelocity, 3f * timeMod, float.MaxValue, deltaTime)));
			jointDrive.positionDamper = num2 * 0.002f;
			jointDrive.maximumForce = 3.402823E+38f;
			joint.angularXDrive = jointDrive;
			joint.angularYZDrive = jointDrive;
			if (lockIfMax && num.AlmostEqualV2(num2, num * 0.01f))
			{
				joint.angularXMotion = ConfigurableJointMotion.Locked;
				joint.angularYMotion = ConfigurableJointMotion.Locked;
				joint.angularZMotion = ConfigurableJointMotion.Locked;
			}
			else
			{
				joint.angularXMotion = ConfigurableJointMotion.Free;
				joint.angularYMotion = ConfigurableJointMotion.Free;
				joint.angularZMotion = ConfigurableJointMotion.Free;
			}
		}
	}
}
