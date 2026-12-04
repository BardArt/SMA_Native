using System;
using Assets.TValle.IU.Runtime.Drawing.CurriculumVitae.Modelos;
using Assets.TValle.IU.Runtime.Drawing.CurriculumVitae.Paneles;
using Assets.TValle.Pro.Entrevista.Runtime.General.Memoria;
using Assets._ReusableScripts;
using Assets._ReusableScripts.CuchiCuchi;
using Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores;
using Assets._ReusableScripts.Globales;
using Assets._ReusableScripts.UI.Drawing;
using UnityEngine;

namespace Assets.TValle.Pro.Entrevista.Runtime.General.UI
{
	[RequireComponent(typeof(MaleInfoPanel))]
	public class SMAMaleInfoPanelDataLoader : CustomMonobehaviour
	{
		private MaleInfoPanel m_panel;

		public MaleInfoPanel panel => m_panel;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_panel = GetComponent<MaleInfoPanel>();
			m_panel.loading += M_panel_loading;
			m_panel.load += M_panel_load;
			m_panel.onAction += M_panel_onAction;
			m_panel.clearing += M_panel_clearing;
		}

		private void M_panel_loading(ref MaleInfoModelo modelo, MaleInfoPanel sender)
		{
		}

		private void M_panel_load(ref MaleInfoModelo modelo, MaleInfoPanel sender)
		{
			LoadInfoToPanel(panel?.target as MaleChar, modelo);
		}

		public static void LoadInfoToPanel(MaleChar character, MaleInfoModelo modelo)
		{
			if (character == null)
			{
				throw new ArgumentNullException("character", "character null reference.");
			}
			modelo.accion1ConfirmacionPregunta = null;
			AlteradoresDeCharacterMasculino componentInChildren = character.GetComponentInChildren<AlteradoresDeCharacterMasculino>();
			Penis componentInChildren2 = character.GetComponentInChildren<Penis>();
			if (componentInChildren == null)
			{
				throw new ArgumentNullException("AlteradoresDeCharacterMasculino", "AlteradoresDeCharacterMasculino null reference.");
			}
			if (componentInChildren2 == null)
			{
				throw new ArgumentNullException("Penis", "Penis null reference.");
			}
			float num = MemoriaDeSMAModelosFemeninas.TryGetModelingExpNotModified(GlobalSingletonV2<MemoriaJson>.instance, character.ID_UnicoString, 0f);
			modelo.modelLvl = new LevelParData(10, num / 10f, new string[1] { "Better salaries and commissions are negotiable at higher levels, and there is a higher chance that a model will be referred to another agency.".GetLocalizedText() });
			modelo.height = Mathf.RoundToInt(character.estatura * 100f) + " cm";
			float value = (componentInChildren.alteradorDeFatValor * 0.9f + componentInChildren.alteradorDeMuscleValor * 0.1f - componentInChildren.alteradorDeThinValor * 0.6f) / 100f;
			float t = MathfExtension.InverseLerpConMedio(-0.6f, 0f, 1f, value);
			float num2 = character.estatura * (character.estatura / 2f) * (character.estatura / 4f) * MathfExtension.LerpConMedio(0.6f, 1f, 3f, t);
			modelo.weight = (num2 * 100f).ToString("F1") + " kg";
			float value2 = (componentInChildren.alteradorDeFatValor * 3f - componentInChildren.alteradorDeMuscleValor * 0.1f - componentInChildren.alteradorDeThinValor * 1.15f) / 100f;
			float t2 = MathfExtension.InverseLerpConMedio(-1.25f, 0f, 3f, value2);
			modelo.bodyfat = (14f * MathfExtension.LerpConMedio(0.2f, 1f, 4f, t2)).ToString("F1") + " %";
			modelo.name = character.nombre;
			modelo.lastName = character.apellido;
			modelo.age = Mathf.FloorToInt(Mathf.Lerp(28f, 75f, (componentInChildren.alteradorDeOldValor / 100f).InPow(3f))).ToString();
			modelo.sex = "Male";
			modelo.currentLength = (componentInChildren2.worldLength * 100f).ToString("F1") + " cm";
			modelo.currentGirth = (componentInChildren2.worldMaxWidth * 100f).ToString("F1") + " cm";
		}

		private void M_panel_onAction(int actionIndex, MaleInfoModelo modelo, MaleInfoPanel sender)
		{
			if (actionIndex == 1)
			{
				throw new InvalidOperationException();
			}
		}

		private void M_panel_clearing(ref MaleInfoModelo modelo, MaleInfoPanel sender)
		{
		}
	}
}
