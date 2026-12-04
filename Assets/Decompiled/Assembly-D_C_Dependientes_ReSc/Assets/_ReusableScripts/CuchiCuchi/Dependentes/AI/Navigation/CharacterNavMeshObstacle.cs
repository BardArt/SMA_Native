using System.Collections;
using UnityEngine;
using UnityEngine.AI;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Ai.Navigation
{
	[RequireComponent(typeof(NavMeshObstacle))]
	public class CharacterNavMeshObstacle : CustomMonobehaviour
	{
		private NavMeshObstacle m_NavMeshObstacle;

		private CoroutineCapsule m_updateRutina;

		private float m_defRadius;

		private ICharacter m_Character;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_Character = this.GetComponentEnRoot<ICharacter>();
			m_NavMeshObstacle = GetComponent<NavMeshObstacle>();
			m_defRadius = m_NavMeshObstacle.radius;
			m_updateRutina = new CoroutineCapsule(Rutine(), this, new CoroutineCapsuleConfig
			{
				autoRestart = true,
				autoStart = true
			});
		}

		private IEnumerator Rutine()
		{
			WaitForSeconds w = new WaitForSeconds(2f);
			while (true)
			{
				yield return w;
				float estatura = m_Character.estatura;
				float escala = m_Character.escala;
				m_NavMeshObstacle.radius = m_defRadius * escala;
				m_NavMeshObstacle.center = new Vector3(0f, estatura * 0.5f, 0f);
				m_NavMeshObstacle.height = estatura;
			}
		}
	}
}
