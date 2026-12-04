using System;
using System.Collections.Generic;
using Assets.Base.Bones.Runtime.V2.ConstraintsV2.Systemas;
using UnityEngine;

namespace Assets.TValle.BeachGirl.Runtime.Guias
{
	public class CollecionDeGuiasSlaveChildOf : CustomUpdatedMonobehaviourBase
	{
		[Obsolete("", true)]
		private class Estado
		{
			public Vector3 pos;

			public Quaternion rot;

			public Vector3 scal;

			public bool chaged;

			public void Update(Transform target, bool updateValues)
			{
				Vector3 localPosition = target.localPosition;
				Quaternion localRotation = target.localRotation;
				Vector3 localScale = target.localScale;
				try
				{
					if (!ExtendedMonoBehaviour.AlmostEqual(pos, localPosition))
					{
						chaged = true;
					}
					else if (!ExtendedMonoBehaviour.AlmostEqual(rot, localRotation))
					{
						chaged = true;
					}
					else if (!ExtendedMonoBehaviour.AlmostEqual(scal, localScale))
					{
						chaged = true;
					}
					else
					{
						chaged = false;
					}
				}
				finally
				{
					if (updateValues)
					{
						pos = localPosition;
						rot = localRotation;
						scal = localScale;
					}
				}
			}
		}

		[SerializeField]
		private StringKeyUnityValueDictionary m_guiasPorNombre = new StringKeyUnityValueDictionary();

		[SerializeField]
		private StringKeyUnityValueDictionary m_guiasPorNombreDeMaestro = new StringKeyUnityValueDictionary();

		[Obsolete("", true)]
		private Dictionary<Transform, Estado> m_estadoDeGuias = new Dictionary<Transform, Estado>();

		public IReadOnlyDictionary<string, UnityEngine.Object> guiasPorNombreDeSlave => m_guiasPorNombre;

		public IReadOnlyDictionary<string, UnityEngine.Object> guiasPorNombreDeMaestro => m_guiasPorNombreDeMaestro;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
		}

		protected override void OnDestroyUnityEvent(bool quitting)
		{
			base.OnDestroyUnityEvent(quitting);
		}

		[Obsolete("", true)]
		private void Instance_completedCalled(SystemaParaGuiasChildOf obj)
		{
			for (int i = 0; i < m_guiasPorNombre.serializedValues.Count; i++)
			{
				Transform transform = (Transform)m_guiasPorNombre.serializedValues[i];
				m_estadoDeGuias[transform].Update(transform, updateValues: true);
			}
		}

		public void Add(string slaveName, string masterName, Transform guiaTransform)
		{
			try
			{
				m_guiasPorNombre.Add(slaveName, guiaTransform);
				m_guiasPorNombreDeMaestro.Add(masterName, guiaTransform);
			}
			catch (Exception)
			{
				throw;
			}
		}

		[Obsolete("", true)]
		public bool Chaged(Transform guia)
		{
			if (!m_estadoDeGuias.TryGetValue(guia, out var value))
			{
				throw new NotSupportedException();
			}
			return value.chaged;
		}
	}
}
