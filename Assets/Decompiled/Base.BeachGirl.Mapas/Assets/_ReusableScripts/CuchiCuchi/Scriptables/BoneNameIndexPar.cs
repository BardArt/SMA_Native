using System;

namespace Assets._ReusableScripts.CuchiCuchi.Scriptables
{
	[Serializable]
	public class BoneNameIndexPar
	{
		public string name;

		public int index = -1;

		[NonSerialized]
		private string m_fullnameR;

		[NonSerialized]
		private string m_fullnameL;

		[NonSerialized]
		private string m_fullnameF;

		[NonSerialized]
		private string m_fullnameB;

		[NonSerialized]
		private string m_fullnameAsync;

		[NonSerialized]
		private string m_indexString;

		public string l => Get_L_FullName();

		public string r => Get_R_FullName();

		public BoneNameIndexPar()
		{
			index = -1;
		}

		public BoneNameIndexPar(int index)
		{
			this.index = index;
		}

		public BoneNameIndexPar(int index, string name)
			: this(index)
		{
			this.name = name;
		}

		public string Get_FullName(Side side)
		{
			return side switch
			{
				Side.none => GetAsyncName(), 
				Side.L => GetFullName(ref m_fullnameL, BoneMap.l, name, ref m_indexString, index), 
				Side.R => GetFullName(ref m_fullnameR, BoneMap.r, name, ref m_indexString, index), 
				Side.F => GetFullName(ref m_fullnameF, BoneMap.front, name, ref m_indexString, index), 
				Side.B => GetFullName(ref m_fullnameB, BoneMap.back, name, ref m_indexString, index), 
				_ => throw new ArgumentOutOfRangeException(), 
			};
		}

		public string Get_FullName(Side side, int Index)
		{
			return side switch
			{
				Side.none => GetAsyncName(), 
				Side.L => GetFullName(ref m_fullnameL, BoneMap.l, name, ref m_indexString, index), 
				Side.R => GetFullName(ref m_fullnameR, BoneMap.r, name, ref m_indexString, index), 
				Side.F => GetFullName(ref m_fullnameR, BoneMap.front, name, ref m_indexString, index), 
				Side.B => GetFullName(ref m_fullnameR, BoneMap.back, name, ref m_indexString, index), 
				_ => throw new ArgumentOutOfRangeException(), 
			};
		}

		public string Get_R_FullName()
		{
			return GetFullName(ref m_fullnameR, BoneMap.r, name, ref m_indexString, index);
		}

		public string Get_L_FullName()
		{
			return GetFullName(ref m_fullnameL, BoneMap.l, name, ref m_indexString, index);
		}

		public string GetAsyncName()
		{
			return GetFullName(ref m_fullnameAsync, null, name, ref m_indexString, index);
		}

		public static string GetFullName(ref string nameMemory, string side, string name, ref string indexString, int index)
		{
			if (!string.IsNullOrEmpty(nameMemory))
			{
				return nameMemory;
			}
			if (!string.IsNullOrEmpty(side))
			{
				nameMemory = name + side + GetIndexString(ref indexString, index);
			}
			else
			{
				nameMemory = name + GetIndexString(ref indexString, index);
			}
			return nameMemory;
		}

		public static string GetIndexString(ref string indexString, int index)
		{
			if (!string.IsNullOrEmpty(indexString))
			{
				return indexString;
			}
			if (index > -1)
			{
				indexString = $".{index:000}";
			}
			else
			{
				indexString = string.Empty;
			}
			return indexString;
		}
	}
}
