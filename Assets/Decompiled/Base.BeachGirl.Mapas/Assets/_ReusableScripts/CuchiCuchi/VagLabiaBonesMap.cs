using System;
using Assets._ReusableScripts.CuchiCuchi.Scriptables;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi
{
	[Obsolete]
	public class VagLabiaBonesMap : BoneMap
	{
		[Serializable]
		public class LabiaGrupo
		{
			[NonSerialized]
			[Obsolete("ya no existe este bone", true)]
			public string root;

			[SerializeField]
			private string name;

			[NonSerialized]
			private BoneNameIndexPar m_000;

			[NonSerialized]
			private BoneNameIndexPar m_001;

			[NonSerialized]
			private BoneNameIndexPar m_002;

			[NonSerialized]
			private BoneNameIndexPar m_003;

			[NonSerialized]
			private BoneNameIndexPar m_004;

			[NonSerialized]
			private BoneNameIndexPar m_005;

			[NonSerialized]
			private BoneNameIndexPar m_006;

			public BoneNameIndexPar _000 => GetPar(ref m_000, -1);

			public BoneNameIndexPar _001 => GetPar(ref m_001, 1);

			public BoneNameIndexPar _002 => GetPar(ref m_002, 2);

			public BoneNameIndexPar _003 => GetPar(ref m_003, 3);

			public BoneNameIndexPar _004 => GetPar(ref m_004, 4);

			public BoneNameIndexPar _005 => GetPar(ref m_005, 5);

			public BoneNameIndexPar _006 => GetPar(ref m_006, 6);

			private BoneNameIndexPar GetPar(ref BoneNameIndexPar par, int index)
			{
				if (par == null)
				{
					if (string.IsNullOrWhiteSpace(name))
					{
						throw new InvalidOperationException();
					}
					par = new BoneNameIndexPar(index, name);
				}
				return par;
			}
		}

		public string vagRoot;

		public string vagLabiaRoot;

		public string vagLabiaInBack;

		public LabiaGrupo inLabia = new LabiaGrupo();

		public LabiaGrupo outLabia = new LabiaGrupo();

		public LabiaGrupo inLabiaDeformacion = new LabiaGrupo();

		public LabiaGrupo outLabiaStretching = new LabiaGrupo();
	}
}
