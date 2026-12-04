using System;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.PhysicsAndBonesScripts.Scriptables
{
	[Obsolete]
	[CreateAssetMenu(fileName = "PhysicBoneInvertJointConfig", menuName = "Physic Bone Invert Joint Config")]
	public class PhysicBoneInvertJointConfig : ScriptableObject
	{
		[Tooltip("rotacion en local x axis desde joint, al aumentar la masa no es necesario cambiar este valor")]
		public float jiggleVertical;

		[Tooltip("rotacion en local yz axis desde joint, al aumentar la masa no es necesario cambiar este valor")]
		public float jiggleHorizontalAndRoll;
	}
}
