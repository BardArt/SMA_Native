using System;
using Assets._ReusableScripts.CuchiCuchi.TransFollowers;
using Assets._ReusableScripts.Globales.Mapas;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.FinalIk.Interacciones.Followers
{
	public abstract class FollowInterObjFemaleCharBoneBase : InterObjIKPassMatrixFollower
	{
		[Header("Female Bones Config")]
		[StringSelector(typeof(MapaSingletonDeFemaleBones), "fieldNamesEditor")]
		public string boneName;

		[ReadOnlyUI]
		[SerializeField]
		protected Transform m_boneTarget;

		protected override void StartUnityEvent()
		{
			LoadTarget();
			base.StartUnityEvent();
		}

		protected override void ResetUnityEvent()
		{
			base.ResetUnityEvent();
			pass = Pass.ultimo;
			postPhysicsIKWeight = 0.75f;
		}

		protected override void LoadTarget()
		{
			if (string.IsNullOrEmpty(boneName))
			{
				throw new NullReferenceException();
			}
			Animator componentEnRoot = this.GetComponentEnRoot<Animator>();
			if (componentEnRoot == null)
			{
				throw new ArgumentNullException("anim", "anim null reference.");
			}
			string aName = MapaSingleton<MapaSingletonDeFemaleBones>.instance.ObtenerNombreDeHueso(boneName);
			m_boneTarget = componentEnRoot.transform.FindDeepChild(aName);
			if (m_boneTarget == null)
			{
				m_boneTarget = componentEnRoot.transform.FindDeepChild(boneName);
			}
			if (m_boneTarget == null)
			{
				throw new ArgumentNullException("m_boneTarget", "m_boneTarget null reference.");
			}
		}

		protected override bool Following()
		{
			return m_boneTarget != null;
		}

		protected override Matrix4x4 GetLocalToWorldMatrix()
		{
			return m_boneTarget.localToWorldMatrix;
		}

		protected override void FollowingValidarMatrix(ref Matrix4x4 matrix)
		{
		}

		protected override void Followed()
		{
		}
	}
}
