using System;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets.TValle.Inputs.Runtime.Globales;
using UnityEngine;

namespace Battlehub.RTCommon
{
	public class RuntimeUndoInput : MonoBehaviour
	{
		private static RuntimeUndoInput m_instance;

		private IRTE m_rte;

		[Obsolete("", true)]
		[HideInInspector]
		public KeyCode UndoKey = KeyCode.Z;

		[Obsolete("", true)]
		[HideInInspector]
		public KeyCode RedoKey = KeyCode.Y;

		[Obsolete("", true)]
		[HideInInspector]
		public KeyCode RuntimeModifierKey = KeyCode.LeftControl;

		[Obsolete("", true)]
		[HideInInspector]
		public KeyCode EditorModifierKey = KeyCode.LeftShift;

		protected SMAActions m_actions;

		public static bool IsInitialized => m_instance != null;

		[Obsolete("", true)]
		public KeyCode ModifierKey => RuntimeModifierKey;

		public SMAActions.EditPoseActions acciones => m_actions.EditPose;

		private void Awake()
		{
			m_rte = IOC.Resolve<IRTE>();
			if (m_rte == null)
			{
				Debug.LogError("m_rte is null");
			}
			m_instance = this;
		}

		private void OnDestroy()
		{
			if (m_instance == this)
			{
				m_instance = null;
			}
		}

		private void Update()
		{
			if (UndoAction())
			{
				m_rte.Undo.Undo();
			}
			else if (RedoAction())
			{
				m_rte.Undo.Redo();
			}
		}

		private void Start()
		{
			m_actions = Singleton<SMAInputSytem>.instance.controls;
		}

		protected virtual bool UndoAction()
		{
			return acciones.Undo.WasReleasedThisFrame();
		}

		protected virtual bool RedoAction()
		{
			return acciones.Redo.WasReleasedThisFrame();
		}
	}
}
