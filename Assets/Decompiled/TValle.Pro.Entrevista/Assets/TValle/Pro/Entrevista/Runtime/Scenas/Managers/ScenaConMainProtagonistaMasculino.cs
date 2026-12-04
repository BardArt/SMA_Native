using System;
using System.Collections;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets._ReusableScripts;
using Assets._ReusableScripts.CuchiCuchi;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.ScenaManagers;
using Assets._ReusableScripts.Globales;
using RootMotion;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Assets.TValle.Pro.Entrevista.Runtime.Scenas.Managers
{
	public class ScenaConMainProtagonistaMasculino : ScenaManager<ScenaConMainProtagonistaMasculino>, IInicializable
	{
		[SerializeField]
		private MaleChar m_character;

		public MaleChar character => m_character;

		protected override void OnAwake()
		{
			base.OnAwake();
			if (m_character.isAwaken)
			{
				Debug.LogError("no se puede definir la posicion por defecto de jugador principal si este ya ha sido Awake, usar el SceneConfigInitializer para llamar este awake antes q el awake del character");
				return;
			}
			Transform transform = Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales.Singleton<GoToScenaManager>.instance.Obtener("MainOriginal_GoTo")?.transform;
			if (transform == null)
			{
				Debug.LogError("No se encontro main player default position");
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
			m_character.Bind(Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales.Singleton<ConfiguracionGeneralUsuario>.instance.playerName, Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales.Singleton<ConfiguracionGeneralUsuario>.instance.playerName, string.Empty, Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales.Singleton<CollecionDeCharacteresIDs>.instance.mainID.ToGuid());
		}

		private void M_character_stared(object sender)
		{
			StartCoroutine(WaitForStartsRutine());
		}

		private IEnumerator WaitForStartsRutine()
		{
			yield return null;
			Penetrador[] penetrators = m_character.GetComponentsInChildren<Penetrador>(includeInactive: true);
			bool allStared = false;
			while (m_character?.transform != null && !allStared)
			{
				for (int i = 0; i < penetrators.Length; i++)
				{
					allStared = penetrators[i]?.isStared ?? true;
					if (!allStared)
					{
						break;
					}
				}
				yield return null;
			}
			SolverManager[] solvers = m_character.GetComponentsInChildren<SolverManager>(includeInactive: false);
			allStared = false;
			while (m_character?.transform != null && !allStared)
			{
				for (int j = 0; j < solvers.Length; j++)
				{
					allStared = solvers[j]?.esSolverIniciado ?? true;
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
			Transform positionAndRotation = Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales.Singleton<GoToScenaManager>.instance.Obtener("MainOriginal_GoTo")?.transform;
			m_character.SetPositionAndRotation(positionAndRotation);
		}

		protected override void OnSceneDescargada()
		{
		}
	}
}
