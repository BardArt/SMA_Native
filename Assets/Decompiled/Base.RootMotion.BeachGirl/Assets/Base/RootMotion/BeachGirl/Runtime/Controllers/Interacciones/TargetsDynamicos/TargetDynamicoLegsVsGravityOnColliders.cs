using UnityEngine;

namespace Assets.Base.RootMotion.BeachGirl.Runtime.Controllers.Interacciones.TargetsDynamicos
{
	public class TargetDynamicoLegsVsGravityOnColliders : TargetDynamicoLimbVsGravityOnColliders
	{
		public Transform toes;

		public Side side;

		protected override float GetExtraCastDistance(ICharacter para, float scala, Vector3 castOrigin, float castDistance, Vector3 castDirection)
		{
			float extraCastDistance = base.GetExtraCastDistance(para, scala, castOrigin, castDistance, castDirection);
			ICharacterHighHeelable componentInChildren = para.GetComponentInChildren<ICharacterHighHeelable>();
			if (componentInChildren == null)
			{
				return extraCastDistance;
			}
			castDirection = castDirection.normalized;
			Vector3 vector;
			Vector3 vector2;
			switch (side)
			{
			case Side.L:
				vector = componentInChildren.GetDownDirectionFromHeelsL();
				vector2 = componentInChildren.GetDownDirectionFromToesL();
				break;
			case Side.R:
				vector = componentInChildren.GetDownDirectionFromHeelsR();
				vector2 = componentInChildren.GetDownDirectionFromToesR();
				break;
			default:
				Debug.LogError("Side de target dinamico es incorrecto", this);
				return extraCastDistance;
			}
			Vector3 vector3 = Vector3.Project(toes.position - bone3.position, castDirection);
			Vector3 vector4 = Vector3.Project(vector2 * componentInChildren.currentRealToeWorldTotalHeight, castDirection);
			Vector3 vector5 = castDirection * castDistance + (vector3 + vector4);
			float num = vector3.magnitude + vector4.magnitude;
			_ = debugDraw;
			Vector3 vector6 = Vector3.Project(vector * componentInChildren.currentRealHeelWorldTotalHeight, castDirection);
			Vector3 vector7 = castDirection * castDistance + vector6;
			float magnitude = vector6.magnitude;
			_ = debugDraw;
			float num2 = ((!(vector5.sqrMagnitude > vector7.sqrMagnitude)) ? magnitude : num);
			return extraCastDistance + num2;
		}
	}
}
