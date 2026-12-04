using System;
using System.Collections;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets._ReusableScripts.CuchiCuchi;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.ScenaManagers;
using Assets._ReusableScripts.Globales;
using RootMotion;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Assets.TValle.Pro.Entrevista.Runtime.Scenas.Managers
{
	public class ScenaConMainProtagonistaFemenina : ScenaManager<ScenaConMainProtagonistaFemenina>, IInicializable
	{
		[SerializeField]
		private FemaleChar m_character;

		public FemaleChar character => m_character;

		protected override void OnAwake()
		{
			base.OnAwake();
			if (m_character.isAwaken)
			{
				Debug.LogError("no se puede definir la posicion por defecto de female char principal si este ya ha sido Awake, usar el SceneConfigInitializer para llamar este awake antes q el awake del character");
				return;
			}
			Transform transform = Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales.Singleton<GoToScenaManager>.instance.Obtener("Original_GoTo")?.transform;
			if (transform == null)
			{
				Debug.LogError("No se encontro main non player default position");
			}
			else
			{
				m_character.transform.root.position = transform.position;
			}
			m_character.stared += M_character_stared;
		}

		protected override void OnSceneCargada(LoadSceneMode arg1)
		{
			if (m_character == null)
			{
				throw new ArgumentNullException("m_character", "m_character null reference.");
			}
		}

		private void M_character_stared(object sender)
		{
			StartCoroutine(WaitForStartsRutine());
		}

		private IEnumerator WaitForStartsRutine()
		{
			yield return null;
			SolverManager[] solvers = m_character.GetComponentsInChildren<SolverManager>(includeInactive: false);
			bool allStared = false;
			while (m_character?.transform != null && !allStared)
			{
				for (int i = 0; i < solvers.Length; i++)
				{
					allStared = solvers[i]?.esSolverIniciado ?? true;
					if (!allStared)
					{
						break;
					}
				}
				yield return null;
			}
			yield return new WaitForSeconds(0.1f);
			SetRotation();
		}

		private void SetRotation()
		{
			Transform positionAndRotation = Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales.Singleton<GoToScenaManager>.instance.Obtener("Original_GoTo")?.transform;
			m_character.SetPositionAndRotation(positionAndRotation);
		}

		protected override void OnSceneDescargada()
		{
		}
	}
}
