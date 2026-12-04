using Assets.TValle.Pro.Entrevista.Runtime.Actividades;
using Assets._ReusableScripts.CuchiCuchi;
using UnityEngine;

namespace Assets.Productos.Juegos.Reception.Scripts.AutoRatingsProfiles.Behaviours
{
	[RequireComponent(typeof(ActividadConMaleAndFemaleCharacter))]
	public class AutoRatingFemaleLogicAdder : CustomMonobehaviour
	{
		private ActividadConMaleAndFemaleCharacter m_ScenaConFemaleChar;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_ScenaConFemaleChar = GetComponent<ActividadConMaleAndFemaleCharacter>();
		}

		protected override void OnEnableUnityEvent()
		{
			base.OnEnableUnityEvent();
			m_ScenaConFemaleChar.onScenaAndFemaleCharacterLoaded += M_ScenaConFemaleChar_onFemaleLoaded;
		}

		protected override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			if (m_ScenaConFemaleChar != null)
			{
				m_ScenaConFemaleChar.onScenaAndFemaleCharacterLoaded -= M_ScenaConFemaleChar_onFemaleLoaded;
			}
		}

		private void M_ScenaConFemaleChar_onFemaleLoaded(FemaleChar arg1, ActividadConMaleAndFemaleCharacter arg2)
		{
			arg1.transform.GetChildNotNull("AutoRatingLogic").GetComponentNotNull<AutoRatingFemaleLogic>();
		}
	}
}
