using System;
using Assets.Base.BeachGirl.Mapas.Runtime;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets._ReusableScripts.CuchiCuchi.Chains.Controllers;
using Assets._ReusableScripts.CuchiCuchi.Holes.Controlladores;
using Assets._ReusableScripts.CuchiCuchi.Scriptables;
using Assets._ReusableScripts.CuchiCuchi.Skins;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi
{
	public sealed class MapasDeHuesos : Singleton<MapasDeHuesos>
	{
		[Serializable]
		public class Mapas
		{
			public MainBonesMap femaleBonesMap;

			public TetasBonesMap tetasBonesMap;

			public NalgasBonesMap nalgasBonesMap;

			public HandBonesMap handBonesMap;

			public FeetBoneMap feetBonesMap;

			public LenguaBoneMap lenguaBoneMap;

			public FemaleBodyConstaintsBonesNamesMap femaleBodyConstaintsBonesNamesMap;

			public FemaleGlutenBonesMap femaleGlutenBonesMap;

			public VagLabiaBonesMap vagLabiaBonesMap;

			public VagHoleMap vagHoleMap;

			public ClitAndMiddleBoneMap clitAndMiddleBoneMap;

			public AnusHoleMap anusHoleMap;

			public PenisBoneMap penisBoneMap;

			public FingerBoneMap fingerBoneMap;

			public SpineBoneMap spineMap;

			public ToyBoneMap toyBoneMap;
		}

		[Serializable]
		public class Otros
		{
			public MapaCorrectorDeSkinBoneRoot correctorDeRoot;

			public MapaDeDesgasteDeHole mapaDeDesgasteDeAnusHoleSmall;

			public MapaDeDesgasteDeHole mapaDeDesgasteDeAnusHoleBig;

			public MapaDeDesgasteDeHole mapaDeDesgasteDeVagHoleSmall;

			public MapaDeDesgasteDeHole mapaDeDesgasteDeVagHoleBig;

			public MapaDeDesgasteDeLinear7Chain mapaDeDesgasteLabiaSmall;

			public MapaDeDesgasteDeLinear7Chain mapaDeDesgasteLabiaBig;

			public MapaDeContraccionDeHole8 MapaDeContraccionDeLabios;
		}

		[SerializeField]
		private Mapas m_mapas;

		[SerializeField]
		private Otros m_otros;

		public Mapas mapas => m_mapas;

		public Otros otros => m_otros;

		protected override void InitData(bool esEditorTime)
		{
			if (m_mapas.nalgasBonesMap == null)
			{
				throw new ArgumentNullException("nalgasBonesMap", "nalgasBonesMap null reference.");
			}
			if (m_mapas.handBonesMap == null)
			{
				throw new ArgumentNullException("m_mapas.handBonesMap", "m_mapas.handBonesMap null reference.");
			}
			if (m_mapas.feetBonesMap == null)
			{
				throw new ArgumentNullException("m_mapas.feetBonesMap", "m_mapas.feetBonesMap null reference.");
			}
			if (m_mapas.lenguaBoneMap == null)
			{
				throw new ArgumentNullException("m_mapas.lenguaBoneMap", "m_mapas.lenguaBoneMap null reference.");
			}
			if (m_mapas.femaleBodyConstaintsBonesNamesMap == null)
			{
				throw new ArgumentNullException("m_mapas.femaleBodyConstaintsBonesNamesMap", "m_mapas.femaleBodyConstaintsBonesNamesMap null reference.");
			}
			if (m_mapas.femaleGlutenBonesMap == null)
			{
				throw new ArgumentNullException("m_mapas.femaleGlutenBonesMap", "m_mapas.femaleGlutenBonesMap null reference.");
			}
			if (m_mapas.vagLabiaBonesMap == null)
			{
				throw new ArgumentNullException("m_mapas.m_vagLabiaBonesMap", "m_mapas.m_vagLabiaBonesMap null reference.");
			}
			if (m_mapas.vagHoleMap == null)
			{
				throw new ArgumentNullException("m_mapas.vagHoleMap", "m_mapas.vagHoleMap null reference.");
			}
			if (m_mapas.clitAndMiddleBoneMap == null)
			{
				throw new ArgumentNullException("m_mapas.m_clitAndMiddleBoneMap", "m_mapas.m_clitAndMiddleBoneMap null reference.");
			}
			if (m_mapas.penisBoneMap == null)
			{
				throw new ArgumentNullException("m_mapas.penisBoneMap", "m_mapas.penisBoneMap null reference.");
			}
			if (m_mapas.fingerBoneMap == null)
			{
				throw new ArgumentNullException("m_mapas.fingerBoneMap", "m_mapas.fingerBoneMap null reference.");
			}
			if (m_mapas.toyBoneMap == null)
			{
				throw new ArgumentNullException("m_mapas.toyBoneMap", "m_mapas.toyBoneMap null reference.");
			}
			if (m_mapas.tetasBonesMap == null)
			{
				throw new ArgumentNullException("m_mapas.tetasBonesMap", "m_mapas.tetasBonesMap null reference.");
			}
			if (m_otros.mapaDeDesgasteDeVagHoleBig == null)
			{
				throw new ArgumentNullException("m_otros.mapaDeDesgasteDeHole", "m_otros.mapaDeDesgasteDeHole null reference.");
			}
			if (m_otros.mapaDeDesgasteDeVagHoleSmall == null)
			{
				throw new ArgumentNullException("m_otros.mapaDeDesgasteDeHole", "m_otros.mapaDeDesgasteDeHole null reference.");
			}
			if (m_otros.mapaDeDesgasteLabiaBig == null)
			{
				throw new ArgumentNullException("m_otros.mapaDeDesgasteLabia", "m_otros.mapaDeDesgasteLabia null reference.");
			}
			if (m_otros.mapaDeDesgasteLabiaSmall == null)
			{
				throw new ArgumentNullException("m_otros.mapaDeDesgasteLabia", "m_otros.mapaDeDesgasteLabia null reference.");
			}
			if (m_otros.mapaDeDesgasteDeAnusHoleBig == null)
			{
				throw new ArgumentNullException("m_otros.mapaDeDesgasteDeHole", "m_otros.mapaDeDesgasteDeHole null reference.");
			}
			if (m_otros.mapaDeDesgasteDeAnusHoleSmall == null)
			{
				throw new ArgumentNullException("m_otros.mapaDeDesgasteDeHole", "m_otros.mapaDeDesgasteDeHole null reference.");
			}
			if (m_otros.MapaDeContraccionDeLabios == null)
			{
				throw new ArgumentNullException("m_otros.MapaDeContraccionDeLabios", "m_otros.MapaDeContraccionDeLabios null reference.");
			}
			if (m_mapas.spineMap == null)
			{
				throw new ArgumentNullException("m_mapas.spineMap", "m_mapas.spineMap null reference.");
			}
			if (m_mapas.femaleBonesMap == null)
			{
				throw new ArgumentNullException("m_mapas.femaleBonesMap", "m_mapas.femaleBonesMap null reference.");
			}
		}
	}
}
