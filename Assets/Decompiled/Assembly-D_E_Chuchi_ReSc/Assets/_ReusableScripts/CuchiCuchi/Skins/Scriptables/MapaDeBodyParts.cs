using System;
using System.Collections.Generic;
using Assets._ReusableScripts.CuchiCuchi.Scriptables;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Skins.Scriptables
{
	[CreateAssetMenu(fileName = "MapaDeBodyParts", menuName = "Mapas/Mapa De Body Parts")]
	public class MapaDeBodyParts : BoneMap
	{
		[Serializable]
		public class Cabeza
		{
			public string cabeza;

			public string cuello;

			public string mandibula;

			public string boca;

			public string bocaInterno;

			public string nariz;

			public BoneNameIndexPar mejillas;

			public BoneNameIndexPar ojos;

			public BoneNameIndexPar ojosInterno;

			public BoneNameIndexPar cejas;

			public BoneNameIndexPar cienes;

			public string frente;

			public void AddToNames(HashSet<string> names)
			{
				Add(names, cabeza);
				Add(names, cuello);
				Add(names, mandibula);
				Add(names, boca);
				Add(names, bocaInterno);
				Add(names, nariz);
				Add(names, mejillas);
				Add(names, ojos);
				Add(names, ojosInterno);
				Add(names, cejas);
				Add(names, cienes);
				Add(names, frente);
			}

			private void Add(HashSet<string> names, string n)
			{
				if (!names.Add(n))
				{
					throw new InvalidOperationException("body part skin name repetido: " + n);
				}
			}

			private void Add(HashSet<string> names, BoneNameIndexPar par)
			{
				Add(names, par.l);
				Add(names, par.r);
			}
		}

		[Serializable]
		public class Cuerpo
		{
			public string pecho;

			public string espalda;

			public BoneNameIndexPar hombros;

			public BoneNameIndexPar axilas;

			public BoneNameIndexPar brazos;

			public BoneNameIndexPar anteBrazos;

			public BoneNameIndexPar manos;

			public BoneNameIndexPar senos;

			public BoneNameIndexPar pezones;

			public string abdomen;

			public string cintura;

			public BoneNameIndexPar caderas;

			public string coxis;

			public string vientre;

			public BoneNameIndexPar nalgas;

			public string vagina;

			public string perineo;

			public string anoHole;

			public string vagHole;

			public string hombligo;

			public BoneNameIndexPar piernas;

			public BoneNameIndexPar rodillas;

			public BoneNameIndexPar canillas;

			public BoneNameIndexPar pies;

			public void AddToNames(HashSet<string> names)
			{
				Add(names, pecho);
				Add(names, espalda);
				Add(names, hombros);
				Add(names, axilas);
				Add(names, brazos);
				Add(names, anteBrazos);
				Add(names, manos);
				Add(names, senos);
				Add(names, pezones);
				Add(names, abdomen);
				Add(names, cintura);
				Add(names, caderas);
				Add(names, coxis);
				Add(names, vientre);
				Add(names, nalgas);
				Add(names, vagina);
				Add(names, perineo);
				Add(names, anoHole);
				Add(names, vagHole);
				Add(names, hombligo);
				Add(names, piernas);
				Add(names, rodillas);
				Add(names, canillas);
				Add(names, pies);
			}

			private void Add(HashSet<string> names, string n)
			{
				if (!names.Add(n))
				{
					throw new InvalidOperationException("hit skin name repetido: " + n);
				}
			}

			private void Add(HashSet<string> names, BoneNameIndexPar par)
			{
				Add(names, par.l);
				Add(names, par.r);
			}
		}

		public Cabeza cabeza;

		public Cuerpo cuerpo;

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
			cabeza.AddToNames(names);
			cuerpo.AddToNames(names);
		}
	}
}
