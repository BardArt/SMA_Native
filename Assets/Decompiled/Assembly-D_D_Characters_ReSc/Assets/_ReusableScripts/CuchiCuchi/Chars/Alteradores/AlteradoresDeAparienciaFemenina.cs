using System;
using Assets.TValle.BeachGirl.MapasDeAlteradores.Runtime;
using Assets._ReusableScripts.CuchiCuchi.Characters.Alteradores.Mapas.Abstracts;
using Assets._ReusableScripts.CuchiCuchi.Skins;
using Assets._ReusableScripts.Globales.Updater;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores
{
	public sealed class AlteradoresDeAparienciaFemenina : AlteradoresAdmin<MapaDeAlteracionesAparienciaFemeninaBase>
	{
		public bool alertarSobreAlteradoresNoPresentes = true;

		private Character m_Character;

		private ArmatureSkins m_skins;

		protected override GlobalUpdater.UpdateType updateMapaEvent => GlobalUpdater.UpdateType.update1;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_Character = GetComponentInParent<Character>();
			m_Character.onLoadApareienciaFisica += Charr_onLoadApareienciaFisica;
			m_skins = m_Character.GetComponentInChildren<ArmatureSkins>();
			if (m_skins == null)
			{
				throw new ArgumentNullException("someObject", "someObject null reference.");
			}
		}

		private void Charr_onLoadApareienciaFisica(ICharacter obj)
		{
			Instanciar();
			if (!alertarSobreAlteradoresNoPresentes)
			{
				return;
			}
			string[] nombres = DiccionarioDeStrings<DiccionarioDeNombresDeAlteradoresFemeninos>.nombres;
			foreach (string text in nombres)
			{
				if (!m_dicc.ContainsKey(text))
				{
					Debug.LogWarning("Character femenino: " + m_Character.bodyAnimator.name + ", no tiene alterador: " + text);
				}
			}
		}

		protected override bool PuedeActualizar()
		{
			return m_Character.apareienciaFisicaLoaded;
		}

		protected override void ValoresUpdated()
		{
		}

		protected override bool PuedeAñadirAlterador(Alterador alterador)
		{
			if (!DiccionarioDeStrings<DiccionarioDeNombresDeAlteradoresFemeninos>.nombresSet.Contains(alterador.nombre))
			{
				Debug.LogError("Alterador con nombre: " + alterador.nombre + ". no existe en dicconario", this);
				return false;
			}
			return true;
		}

		protected override void SaveMapToFile()
		{
		}
	}
}
