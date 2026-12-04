using System;
using UnityEngine;

namespace Assets.Scripts.MeshCalcules
{
	[Serializable]
	public struct SkeletonContexto
	{
		[HideInInspector]
		[SerializeField]
		private int m_id1;

		[HideInInspector]
		[SerializeField]
		private int m_id2;

		[ReadOnlyUI]
		[SerializeField]
		private int m_id1v2;

		[ReadOnlyUI]
		[SerializeField]
		private int m_id2v2;

		[ReadOnlyUI]
		[SerializeField]
		private int m_id3v2;

		public SkeletonContexto(SkeletonContext context)
		{
			m_id1 = 0;
			m_id2 = 0;
			m_id1v2 = 5;
			m_id2v2 = 4;
			m_id3v2 = (int)context;
		}

		[Obsolete("", true)]
		public SkeletonContexto(IKPass ik, IKPass pass)
		{
			m_id1 = (int)ik;
			m_id2 = (int)pass;
			m_id1v2 = 0;
			m_id2v2 = 0;
			m_id3v2 = 0;
		}

		public SkeletonContexto(IKLayer ikLayer, IKOrder ikOrder, IKPassOrder passOrder)
		{
			m_id1 = 0;
			m_id2 = 0;
			m_id1v2 = (int)ikLayer;
			m_id2v2 = (int)ikOrder;
			m_id3v2 = (int)passOrder;
		}

		public static implicit operator SkeletonContexto(SkeletonContext contexto)
		{
			return new SkeletonContexto(contexto);
		}

		public static implicit operator SkeletonContexto((IKLayer, IKOrder, IKPassOrder) contexto)
		{
			return new SkeletonContexto(contexto.Item1, contexto.Item2, contexto.Item3);
		}

		public static implicit operator int(SkeletonContexto contexto)
		{
			return contexto.GetHashCode();
		}

		public override int GetHashCode()
		{
			return (m_id1v2, m_id2v2, m_id3v2).GetHashCode();
		}
	}
}
