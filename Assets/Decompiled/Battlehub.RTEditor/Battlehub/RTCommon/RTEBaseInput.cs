using System;
using UnityEngine;

namespace Battlehub.RTCommon
{
	public class RTEBaseInput : MonoBehaviour
	{
		private IRTE m_editor;

		[Obsolete("", true)]
		[SerializeField]
		[HideInInspector]
		protected KeyCode RuntimeModifierKey = KeyCode.LeftControl;

		[Obsolete("", true)]
		[SerializeField]
		[HideInInspector]
		protected KeyCode EditorModifierKey = KeyCode.LeftShift;

		[Obsolete("", true)]
		[SerializeField]
		[HideInInspector]
		protected KeyCode OpenEditorKey = KeyCode.F12;

		[Obsolete("", true)]
		[SerializeField]
		[HideInInspector]
		protected KeyCode PlayKey = KeyCode.F5;

		[Obsolete("", true)]
		public KeyCode openEditorKey
		{
			get
			{
				return OpenEditorKey;
			}
			set
			{
				OpenEditorKey = value;
			}
		}

		[Obsolete("", true)]
		public KeyCode playKey
		{
			get
			{
				return PlayKey;
			}
			set
			{
				PlayKey = value;
			}
		}

		[Obsolete("", true)]
		protected KeyCode ModifierKey => RuntimeModifierKey;

		protected virtual void Start()
		{
			m_editor = IOC.Resolve<IRTE>();
		}

		protected virtual void Update()
		{
			if (!m_editor.IsInputFieldActive)
			{
				UpdateOverride();
			}
		}

		protected virtual void UpdateOverride()
		{
			if (OpenEditorAction())
			{
				m_editor.IsOpened = !m_editor.IsOpened;
			}
			if (m_editor.IsOpened && PlayAction())
			{
				m_editor.IsPlaying = !m_editor.IsPlaying;
			}
		}

		protected virtual bool OpenEditorAction()
		{
			return false;
		}

		protected virtual bool PlayAction()
		{
			return false;
		}
	}
}
