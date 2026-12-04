using System;
using RootMotion.FinalIK;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.FinalIk.Interacciones
{
	[RequireComponent(typeof(InteractionSystem))]
	public class InteractionSystemTestGUIV2 : MonoBehaviour
	{
		[Serializable]
		public class Test
		{
			public InteractionObject interactionObject;

			public FullBodyBipedEffector effector;
		}

		private InteractionSystem interactionSystem;

		[SerializeField]
		private Test[] m_Tests;

		private void Awake()
		{
			interactionSystem = GetComponent<InteractionSystem>();
		}

		private void OnGUI()
		{
			if (interactionSystem == null)
			{
				return;
			}
			Test[] tests = m_Tests;
			foreach (Test test in tests)
			{
				if (test.interactionObject == null)
				{
					continue;
				}
				if (!interactionSystem.IsPaused(test.effector))
				{
					if (GUILayout.Button("Start Interaction With " + test.interactionObject.name))
					{
						interactionSystem.StartInteraction(test.effector, test.interactionObject, interrupt: false);
					}
				}
				else if (GUILayout.Button("Resume Interaction With " + test.interactionObject.name))
				{
					interactionSystem.ResumeInteraction(test.effector);
				}
				GUILayout.Space(10f);
			}
		}
	}
}
