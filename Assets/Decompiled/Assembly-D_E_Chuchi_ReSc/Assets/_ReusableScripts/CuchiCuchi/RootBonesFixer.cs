using System;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets._ReusableScripts.CuchiCuchi.Skins;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi
{
	public class RootBonesFixer : ExtendedMonoBehaviour
	{
		[SerializeField]
		private bool fixOnAwake;

		private void Awake()
		{
			if (fixOnAwake)
			{
				FixRootBones();
			}
		}

		public void FixRootBones()
		{
			MapaCorrectorDeSkinBoneRoot correctorDeRoot = Singleton<MapasDeHuesos>.instance.otros.correctorDeRoot;
			if (!(correctorDeRoot == null))
			{
				FixRootBones(correctorDeRoot, base.transform);
			}
		}

		public static void FixRootBones(MapaCorrectorDeSkinBoneRoot rootBonesMap, Transform charRoot)
		{
			if (rootBonesMap == null)
			{
				return;
			}
			foreach (MapaCorrectorDeSkinBoneRoot.Par pare in rootBonesMap.pares)
			{
				FixRootBone(charRoot, pare);
			}
		}

		private static void FixRootBone(Transform transform, MapaCorrectorDeSkinBoneRoot.Par par)
		{
			Transform obj = transform.FindDeepChild(par.skinName);
			if (obj == null)
			{
				throw new ArgumentNullException(par.skinName, par.skinName + " body part was not found in " + transform.name);
			}
			SkinnedMeshRenderer component = obj.GetComponent<SkinnedMeshRenderer>();
			if (component == null)
			{
				throw new ArgumentNullException(par.skinName, par.skinName + " is not a skin renderer. " + transform.name);
			}
			Transform transform2 = transform.FindDeepChild(par.boneName);
			if (transform2 == null)
			{
				throw new ArgumentNullException(par.boneName, par.boneName + " bone was not found in " + transform.name);
			}
			CambiarRootBone(component, transform2, par.boundsExpansion);
		}

		public static void CambiarRootBone(SkinnedMeshRenderer skin, Transform newRoot, float boundsExtendsMod)
		{
			Bounds bounds = skin.bounds;
			Vector3 vector = newRoot.InverseTransformPoint(bounds.center);
			Vector3 vector2 = newRoot.InverseTransformPoint(bounds.center + bounds.extents) - vector;
			skin.rootBone = newRoot;
			Bounds localBounds = new Bounds(vector, vector2 * 2f * boundsExtendsMod);
			skin.localBounds = localBounds;
		}
	}
}
