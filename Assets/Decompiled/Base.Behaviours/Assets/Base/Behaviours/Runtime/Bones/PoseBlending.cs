using System;
using System.Collections.Generic;
using System.Linq;
using InterfaceFields;
using UnityEngine;

namespace Assets.Base.Behaviours.Runtime.Bones
{
	public class PoseBlending : CustomMonobehaviour, IPoseBlendingSource, IPoseSource
	{
		[Serializable]
		public class Source
		{
			[ConstraintType(typeof(IPoseSource), true)]
			[SerializeField]
			private UnityEngine.Object m_source;

			[Range(0f, 1f)]
			public float t;

			public IPoseSource source
			{
				get
				{
					return m_source as IPoseSource;
				}
				set
				{
					m_source = value as UnityEngine.Object;
				}
			}
		}

		[SerializeField]
		private List<Source> m_sorces;

		[SerializeField]
		private float m_t;

		[SerializeField]
		[ReadOnlyUI]
		private Vector3 m_BlendPosition;

		[SerializeField]
		[ReadOnlyUI]
		private Quaternion m_BlendRotation;

		[SerializeField]
		[ReadOnlyUI]
		private Vector3 m_BlendHipsLocalPosition;

		[SerializeField]
		[ReadOnlyUI]
		private float m_feetLocalOffset;

		private Dictionary<string, Quaternion> m_blendRotations = new Dictionary<string, Quaternion>();

		public Vector3 rootPosition => m_BlendPosition;

		public Quaternion rootRotation => m_BlendRotation;

		public Vector3 hipsLocalPosition => m_BlendHipsLocalPosition;

		public float feetLocalOffset => m_feetLocalOffset;

		public IReadOnlyDictionary<string, Quaternion> bonesRotations => m_blendRotations;

		public float t
		{
			get
			{
				return m_t;
			}
			set
			{
				m_t = value;
			}
		}

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			if (m_sorces == null)
			{
				throw new ArgumentNullException("m_sorces", "m_sorces null reference.");
			}
			if (m_sorces.Count > 1)
			{
				m_sorces.Sort((Source a, Source b) => a.t.CompareTo(b.t));
			}
		}

		public void GenerateBlending()
		{
			for (int i = 0; i < m_sorces.Count; i++)
			{
				m_sorces[i].source.GenerateBlending();
			}
			(Vector3, float)[] sortedPuntos = m_sorces.Select((Source s) => (rootPosition: s.source.rootPosition, t: s.t)).ToArray();
			(Quaternion, float)[] sortedPuntos2 = m_sorces.Select((Source s) => (rootRotation: s.source.rootRotation, t: s.t)).ToArray();
			(Vector3, float)[] sortedPuntos3 = m_sorces.Select((Source s) => (hipsLocalPosition: s.source.hipsLocalPosition, t: s.t)).ToArray();
			(float, float)[] sortedPuntos4 = m_sorces.Select((Source s) => (feetLocalOffset: s.source.feetLocalOffset, t: s.t)).ToArray();
			m_BlendPosition = MathfExtension.MultiLerp(m_t, sortedPuntos);
			m_BlendRotation = MathfExtension.MultiSlerp(m_t, sortedPuntos2);
			m_BlendHipsLocalPosition = MathfExtension.MultiLerp(m_t, sortedPuntos3);
			m_feetLocalOffset = MathfExtension.MultiLerp(m_t, sortedPuntos4);
			m_blendRotations.Clear();
			HashSet<string> hashSet = new HashSet<string>();
			for (int num = 0; num < m_sorces.Count; num++)
			{
				Source source = m_sorces[num];
				hashSet.UnionWith(source.source.bonesRotations.Keys);
			}
			foreach (string item2 in hashSet)
			{
				(Quaternion, float)[] array = new(Quaternion, float)[m_sorces.Count];
				for (int num2 = 0; num2 < m_sorces.Count; num2++)
				{
					Source source2 = m_sorces[num2];
					Quaternion item = source2.source.bonesRotations[item2];
					array[num2] = (item, source2.t);
				}
				Quaternion value = MathfExtension.MultiSlerp(m_t, array);
				m_blendRotations.Add(item2, value);
			}
		}
	}
}
