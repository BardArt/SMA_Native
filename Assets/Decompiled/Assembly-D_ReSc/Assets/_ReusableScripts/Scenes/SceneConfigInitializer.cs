using System.Collections.Generic;
using InterfaceFields;
using UnityEngine;

namespace Assets._ReusableScripts.Scenes
{
	public class SceneConfigInitializer : MonoBehaviour
	{
		[ConstraintType(typeof(IInicializable), true)]
		[SerializeField]
		private List<Object> m_IInicializableObjects = new List<Object>();

		private void Awake()
		{
			foreach (IInicializable iInicializableObject in m_IInicializableObjects)
			{
				iInicializableObject?.Inicializar();
			}
		}
	}
}
