using System;
using System.Collections.Generic;
using Assets._ReusableScripts.CuchiCuchi.Chars.Mapas;
using Assets._ReusableScripts.CuchiCuchi.Scriptables;
using Assets._ReusableScripts.Globales.Mapas;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Skins.Scriptables
{
	[CreateAssetMenu(fileName = "MapaDeMaleHitParts", menuName = "Mapas/Mapa De Hit Parts De Male")]
	public class MapaDeMaleHitParts : BoneMap
	{
		[Serializable]
		public class Partes
		{
			public SingleWithMainBone torzo;

			public ParWithMainBone brazos;

			public ParWithMainBone anteBrazos;

			public ParWithMainBone piernas;

			public ParWithMainBone canillas;

			public void AddToNames(HashSet<string> names)
			{
				Add(names, torzo);
				Add(names, brazos);
				Add(names, anteBrazos);
				Add(names, piernas);
				Add(names, canillas);
			}

			private void Add(HashSet<string> names, string n)
			{
				if (!names.Add(n))
				{
					throw new InvalidOperationException("hit skin name repetido: " + n);
				}
			}

			private void Add(HashSet<string> names, ParWithMainBone par)
			{
				Add(names, par.l);
				Add(names, par.r);
			}

			private void Add(HashSet<string> names, SingleWithMainBone n)
			{
				Add(names, n.name);
			}
		}

		[Serializable]
		public class SingleWithMainBone
		{
			public string name;

			[SerializeField]
			[StringSelector(typeof(MapaSingletonDeMaleBones), "fieldNamesEditor")]
			private string m_bone;

			public SkinConfig skinConfig = new SkinConfig();

			public string nombreDeBone => MapaSingleton<MapaSingletonDeMaleBones>.instance.ObtenerNombreDeHueso(m_bone);
		}

		[Serializable]
		public class ParWithMainBone
		{
			public SingleWithMainBone r = new SingleWithMainBone();

			public SingleWithMainBone l = new SingleWithMainBone();
		}

		public Partes partes;

		[NonSerialized]
		private HashSet<string> names;

		public bool ContainsSkinName(string n)
		{
			if (names == null || names.Count == 0)
			{
				InitHashSet();
			}
			return names.Contains(n);
		}

		private void InitHashSet()
		{
			names = new HashSet<string>();
			partes.AddToNames(names);
		}
	}
}
