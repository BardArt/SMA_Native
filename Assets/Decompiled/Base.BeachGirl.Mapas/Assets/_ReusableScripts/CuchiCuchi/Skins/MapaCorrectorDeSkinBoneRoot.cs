using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Skins
{
	[CreateAssetMenu(fileName = "MapaCorrectorDeSkinBoneRoot", menuName = "Objetos/Mapas/Mapa Corrector De Skin BoneRoot")]
	public class MapaCorrectorDeSkinBoneRoot : ScriptableObject
	{
		[Serializable]
		public class Par
		{
			[Tooltip("nombre del SkinnedMeshRenderer")]
			public string skinName;

			[Tooltip("nombre del bone q sera el nuevo estetoscopioRoot bone del skin")]
			public string boneName;

			[Tooltip("Agranda los Bounds Mas alla de lo calculado")]
			public float boundsExpansion = 1f;

			public Par()
			{
				boundsExpansion = 1f;
			}
		}

		[SerializeField]
		[CoolArrayItem]
		private List<Par> m_pares = new List<Par>();

		public IList<Par> pares => m_pares;

		public Transform EncontrarBoneRoot(SkinnedMeshRenderer render, out float mod)
		{
			Animator componentInParent = render.GetComponentInParent<Animator>();
			if (componentInParent == null)
			{
				throw new ArgumentNullException("anim", "anim null reference.");
			}
			mod = 0f;
			Par par = m_pares.FirstOrDefault((Par p) => p.skinName == render.name);
			if (par == null)
			{
				return null;
			}
			mod = par.boundsExpansion;
			return componentInParent.transform.FindDeepChild(par.boneName);
		}
	}
}
