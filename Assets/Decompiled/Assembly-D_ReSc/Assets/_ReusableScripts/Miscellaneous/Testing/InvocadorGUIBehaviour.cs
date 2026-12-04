using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

namespace Assets._ReusableScripts.Miscellaneous.Testing
{
	public class InvocadorGUIBehaviour : CustomUpdatedMonobehaviourBase
	{
		public List<UnityEvent> eventos;

		private void OnGUI()
		{
			for (int i = 0; i < eventos.Count; i++)
			{
				UnityEvent unityEvent = eventos[i];
				GUILayout.Space(10f);
				if (unityEvent != null && GUILayout.Button("Ivokar " + i))
				{
					unityEvent.Invoke();
				}
			}
		}
	}
}
