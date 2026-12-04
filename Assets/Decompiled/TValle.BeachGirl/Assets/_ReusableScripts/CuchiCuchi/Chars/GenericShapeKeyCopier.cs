using System;
using System.Collections.Generic;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Chars
{
	[RequireComponent(typeof(SkinnedMeshRenderer))]
	public class GenericShapeKeyCopier : BlendShapeCopier
	{
		[NonSerialized]
		private List<SkinnedMeshRenderer> m_targets;

		[SerializeField]
		private SkinnedMeshRenderer m_source;

		public sealed override int updateEvent1Index => 42;

		protected override SkinnedMeshRenderer skinnedMeshRendererSource => m_source;

		protected override List<SkinnedMeshRenderer> skinnedMeshRendererSourceTargets => m_targets;

		public bool init => m_source != null;

		public static GenericShapeKeyCopier Add(SkinnedMeshRenderer target, SkinnedMeshRenderer source)
		{
			if (source == null)
			{
				throw new ArgumentNullException("source", "source null reference.");
			}
			if (target == null)
			{
				throw new ArgumentNullException("target", "target null reference.");
			}
			GenericShapeKeyCopier genericShapeKeyCopier = target.gameObject.AddComponent<GenericShapeKeyCopier>();
			genericShapeKeyCopier.SetSource(source);
			return genericShapeKeyCopier;
		}

		protected sealed override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			SkinnedMeshRenderer component = GetComponent<SkinnedMeshRenderer>();
			if (component == null)
			{
				throw new ArgumentNullException("target", "target null reference.");
			}
			m_targets = new List<SkinnedMeshRenderer> { component };
			if (!init)
			{
				SetInicializable();
				SetManualStart();
			}
		}

		protected sealed override void StartUnityEvent()
		{
			base.StartUnityEvent();
			UpdateData();
		}

		public void Init(SkinnedMeshRenderer source)
		{
			if (init)
			{
				throw new InvalidOperationException("ya esta init");
			}
			if (source == null)
			{
				throw new ArgumentNullException("source", "source null reference.");
			}
			m_source = source;
			if (Application.isPlaying)
			{
				Initialize();
				ManualStart();
			}
		}

		public void SetSource(SkinnedMeshRenderer source)
		{
			Init(source);
		}

		public sealed override void OnUpdateEvent1()
		{
			CopyShapes();
		}
	}
}
