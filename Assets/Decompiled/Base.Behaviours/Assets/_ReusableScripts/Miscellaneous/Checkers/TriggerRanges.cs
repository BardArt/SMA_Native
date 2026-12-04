using System;
using System.Collections.Generic;
using UnityEngine;

namespace Assets._ReusableScripts.Miscellaneous.Checkers
{
	public class TriggerRanges : CustomUpdatedMonobehaviourBase
	{
		[Serializable]
		public class CharacterPosition
		{
			[Tooltip("If false, will not care where the character stands, as long as it is in contact with the trigger collider.")]
			public bool use;

			[Tooltip("The offset of the character's position relative to the trigger in XZ plane. Y position of the character is unlimited as long as it is contact with the collider.")]
			public Vector2 offset;

			[Tooltip("Angle offset from the default forward direction.")]
			[Range(-180f, 180f)]
			public float angleOffset;

			[Tooltip("Max angular offset of the character's forward from the direction of this trigger.")]
			[Range(0f, 180f)]
			public float maxAngle = 45f;

			[Tooltip("Max offset of the character's position from this range's center.")]
			public float radius = 0.5f;

			[Tooltip("If true, will rotate the trigger around it's Y axis relative to the position of the character, so the object can be interacted with from all sides.")]
			public bool orbit;

			[Tooltip("Fixes the Y axis of the trigger to Vector3.up. This makes the trigger symmetrical relative to the object. For example a gun will be able to be picked up from the same direction relative to the barrel no matter which side the gun is resting on.")]
			public bool fixYAxis;

			public Vector3 offset3D => new Vector3(offset.x, 0f, offset.y);

			public Vector3 direction3D => Quaternion.AngleAxis(angleOffset, Vector3.up) * Vector3.forward;

			public bool IsInRange(Transform character, Vector3 characterLocalOffset, Transform trigger, bool useTriggerScale)
			{
				float error;
				return IsInRange(character, characterLocalOffset, trigger, useTriggerScale, out error);
			}

			public bool IsInRange(Transform character, Vector3 characterLocalOffset, Transform trigger, bool useTriggerScale, out float error)
			{
				error = 0f;
				if (!use)
				{
					return false;
				}
				error = 180f;
				float num = (useTriggerScale ? (radius * trigger.lossyScale.Escala()) : radius);
				if (num <= 0f)
				{
					return false;
				}
				if (maxAngle <= 0f)
				{
					return false;
				}
				Vector3 forward = trigger.forward;
				if (fixYAxis)
				{
					forward.y = 0f;
				}
				if (forward == Vector3.zero)
				{
					return false;
				}
				Vector3 vector = character.TransformPoint(characterLocalOffset);
				Vector3 normal = (fixYAxis ? Vector3.up : trigger.up);
				Quaternion quaternion = Quaternion.LookRotation(forward, normal);
				Vector3 vector2 = trigger.position + quaternion * offset3D;
				Vector3 vector3 = (orbit ? trigger.position : vector2);
				Vector3 tangent = vector - vector3;
				Vector3.OrthoNormalize(ref normal, ref tangent);
				tangent *= Vector3.Project(vector - vector3, tangent).magnitude;
				if (orbit)
				{
					float magnitude = offset.magnitude;
					float magnitude2 = tangent.magnitude;
					if (magnitude2 < magnitude - num || magnitude2 > magnitude + num)
					{
						return false;
					}
				}
				else if (tangent.magnitude > num)
				{
					return false;
				}
				Vector3 tangent2 = quaternion * direction3D;
				Vector3.OrthoNormalize(ref normal, ref tangent2);
				if (orbit)
				{
					Vector3 vector4 = vector2 - trigger.position;
					if (vector4 == Vector3.zero)
					{
						vector4 = Vector3.forward;
					}
					tangent = Quaternion.Inverse(Quaternion.LookRotation(vector4, normal)) * tangent;
					tangent2 = Quaternion.AngleAxis(Mathf.Atan2(tangent.x, tangent.z) * 57.29578f, normal) * tangent2;
				}
				float num2 = Vector3.Angle(tangent2, character.forward);
				if (num2 > maxAngle)
				{
					return false;
				}
				error = num2 / maxAngle * 180f;
				return true;
			}
		}

		[Serializable]
		public class CameraPosition
		{
			[Tooltip("What the camera should be looking at to trigger the interaction?")]
			public Collider lookAtTarget;

			[Tooltip("The direction from the lookAtTarget towards the camera (in lookAtTarget's space).")]
			public Vector3 direction = -Vector3.forward;

			[Tooltip("Max distance from the lookAtTarget to the camera.")]
			public float maxDistance = 0.5f;

			[Tooltip("Max angle between the direction and the direction towards the camera.")]
			[Range(0f, 180f)]
			public float maxAngle = 45f;

			[Tooltip("Fixes the Y axis of the trigger to Vector3.up. This makes the trigger symmetrical relative to the object.")]
			public bool fixYAxis;

			public Quaternion GetRotation()
			{
				Vector3 forward = lookAtTarget.transform.forward;
				if (fixYAxis)
				{
					forward.y = 0f;
				}
				if (forward == Vector3.zero)
				{
					return Quaternion.identity;
				}
				Vector3 upwards = (fixYAxis ? Vector3.up : lookAtTarget.transform.up);
				return Quaternion.LookRotation(forward, upwards);
			}

			public bool IsInRange(Transform raycastFrom, RaycastHit hit, Transform trigger, out float error)
			{
				error = 0f;
				if (lookAtTarget == null)
				{
					return false;
				}
				error = 180f;
				if (raycastFrom == null)
				{
					return false;
				}
				if (hit.collider != lookAtTarget)
				{
					return false;
				}
				if (hit.distance > maxDistance)
				{
					return false;
				}
				if (direction == Vector3.zero)
				{
					return false;
				}
				if (maxDistance <= 0f)
				{
					return false;
				}
				if (maxAngle <= 0f)
				{
					return false;
				}
				Vector3 to = GetRotation() * direction;
				float num = Vector3.Angle(raycastFrom.position - hit.point, to);
				if (num > maxAngle)
				{
					return false;
				}
				error = num / maxAngle * 180f;
				return true;
			}
		}

		public abstract class RangeBase
		{
			[HideInInspector]
			[SerializeField]
			public string name;

			[HideInInspector]
			[SerializeField]
			public bool show = true;
		}

		[Serializable]
		public class CharacterRange : RangeBase
		{
			[Tooltip("The range for the character's position and rotation.")]
			public CharacterPosition characterPosition;

			public bool IsInRange(Transform character, Vector3 characterLocalOffset, Transform trigger, bool useTriggerScale, out float maxError)
			{
				maxError = 0f;
				if (!characterPosition.IsInRange(character, characterLocalOffset, trigger, useTriggerScale, out maxError))
				{
					return false;
				}
				return true;
			}
		}

		[Serializable]
		public class CameraRange : RangeBase
		{
			[Tooltip("The range for the character camera's position and rotation.")]
			public CameraPosition cameraPosition;

			public bool IsInRange(Transform character, Transform raycastFrom, RaycastHit raycastHit, Transform trigger, out float maxError)
			{
				maxError = 0f;
				if (!cameraPosition.IsInRange(raycastFrom, raycastHit, trigger, out maxError))
				{
					return false;
				}
				return true;
			}
		}

		public enum Mode
		{
			and,
			or
		}

		public Mode mode;

		[Tooltip("The valid ranges of the character's and/or it's camera's position for triggering interaction when the character is in contact with the collider of this trigger.")]
		[CoolArrayItem]
		public List<CharacterRange> characterRanges = new List<CharacterRange>();

		public bool IsCharacterInRange(Transform character, Vector3 characterLocalOffset, bool useTriggerScale)
		{
			float maxError = 0f;
			bool flag;
			if (mode == Mode.and)
			{
				flag = true;
			}
			else
			{
				if (mode != Mode.or)
				{
					throw new ArgumentOutOfRangeException();
				}
				flag = false;
			}
			for (int i = 0; i < characterRanges.Count; i++)
			{
				bool flag2 = characterRanges[i].IsInRange(character, characterLocalOffset, base.transform, useTriggerScale, out maxError);
				if (!flag2 && mode == Mode.and)
				{
					return false;
				}
				if (flag2 && mode == Mode.or)
				{
					return true;
				}
				if (mode == Mode.and)
				{
					flag = flag && flag2;
				}
				else if (mode == Mode.or)
				{
					flag = flag || flag2;
				}
			}
			return flag;
		}
	}
}
