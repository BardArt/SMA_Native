using System.Collections.Generic;
using UnityEngine;

namespace PixelCrushers.DialogueSystem
{
	public class BarkGroupManager : MonoBehaviour
	{
		private static bool s_applicationIsQuitting;

		private static BarkGroupManager s_instance;

		public Dictionary<string, HashSet<BarkGroupMember>> groups = new Dictionary<string, HashSet<BarkGroupMember>>();

		public static BarkGroupManager instance
		{
			get
			{
				if (s_applicationIsQuitting)
				{
					return null;
				}
				if (s_instance == null)
				{
					s_instance = Object.FindObjectOfType<BarkGroupManager>();
					if (s_instance == null)
					{
						s_instance = new GameObject("Bark Group Manager").AddComponent<BarkGroupManager>();
						Object.DontDestroyOnLoad(s_instance.gameObject);
					}
				}
				return s_instance;
			}
		}

		private void OnApplicationQuit()
		{
			s_applicationIsQuitting = true;
		}

		public void AddToGroup(string groupId, BarkGroupMember member)
		{
			if (!string.IsNullOrEmpty(groupId) && !(member == null))
			{
				if (!groups.ContainsKey(groupId))
				{
					groups.Add(groupId, new HashSet<BarkGroupMember>());
				}
				groups[groupId].Add(member);
			}
		}

		public void RemoveFromGroup(string groupId, BarkGroupMember member)
		{
			if (!string.IsNullOrEmpty(groupId) && !(member == null) && groups.ContainsKey(groupId) && groups[groupId].Contains(member))
			{
				groups[groupId].Remove(member);
				if (groups[groupId].Count == 0)
				{
					groups.Remove(groupId);
				}
			}
		}

		public void MutexBark(string groupId, BarkGroupMember member)
		{
			if (string.IsNullOrEmpty(groupId) || member == null || !groups.ContainsKey(groupId))
			{
				return;
			}
			foreach (BarkGroupMember item in groups[groupId])
			{
				if (!(item == member))
				{
					item.CancelBark();
				}
			}
		}
	}
}
