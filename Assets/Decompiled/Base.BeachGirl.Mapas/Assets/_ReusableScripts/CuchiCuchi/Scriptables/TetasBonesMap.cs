using System;

namespace Assets._ReusableScripts.CuchiCuchi.Scriptables
{
	[Obsolete]
	public class TetasBonesMap : BoneMap
	{
		[Serializable]
		public class Group
		{
			public BoneNameIndexPar physcis;

			[NonSerialized]
			[Obsolete("", true)]
			public BoneNameIndexPar centerOffMass;

			[NonSerialized]
			[Obsolete("", true)]
			public BoneNameIndexPar strecher;

			public BoneNameIndexPar def;
		}

		public enum BoneName
		{
			baseJointTrack,
			generalScaler,
			baseDeTetaDef,
			medioDeTetaDef,
			pezonDef
		}

		public BoneNameIndexPar baseJointTrack;

		public BoneNameIndexPar generalScaler;

		public BoneNameIndexPar alrededorDeTetas;

		public BoneNameIndexPar alrededorDeTetasDEF;

		public Group baseDeTeta = new Group();

		public Group medioDeTeta = new Group();

		public Group pezon = new Group();

		public string GetName(BoneName name, Side side = Side.none)
		{
			return name switch
			{
				BoneName.baseJointTrack => baseJointTrack.Get_FullName(side), 
				BoneName.generalScaler => generalScaler.Get_FullName(side), 
				BoneName.baseDeTetaDef => baseDeTeta.def.Get_FullName(side), 
				BoneName.medioDeTetaDef => medioDeTeta.def.Get_FullName(side), 
				BoneName.pezonDef => pezon.def.Get_FullName(side), 
				_ => throw new ArgumentOutOfRangeException(name.ToString()), 
			};
		}
	}
}
