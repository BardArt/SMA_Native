using System;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Controllers.Interacciones.Utilidades
{
	[RequireComponent(typeof(Interaccion))]
	public sealed class TransferirAnimatorBoneScalaToPivot : TransferirScalaToPivot
	{
		public HumanBodyBones bone;

		protected override Transform ObtenerTarget(Interaccion obj)
		{
			return (obj.GetComponentInParent<ICharacter>() ?? throw new ArgumentNullException("character", "character null reference.")).bodyAnimator.GetBoneTransform(bone);
		}
	}
}
