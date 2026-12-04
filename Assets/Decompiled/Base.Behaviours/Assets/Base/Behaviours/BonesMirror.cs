using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Assets.Base.Behaviours
{
	public class BonesMirror : AplicableCustomMonobehaviour
	{
		[Flags]
		public enum Tipo
		{
			posicion = 1,
			rotacion = 2,
			scala = 4
		}

		public enum FromTo
		{
			rightToLeft,
			leftToRight
		}

		public enum Axis
		{
			x,
			y,
			z
		}

		public Transform root;

		public Transform skeleton;

		public Tipo tipo = Tipo.rotacion;

		public FromTo formTo;

		public Axis axis;

		protected override void ResetUnityEvent()
		{
			base.ResetUnityEvent();
			Animator componentInParent = GetComponentInParent<Animator>();
			if (componentInParent != null)
			{
				root = componentInParent.transform;
			}
			else
			{
				root = base.transform.FindDeepParentByName("root");
				if (root == null)
				{
					root = base.transform.root;
				}
			}
			skeleton = base.transform;
		}

		private static void BuildCache(Transform root, out Dictionary<Transform, Transform> derechos, out Dictionary<Transform, Transform> izquierdos)
		{
			Transform[] componentsInChildren = root.GetComponentsInChildren<Transform>();
			Dictionary<string, (Transform, Transform)> dictionary = new Dictionary<string, (Transform, Transform)>();
			Transform[] array = componentsInChildren;
			foreach (Transform transform in array)
			{
				string text = transform.name;
				string text2 = text.Substring(Math.Max(0, text.Length - 2));
				if (string.IsNullOrEmpty(text2) || text2.Length < 2)
				{
					continue;
				}
				char c = text2[0];
				if (c != '.' && c != '_')
				{
					continue;
				}
				char c2 = text2[1];
				if ((uint)c2 <= 82u)
				{
					if (c2 == 'L')
					{
						goto IL_0096;
					}
					if (c2 != 'R')
					{
						continue;
					}
				}
				else
				{
					if (c2 == 'l')
					{
						goto IL_0096;
					}
					if (c2 != 'r')
					{
						continue;
					}
				}
				bool flag = false;
				goto IL_009e;
				IL_0096:
				flag = true;
				goto IL_009e;
				IL_009e:
				string text3 = text.Substring(0, text.Length - 2);
				if (!string.IsNullOrEmpty(text3))
				{
					if (!dictionary.TryGetValue(text3, out var value))
					{
						value = default((Transform, Transform));
						dictionary.Add(text3, value);
					}
					if (flag)
					{
						value.Item1 = transform;
					}
					else
					{
						value.Item2 = transform;
					}
					dictionary[text3] = value;
				}
			}
			izquierdos = new Dictionary<Transform, Transform>();
			derechos = new Dictionary<Transform, Transform>();
			foreach (KeyValuePair<string, (Transform, Transform)> item in dictionary)
			{
				(Transform, Transform) value2 = item.Value;
				if (!(value2.Item1 == null) && !(value2.Item2 == null))
				{
					izquierdos.Add(value2.Item1, value2.Item2);
					derechos.Add(value2.Item2, value2.Item1);
				}
			}
		}

		public static void Mirror(Transform root, Axis axis, IList<Transform> sources, Dictionary<Transform, Transform> derechos, Dictionary<Transform, Transform> izquierdos, Tipo flags, FromTo fromTo)
		{
			switch (fromTo)
			{
			case FromTo.rightToLeft:
				Mirror(root, axis, sources, derechos, flags);
				break;
			case FromTo.leftToRight:
				Mirror(root, axis, sources, izquierdos, flags);
				break;
			default:
				throw new ArgumentOutOfRangeException(axis.ToString());
			}
		}

		private static void Mirror(Transform root, Axis axis, IList<Transform> sources, Dictionary<Transform, Transform> cache, Tipo flags)
		{
			bool num = flags.HasFlag(Tipo.posicion);
			bool flag = flags.HasFlag(Tipo.rotacion);
			bool flag2 = flags.HasFlag(Tipo.scala);
			if (num || flag2)
			{
				throw new NotImplementedException("TODO");
			}
			Quaternion rotation = root.rotation;
			Vector3 vector = axis switch
			{
				Axis.x => Vector3.right, 
				Axis.y => Vector3.up, 
				Axis.z => Vector3.forward, 
				_ => throw new ArgumentOutOfRangeException(axis.ToString()), 
			};
			for (int i = 0; i < sources.Count; i++)
			{
				Transform transform = sources[i];
				if (cache.TryGetValue(transform, out var value) && flag)
				{
					Quaternion quaternion = Quaternion.Inverse(rotation) * transform.rotation;
					Quaternion quaternion2 = new Quaternion(vector.x, vector.y, vector.z, 0f);
					Quaternion quaternion3 = quaternion2 * quaternion * quaternion2;
					value.rotation = rotation * quaternion3;
				}
			}
		}

		protected override CustomMonobehaviourBotonConfig Boton1()
		{
			if (root == null || skeleton == null)
			{
				return null;
			}
			return new CustomMonobehaviourBotonConfig
			{
				confirmar = true,
				text = "Do Mirror"
			};
		}

		protected override void OnAplicar()
		{
			base.OnAplicar();
			Transform[] componentsInChildren = skeleton.GetComponentsInChildren<Transform>(includeInactive: true);
			TValleEditorTools.SaveUndo(componentsInChildren.Cast<UnityEngine.Object>().ToArray(), "Deshacer mirror de bones");
			BuildCache(root, out var derechos, out var izquierdos);
			Mirror(root, axis, componentsInChildren, derechos, izquierdos, tipo, formTo);
		}

		protected override CustomMonobehaviourBotonConfig Boton2()
		{
			if (root == null || skeleton == null)
			{
				return null;
			}
			return new CustomMonobehaviourBotonConfig
			{
				confirmar = true,
				text = "Human Do Mirror"
			};
		}

		protected override void OnAplicar2()
		{
			base.OnAplicar2();
			Animator component = root.GetComponent<Animator>();
			IReadOnlyList<int> enumValoresInt = typeof(HumanBodyBones).GetEnumValoresInt();
			List<Transform> list = new List<Transform>();
			foreach (int item in enumValoresInt)
			{
				if (item != 55 && item != 21 && item != 22)
				{
					Transform boneTransform = component.GetBoneTransform((HumanBodyBones)item);
					if ((bool)boneTransform)
					{
						list.Add(boneTransform);
					}
				}
			}
			TValleEditorTools.SaveUndo(list.Cast<UnityEngine.Object>().ToArray(), "Deshacer mirror de bones");
			BuildCache(skeleton, out var derechos, out var izquierdos);
			Mirror(root, axis, list, derechos, izquierdos, tipo, formTo);
		}
	}
}
