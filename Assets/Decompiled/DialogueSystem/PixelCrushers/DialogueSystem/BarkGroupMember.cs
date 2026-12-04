using UnityEngine;

namespace PixelCrushers.DialogueSystem
{
	[AddComponentMenu("Dialogue System/Actor/Bark Group Member")]
	public class BarkGroupMember : MonoBehaviour
	{
		[Tooltip("Member of this group. Can be a Lua expression.")]
		public string groupId;

		[Tooltip("Evaluate Group Id before every bark. Useful if Id is a Lua expression that can change value.")]
		public bool evaluateIdEveryBark = true;

		[Tooltip("When another group member forces this member's bark to hide, delay this many seconds before hiding.")]
		public float forcedHideDelay;

		private string m_currentIdValue = string.Empty;

		private IBarkUI m_barkUI;

		private IBarkUI barkUI
		{
			get
			{
				if (m_barkUI == null)
				{
					m_barkUI = GetComponentInChildren(typeof(IBarkUI)) as IBarkUI;
				}
				return m_barkUI;
			}
		}

		private void OnDisable()
		{
			if (!(BarkGroupManager.instance == null))
			{
				BarkGroupManager.instance.RemoveFromGroup(m_currentIdValue, this);
			}
		}

		private void OnBarkStart(Transform listener)
		{
			if (string.IsNullOrEmpty(m_currentIdValue) || evaluateIdEveryBark)
			{
				UpdateMembership();
			}
			BarkGroupManager.instance.MutexBark(m_currentIdValue, this);
		}

		public void UpdateMembership()
		{
			string asString = Lua.Run("return " + groupId, DialogueDebug.LogInfo, allowExceptions: false).AsString;
			if (string.Equals(asString, "nil"))
			{
				asString = groupId;
			}
			if (asString != m_currentIdValue)
			{
				BarkGroupManager.instance.RemoveFromGroup(m_currentIdValue, this);
				BarkGroupManager.instance.AddToGroup(asString, this);
				m_currentIdValue = asString;
			}
		}

		public void CancelBark()
		{
			if (barkUI != null && barkUI.IsPlaying)
			{
				CancelInvoke("HideBarkNow");
				Invoke("HideBarkNow", forcedHideDelay);
			}
		}

		private void HideBarkNow()
		{
			if (barkUI == null)
			{
				if (DialogueDebug.LogWarnings)
				{
					Debug.LogWarning("Dialogue System: Didn't find a bark UI on " + base.name, this);
				}
			}
			else if (barkUI.IsPlaying)
			{
				if (DialogueDebug.LogInfo)
				{
					Debug.Log("Dialogue System: Hiding bark on " + base.name, this);
				}
				barkUI.Hide();
			}
		}
	}
}
