using System;
using Assets.TValle.BeachGirl.Runtime.IK;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.FinalIk.HandPoses;
using UnityEngine;

namespace Assets.FinalIk
{
	public class FinalIKUtils
	{
		[Serializable]
		[Obsolete]
		public class ProyectOnUp
		{
			public bool activar = true;

			[Range(0f, 1f)]
			public float maxModAdelante = 0.15f;

			[Range(0f, 1f)]
			public float maxModAtras = 0.9f;

			public float power = 1.5f;
		}

		[Obsolete]
		public static Vector3 ObtenerPosicionDeTarget(ref Vector3 lastTarget, ref float weight, LookAtIKTargets targets, BoneState headState, BoneState lastSpineState, LookAtTargetWieghtParCollection.EvaluadorDeRango evaluadorEnRango, float minDistanceTarget, bool debugDraw, out float velMod)
		{
			Vector3 vector = headState.position + headState.forward;
			bool flag = LookAtTargetWieghtParCollection.CalcularCurrentTargetConPrioridad(targets.primariosCollection, targets.segundariosCollection, evaluadorEnRango, lastSpineState.forward, headState.position, out var resultado, out var wSuma, out velMod, minDistanceTarget);
			if (wSuma < weight)
			{
				weight = Mathf.MoveTowards(weight, wSuma, Time.deltaTime * 5f * Mathf.Max(0.1f, weight.OutPow(2f)));
			}
			else
			{
				weight = Mathf.MoveTowards(weight, wSuma, Time.deltaTime * 5f);
			}
			flag = flag && weight > 0f;
			if (!flag)
			{
				if (weight <= 0f)
				{
					return vector;
				}
				resultado = lastTarget;
			}
			Vector3 vector2 = CalculeCurrentTargetPosition(headState.position, vector, resultado, weight, debugDraw);
			if (flag)
			{
				lastTarget = vector2;
			}
			return vector2;
		}

		[Obsolete]
		public static Vector3 AlteradorDeDireccionATarget(Vector3 posicionDeTarget, BoneState headEstado, BoneState lastSpineEstado, LookAtEstadisticas estadisticasHaciaTarget, ProyectOnUp proyectOnUp, bool debugDraw)
		{
			Vector3 vector = posicionDeTarget - headEstado.position;
			if (!proyectOnUp.activar)
			{
				return vector;
			}
			Vector3 up = lastSpineEstado.up;
			float num = Vector3.Angle(vector, up);
			if (num > 90f)
			{
				num = Vector3.Angle(vector, -up);
			}
			if (num > 90f)
			{
				throw new NotSupportedException();
			}
			num = 90f - num;
			if (num < 0f)
			{
				num = 0f;
			}
			float x = Mathf.InverseLerp(0f, 90f, num);
			x = x.InPow(proyectOnUp.power);
			float b = Mathf.Lerp(proyectOnUp.maxModAdelante, proyectOnUp.maxModAtras, estadisticasHaciaTarget.haciaAtrasModAprox);
			x = Mathf.Lerp(0f, b, x);
			Vector3 b2 = Math3d.ProjectPointOnPlane(up, headEstado.position, posicionDeTarget);
			return Vector3.Slerp(posicionDeTarget, b2, x) - headEstado.position;
		}

		public static float ResolverLookAtIKWeight(float weightActual, float weightDeseado, float weightCambioVelocidad, Vector3 targetGlobalActual, Vector3 posicionGlobalOrigen, Vector3 origenForwardGlobal, float anguloNecesarioParaResolver = 5f)
		{
			if (weightActual != weightDeseado)
			{
				if (!ExtendedMonoBehaviour.AlmostEqual(weightDeseado, 0f))
				{
					return Mathf.MoveTowards(weightActual, weightDeseado, weightCambioVelocidad * Time.deltaTime);
				}
				Vector3 to = targetGlobalActual - posicionGlobalOrigen;
				float num = Vector3.Angle(origenForwardGlobal, to);
				if (ExtendedMonoBehaviour.AlmostEqual(num, 0f, anguloNecesarioParaResolver))
				{
					float num2 = Mathf.Clamp01(num / anguloNecesarioParaResolver);
					return Mathf.MoveTowards(weightActual, weightDeseado, weightCambioVelocidad * Time.deltaTime * num2);
				}
			}
			return weightActual;
		}

		public static Vector3 CalculeCurrentTargetDirection(Quaternion rotacionGlobalOrigen, Vector3 targetGlobalDirection, float weight)
		{
			return Vector3.Slerp(targetGlobalDirection, rotacionGlobalOrigen * Vector3.forward, weight.OutPow(2.2f));
		}

		public static Vector3 CalculeCurrentTargetPosition(Vector3 posicionGlobalOrigen, Vector3 targetPorDefecto, Vector3 targetGlobalDeseado, float wieight, bool debug = false)
		{
			Vector3 vector = targetPorDefecto - posicionGlobalOrigen;
			Vector3 vector2 = targetGlobalDeseado - posicionGlobalOrigen;
			Vector3 normalized = Vector3.Cross(vector, vector2).normalized;
			Vector3 vector3 = Vector3.Slerp(vector, vector2, wieight.OutPow(2.2f));
			vector3 = Math3d.ProjectVectorOnPlane(normalized, vector3);
			return posicionGlobalOrigen + vector3;
		}

		public static Vector3 CalculeDirection(Vector3 posicionGlobalOrigen, Vector3 targetGlobalActual, Vector3 targetGlobalDeseado)
		{
			_ = targetGlobalActual - posicionGlobalOrigen;
			Vector3 vector = targetGlobalDeseado - posicionGlobalOrigen;
			return posicionGlobalOrigen + vector;
		}

		[Obsolete("")]
		public static Vector3 RotateTowardsV2(Vector3 posicionGlobalOrigen, Vector3 originalUp, Vector3 targetGlobalActual, Vector3 targetGlobalDeseado, float velocidadDeGiro, bool suavizarAlosExtremos, out float anguloFaltante, bool debug = false, float suavizarAlosExtremosAngulo = 45f)
		{
			Vector3 vector = targetGlobalActual - posicionGlobalOrigen;
			Vector3 vector2 = targetGlobalDeseado - posicionGlobalOrigen;
			anguloFaltante = Vector3.Angle(vector, vector2);
			float num = ((!suavizarAlosExtremos) ? 1f : Mathf.Clamp01(anguloFaltante / suavizarAlosExtremosAngulo).InPow(1.1f));
			Vector3 vector3 = Vector3.RotateTowards(vector, vector2, velocidadDeGiro * (MathF.PI / 180f) * num * Time.deltaTime, 3f * Time.deltaTime);
			float num2 = Mathf.InverseLerp(suavizarAlosExtremosAngulo, 90f, anguloFaltante);
			if (num2 > 0f)
			{
				Vector3 copiMag = vector3;
				Vector3 vector4 = vector3;
				vector4 = Math3d.ProjectVectorOnPlane(originalUp, vector4);
				vector4 = Vector3.Lerp(vector3.normalized, vector4.normalized, num2);
				vector4 = vector4.SetMagnitud(copiMag);
				float num3 = Mathf.Clamp01(Vector3.Angle(vector4, vector3) / suavizarAlosExtremosAngulo);
				vector3 = Vector3.RotateTowards(vector3, vector4, num2 * num3 * velocidadDeGiro * 5f * (MathF.PI / 180f) * Time.deltaTime, 1f);
			}
			return posicionGlobalOrigen + vector3;
		}

		public static Vector3 RotateTowards(Vector3 posicionGlobalOrigen, Vector3 originalForward, Vector3 originalUp, float wieight, Vector3 targetGlobalActual, Vector3 targetGlobalDeseado, float velocidadDeGiro, bool suavizarAlosExtremos, bool debug = false, float suavizarAlosExtremosAngulo = 45f)
		{
			if (!ExtendedMonoBehaviour.AlmostEqual(originalForward.sqrMagnitude, 1f))
			{
				originalForward = originalForward.normalized;
			}
			Vector3 a = originalForward * 2f;
			Vector3 vector = targetGlobalActual - posicionGlobalOrigen;
			Vector3 b = targetGlobalDeseado - posicionGlobalOrigen;
			Vector3 vector2 = Vector3.Lerp(a, b, wieight);
			float num = Vector3.Angle(vector, vector2);
			float num2 = ((!suavizarAlosExtremos) ? 1f : Mathf.Clamp01(num / suavizarAlosExtremosAngulo));
			Vector3 vector3 = Vector3.RotateTowards(vector, vector2, velocidadDeGiro * (MathF.PI / 180f) * num2 * Time.deltaTime, 3f * Time.deltaTime);
			float num3 = Mathf.InverseLerp(suavizarAlosExtremosAngulo, 90f, num);
			if (num3 > 0f)
			{
				Vector3 copiMag = vector3;
				Vector3 vector4 = vector3;
				vector4 = Math3d.ProjectVectorOnPlane(originalUp, vector4);
				vector4 = Vector3.Lerp(vector3.normalized, vector4.normalized, num3);
				vector4 = vector4.SetMagnitud(copiMag);
				float num4 = Mathf.Clamp01(Vector3.Angle(vector4, vector3) / 45f);
				vector3 = Vector3.RotateTowards(vector3, vector4, num3 * num4 * velocidadDeGiro * (MathF.PI / 180f) * Time.deltaTime, 1f);
			}
			return posicionGlobalOrigen + vector3;
		}

		public static HandPoserByName InitHandPoser(Transform hand, Animator anim)
		{
			HandPoserByName componentNotNull = hand.GetComponentNotNull<HandPoserByName>();
			componentNotNull.SetAnimator(anim);
			if (!componentNotNull.esComponenteIniciado)
			{
				componentNotNull.InitiateComponent();
			}
			return componentNotNull;
		}

		public static HandPoserByName InitHandPoser(Animator anim, Side s)
		{
			return InitHandPoser(anim.GetBoneTransform(s switch
			{
				Side.L => HumanBodyBones.LeftHand, 
				Side.R => HumanBodyBones.RightHand, 
				_ => throw new ArgumentOutOfRangeException(s.ToString()), 
			}), anim);
		}
	}
}
