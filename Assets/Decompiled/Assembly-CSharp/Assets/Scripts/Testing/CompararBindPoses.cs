using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Assets.Scripts.Testing
{
	public class CompararBindPoses : AplicableCustomMonobehaviour
	{
		[SerializeField]
		private SkinnedMeshRenderer m_a;

		[SerializeField]
		private SkinnedMeshRenderer m_b;

		protected override void OnAplicar2()
		{
			base.OnAplicar2();
			if (m_a == m_b || m_a.sharedMesh == m_b.sharedMesh)
			{
				throw new InvalidOperationException();
			}
			Transform[] bones = m_a.bones;
			Transform[] bones2 = m_b.bones;
			Matrix4x4[] bindPosesA = m_a.sharedMesh.bindposes;
			Matrix4x4[] bindPosesB = m_b.sharedMesh.bindposes;
			Dictionary<string, (Transform b, Matrix4x4)> dictionary = bones.Select((Transform item3, int i) => (b: item3, bindPosesA[i])).ToDictionary(((Transform b, Matrix4x4) par) => par.b.name);
			Dictionary<string, (Transform, Matrix4x4)> dictionary2 = bones2.Select((Transform item3, int i) => (b: item3, bindPosesB[i])).ToDictionary(((Transform b, Matrix4x4) par) => par.b.name);
			foreach (KeyValuePair<string, (Transform, Matrix4x4)> item3 in dictionary)
			{
				string key = item3.Key;
				if (dictionary2.TryGetValue(key, out var value))
				{
					Matrix4x4 item = item3.Value.Item2;
					Matrix4x4 item2 = value.Item2;
					Vector3 a = item.MultiplyPoint3x4(Vector3.zero);
					Vector3 b = item2.MultiplyPoint3x4(Vector3.zero);
					Quaternion a2 = Quaternion.LookRotation(item.MultiplyVector(Vector3.forward), item.MultiplyVector(Vector3.up));
					Quaternion b2 = Quaternion.LookRotation(item2.MultiplyVector(Vector3.forward), item2.MultiplyVector(Vector3.up));
					Vector3 lossyScale = item.lossyScale;
					Vector3 lossyScale2 = item2.lossyScale;
					Debug.Log("bone: |" + key + "| Position offset: |" + Vector3.Distance(a, b) + "| Rotation offset: |" + Quaternion.Angle(a2, b2) + "| Scale offset: |" + Mathf.Abs(lossyScale.Escala() - lossyScale2.Escala()) + "| .");
				}
			}
		}

		protected override CustomMonobehaviourBotonConfig Boton2()
		{
			return new CustomMonobehaviourBotonConfig
			{
				text = "Comparar",
				playTimeVisible = false
			};
		}
	}
}
