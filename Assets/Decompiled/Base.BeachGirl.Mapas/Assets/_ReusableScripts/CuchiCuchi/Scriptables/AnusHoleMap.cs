using System;

namespace Assets._ReusableScripts.CuchiCuchi.Scriptables
{
	[Obsolete]
	public class AnusHoleMap : BoneMap
	{
		[Serializable]
		public class Grupo
		{
			[StringSelector(typeof(MapaSingletonDeFemaleBones), "bonesNamesEditor")]
			public string _12;

			[StringSelector(typeof(MapaSingletonDeFemaleBones), "bonesNamesEditor")]
			public string _6;

			[StringSelector(typeof(MapaSingletonDeFemaleBones), "bonesNamesEditor")]
			public string _3;

			[StringSelector(typeof(MapaSingletonDeFemaleBones), "bonesNamesEditor")]
			public string _9;

			[StringSelector(typeof(MapaSingletonDeFemaleBones), "bonesNamesEditor")]
			public string _130;

			[StringSelector(typeof(MapaSingletonDeFemaleBones), "bonesNamesEditor")]
			public string _430;

			[StringSelector(typeof(MapaSingletonDeFemaleBones), "bonesNamesEditor")]
			public string _1030;

			[StringSelector(typeof(MapaSingletonDeFemaleBones), "bonesNamesEditor")]
			public string _730;
		}

		public Grupo inners;

		public Grupo outers;

		[StringSelector(typeof(MapaSingletonDeFemaleBones), "bonesNamesEditor")]
		public string entrada;

		[StringSelector(typeof(MapaSingletonDeFemaleBones), "bonesNamesEditor")]
		public string root;

		[StringSelector(typeof(MapaSingletonDeFemaleBones), "bonesNamesEditor")]
		public string entradaDef;

		public FemaleGrupoDeBones grupoInnerDeRootsDeDeformacion;

		public FemaleGrupoDeBones grupoInnerDeDeformacion;

		public FemaleGrupoDeBones grupoOutterDeRootsDeDeformacion;

		public FemaleGrupoDeBones grupoOutterDeStretchers;
	}
}
