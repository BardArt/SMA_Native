using System;
using System.Collections.Generic;
using Assets._ReusableScripts.CuchiCuchi.Chars.Mapas;
using Assets._ReusableScripts.CuchiCuchi.Scriptables;
using Assets._ReusableScripts.Globales.Mapas;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Skins.Scriptables
{
	[CreateAssetMenu(fileName = "MapaDeHitParts", menuName = "Mapas/Mapa De Hit Parts")]
	public class MapaDeHitParts : BoneMap
	{
		[Serializable]
		public class Partes
		{
			[NonSerialized]
			[Obsolete("", true)]
			public SingleWithMainBone torzoCabezaPiernas;

			public SingleWithMainBone torzo;

			public SingleWithMainBone cabeza;

			public ParWithMainBone brazos;

			public ParWithMainBone anteBrazos;

			public ParWithMainBone senos000;

			public ParWithMainBone senos001;

			public ParWithMainBone nalgas;

			public ParWithMainBone piernas;

			public ParWithMainBone canillas;

			public void AddToNames(HashSet<string> names)
			{
				Add(names, torzo);
				Add(names, cabeza);
				Add(names, brazos);
				Add(names, anteBrazos);
				Add(names, senos000);
				Add(names, senos001);
				Add(names, nalgas);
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
			[StringSelector(typeof(MapaSingletonDeFemaleBones), "fieldNamesEditor")]
			private string m_bone;

			public SkinConfig skinConfig = new SkinConfig();

			public string nombreDeBone => MapaSingleton<MapaSingletonDeFemaleBones>.instance.ObtenerNombreDeHueso(m_bone);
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
