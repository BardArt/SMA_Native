using System;
using RootMotion.FinalIK;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.FinalIk
{
	public class TValleOffsetPose : MonoBehaviour
	{
		[Serializable]
		public class EffectorLink
		{
			public FullBodyBipedEffector effector;

			public Vector3 offset;

			public Vector3 pin;

			public Vector3 pinWeight;

			public void Apply(IKSolverFullBodyBiped solver, float weight, Quaternion rotation, ICharacter character)
			{
				solver.GetEffector(effector).positionOffset += rotation * (offset * character.escala) * weight;
				Vector3 vector = solver.GetRoot().position + rotation * (pin * character.escala) - solver.GetEffector(effector).bone.position;
				Vector3 vector2 = pinWeight * Mathf.Abs(weight);
				solver.GetEffector(effector).positionOffset = new Vector3(Mathf.Lerp(solver.GetEffector(effector).positionOffset.x, vector.x, vector2.x), Mathf.Lerp(solver.GetEffector(effector).positionOffset.y, vector.y, vector2.y), Mathf.Lerp(solver.GetEffector(effector).positionOffset.z, vector.z, vector2.z));
			}

			public void Visualize(IKSolverFullBodyBiped solver, Quaternion rotation, ICharacter character)
			{
				Vector3 position = solver.GetEffector(effector).position;
				Vector3 vector = rotation * (offset * character.escala);
				Vector3 vector2 = solver.GetRoot().position + rotation * (pin * character.escala) - solver.GetEffector(effector).bone.position;
				Vector3 vector3 = pinWeight;
				vector = new Vector3(Mathf.Lerp(vector.x, vector2.x, vector3.x), Mathf.Lerp(vector.y, vector2.y, vector3.y), Mathf.Lerp(vector.z, vector2.z, vector3.z));
				Gizmos.color = effector switch
				{
					FullBodyBipedEffector.Body => Color.yellow, 
					FullBodyBipedEffector.LeftShoulder => Color.black, 
					FullBodyBipedEffector.RightShoulder => Color.green, 
					FullBodyBipedEffector.LeftThigh => Color.magenta, 
					FullBodyBipedEffector.RightThigh => Color.cyan, 
					FullBodyBipedEffector.LeftHand => Color.red, 
					FullBodyBipedEffector.RightHand => Color.blue, 
					FullBodyBipedEffector.LeftFoot => Color.green, 
					FullBodyBipedEffector.RightFoot => Color.black, 
					_ => throw new ArgumentOutOfRangeException(effector.ToString()), 
				};
				Gizmos.DrawSphere(position, 0.01f);
				Gizmos.DrawSphere(position + vector, 0.01f);
				Gizmos.DrawLine(position, position + vector);
			}
		}

		private ICharacter m_character;

		public EffectorLink[] effectorLinks = new EffectorLink[0];

		private void Start()
		{
			m_character = this.GetComponentEnRoot<ICharacter>();
			if (m_character == null)
			{
				throw new ArgumentNullException("m_character", "m_character null reference.");
			}
		}

		public void Apply(IKSolverFullBodyBiped solver, float weight)
		{
			for (int i = 0; i < effectorLinks.Length; i++)
			{
				effectorLinks[i].Apply(solver, weight, solver.GetRoot().rotation, m_character);
			}
		}

		public void Apply(IKSolverFullBodyBiped solver, float weight, Quaternion rotation)
		{
			for (int i = 0; i < effectorLinks.Length; i++)
			{
				effectorLinks[i].Apply(solver, weight, rotation, m_character);
			}
		}
	}
}
