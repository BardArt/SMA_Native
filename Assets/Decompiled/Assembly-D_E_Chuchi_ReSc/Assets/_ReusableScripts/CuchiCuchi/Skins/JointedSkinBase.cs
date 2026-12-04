using System;
using Assets._ReusableScripts.CuchiCuchi.PhysicsAndBonesScripts;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Skins
{
	public abstract class JointedSkinBase : ConvexDynamicSkin, IJoinedHitSkin
	{
		public abstract RecalculableJointBase recalculableJoint { get; }

		public void Suavizar(float springVal, float damperVal, bool silence, UnityEngine.Object modificadorOrigen)
		{
			if (!recalculableJoint.isStared)
			{
				throw new NotSupportedException("Joint no ha comenzado");
			}
			recalculableJoint.suavizaciones.suavisable.ObtenerModificadorNotNull(modificadorOrigen).SetAllTo(springVal, damperVal, silence);
		}

		public void DejarDeSuavizar(UnityEngine.Object modificadorOrigen)
		{
			if (!recalculableJoint.isStared)
			{
				throw new NotSupportedException("Joint no ha comenzado");
			}
			recalculableJoint.suavizaciones.suavisable.RemoverModificador(modificadorOrigen);
		}

		public void Distanciar(float pezonDistanceMod, bool silence, UnityEngine.Object modificadorOrigen)
		{
			if (!recalculableJoint.isStared)
			{
				throw new NotSupportedException("Joint no ha comenzado");
			}
			recalculableJoint.estiraciones.estirable.ObtenerModificadorNotNull(modificadorOrigen).SetZTargetPositionTo(pezonDistanceMod, silence);
		}

		public void DejarDeDistanciar(UnityEngine.Object modificadorOrigen)
		{
			if (!recalculableJoint.isStared)
			{
				throw new NotSupportedException("Joint no ha comenzado");
			}
			recalculableJoint.estiraciones.estirable.RemoverModificador(modificadorOrigen);
		}
	}
}
