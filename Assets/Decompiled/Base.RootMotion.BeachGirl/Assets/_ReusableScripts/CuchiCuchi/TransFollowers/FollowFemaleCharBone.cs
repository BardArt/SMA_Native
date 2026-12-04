using System;
using Assets._ReusableScripts.Globales.Mapas;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.TransFollowers
{
	public class FollowFemaleCharBone : IKMatrixFollower
	{
		[StringSelector(typeof(MapaSingletonDeFemaleBones), "fieldNamesEditor")]
		public string boneName;

		[ReadOnlyUI]
		[SerializeField]
		private Transform m_boneTarget;

		public Transform boneTarget => m_boneTarget;

		protected sealed override void StartUnityEvent()
		{
			LoadTarget();
			base.StartUnityEvent();
		}

		public sealed override void ActualizarEventos()
		{
			LoadTarget();
			base.ActualizarEventos();
		}

		private void LoadTarget()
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

		protected sealed override bool Following()
		{
			return m_boneTarget;
		}

		protected sealed override Matrix4x4 GetLocalToWorldMatrix()
		{
			return m_boneTarget.localToWorldMatrix;
		}

		protected sealed override void FollowingValidarMatrix(ref Matrix4x4 matrix)
		{
		}

		protected sealed override void Followed()
		{
		}
	}
}
