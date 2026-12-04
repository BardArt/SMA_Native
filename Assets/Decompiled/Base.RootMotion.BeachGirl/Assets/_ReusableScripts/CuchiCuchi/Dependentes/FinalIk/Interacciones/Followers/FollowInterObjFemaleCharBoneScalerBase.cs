using System;
using Assets._ReusableScripts.Globales.Mapas;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.FinalIk.Interacciones.Followers
{
	public abstract class FollowInterObjFemaleCharBoneScalerBase : FollowInterObjFemaleCharBoneBase
	{
		[Header("Scaler Config")]
		[StringSelector(typeof(MapaSingletonDeFemaleBones), "fieldNamesEditor")]
		public string scalerBoneName;

		[ReadOnlyUI]
		[SerializeField]
		protected Transform m_scalerBoneTarget;

		[Range(0f, 1f)]
		public float transferenciaDeEscala = 1f;

		public Axis xScaleEs = Axis.x;

		public Axis yScaleEs = Axis.y;

		public Axis zScaleEs = Axis.z;

		protected override void StartUnityEvent()
		{
			LoadScalerTarget();
			base.StartUnityEvent();
		}

		private void LoadScalerTarget()
		{
			if (string.IsNullOrEmpty(scalerBoneName))
			{
				throw new NullReferenceException();
			}
			Animator componentEnRoot = this.GetComponentEnRoot<Animator>();
			if (componentEnRoot == null)
			{
				throw new ArgumentNullException("anim", "anim null reference.");
			}
			string aName = MapaSingleton<MapaSingletonDeFemaleBones>.instance.ObtenerNombreDeHueso(scalerBoneName);
			m_scalerBoneTarget = componentEnRoot.transform.FindDeepChild(aName, scalerBoneName);
			if (m_scalerBoneTarget == null)
			{
				throw new ArgumentNullException("m_scalerBoneTarget", "m_scalerBoneTarget null reference.");
			}
		}

		protected override bool Following()
		{
			if (base.Following())
			{
				return m_scalerBoneTarget != null;
			}
			return false;
		}

		protected override Matrix4x4 GetLocalToWorldMatrix()
		{
			Matrix4x4 identity = Matrix4x4.identity;
			Vector3 lossyScale = m_scalerBoneTarget.lossyScale;
			Vector3 vector = lossyScale;
			switch (xScaleEs)
			{
			case Axis.x:
				vector.x = lossyScale.x;
				break;
			case Axis.y:
				vector.x = lossyScale.y;
				break;
			case Axis.z:
				vector.x = lossyScale.z;
				break;
			default:
				throw new ArgumentOutOfRangeException(xScaleEs.ToString());
			}
			switch (yScaleEs)
			{
			case Axis.x:
				vector.y = lossyScale.x;
				break;
			case Axis.y:
				vector.y = lossyScale.y;
				break;
			case Axis.z:
				vector.y = lossyScale.z;
				break;
			default:
				throw new ArgumentOutOfRangeException(xScaleEs.ToString());
			}
			switch (zScaleEs)
			{
			case Axis.x:
				vector.z = lossyScale.x;
				break;
			case Axis.y:
				vector.z = lossyScale.y;
				break;
			case Axis.z:
				vector.z = lossyScale.z;
				break;
			default:
				throw new ArgumentOutOfRangeException(xScaleEs.ToString());
			}
			if (transferenciaDeEscala == 1f)
			{
				identity.SetTRS(m_boneTarget.position, m_boneTarget.rotation, vector);
			}
			else if (transferenciaDeEscala > 1f)
			{
				identity.SetTRS(m_boneTarget.position, m_boneTarget.rotation, vector * transferenciaDeEscala);
			}
			else
			{
				identity.SetTRS(m_boneTarget.position, m_boneTarget.rotation, Vector3.Lerp(m_boneTarget.lossyScale, vector, transferenciaDeEscala));
			}
			return identity;
		}
	}
}
