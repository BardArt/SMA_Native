using System;
using Assets._ReusableScripts.CuchiCuchi.AI;
using Assets._ReusableScripts.CuchiCuchi.Characters.Alteradores.Mapas.Abstracts;
using Assets._ReusableScripts.Globales.Updater;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores
{
	public sealed class AlteradoresDePersonalidadFemenina : AlteradoresAdmin<MapaDeAlteracionesPersonalidadFemeninaBase>
	{
		private Character m_Character;

		private Personalidad m_personalidad;

		protected override GlobalUpdater.UpdateType updateMapaEvent => GlobalUpdater.UpdateType.update1;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_Character = GetComponentInParent<Character>();
			m_personalidad = m_Character.GetComponentInChildren<Personalidad>();
			m_Character.onLoadAI += M_Character_onLoadAI;
		}

		private void M_Character_onLoadAI(Character obj)
		{
			if (!m_personalidad.mapaSonClones)
			{
				Debug.LogException(new InvalidOperationException("para que funcionen las alteraciones de personalidad, los mapas deben ser clones"), this);
			}
			if (m_personalidad.mapaSonClones)
			{
				Instanciar();
			}
		}

		protected override bool PuedeActualizar()
		{
			if (m_Character.isAILoaded)
			{
				return m_personalidad.mapaSonClones;
			}
			return false;
		}

		protected override void ValoresUpdated()
		{
		}

		protected override bool PuedeAñadirAlterador(Alterador alterador)
		{
			return true;
		}

		protected override void SaveMapToFile()
		{
			throw new NotImplementedException();
		}
	}
}
