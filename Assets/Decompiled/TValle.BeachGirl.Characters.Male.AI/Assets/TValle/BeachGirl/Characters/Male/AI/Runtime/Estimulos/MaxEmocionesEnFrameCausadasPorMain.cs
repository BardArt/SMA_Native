using System;
using System.Collections.Generic;
using Assets.TValle.BeachGirl.Characters.Male.AI.Runtime.Emociones;
using Assets.TValle.BeachGirl.Characters.Male.AI.Runtime.Estimulos.Abstract;
using Assets._ReusableScripts.CuchiCuchi;
using Assets._ReusableScripts.CuchiCuchi.AI.Emociones;

namespace Assets.TValle.BeachGirl.Characters.Male.AI.Runtime.Estimulos
{
	[Obsolete("reemplazado por memoria de interacciones", true)]
	public class MaxEmocionesEnFrameCausadasPorMain : EstimulosEnFrameMaleDependientesDeFemales
	{
		private List<Rage> m_rages = new List<Rage>();

		private List<Dolor> m_pains = new List<Dolor>();

		private List<Decepcion> m_decepcions = new List<Decepcion>();

		private List<Placer> m_placeres = new List<Placer>();

		private List<Fear> m_miedos = new List<Fear>();

		protected override void OnFemalesUpdated(IReadOnlyList<Character> femaleCharacters)
		{
			m_rages.Clear();
			m_pains.Clear();
			m_decepcions.Clear();
			m_placeres.Clear();
			m_miedos.Clear();
			for (int i = 0; i < femaleCharacters.Count; i++)
			{
				Character character = femaleCharacters[i];
				if (!(character == null))
				{
					Rage componentInChildren = character.GetComponentInChildren<Rage>();
					if (componentInChildren != null)
					{
						m_rages.Add(componentInChildren);
					}
					Dolor componentInChildren2 = character.GetComponentInChildren<Dolor>();
					if (componentInChildren2 != null)
					{
						m_pains.Add(componentInChildren2);
					}
					Decepcion componentInChildren3 = character.GetComponentInChildren<Decepcion>();
					if (componentInChildren3 != null)
					{
						m_decepcions.Add(componentInChildren3);
					}
					Placer componentInChildren4 = character.GetComponentInChildren<Placer>();
					if (componentInChildren4 != null)
					{
						m_placeres.Add(componentInChildren4);
					}
					Fear componentInChildren5 = character.GetComponentInChildren<Fear>();
					if (componentInChildren5 != null)
					{
						m_miedos.Add(componentInChildren5);
					}
				}
			}
		}

		protected override void UpdateEstimulos(EmocionesMasculinas emos)
		{
			for (int i = 0; i < m_rages.Count; i++)
			{
				Rage rage = m_rages[i];
				if (rage.currentFrameIsValueAtMax)
				{
					base.characterMemoria.RegistrarEmocionMax(rage);
				}
			}
			for (int j = 0; j < m_pains.Count; j++)
			{
				Dolor dolor = m_pains[j];
				if (dolor.currentFrameIsValueAtMax)
				{
					base.characterMemoria.RegistrarEmocionMax(dolor);
				}
			}
			for (int k = 0; k < m_decepcions.Count; k++)
			{
				Decepcion decepcion = m_decepcions[k];
				if (decepcion.currentFrameIsValueAtMax)
				{
					base.characterMemoria.RegistrarEmocionMax(decepcion);
				}
			}
			for (int l = 0; l < m_placeres.Count; l++)
			{
				Placer placer = m_placeres[l];
				if (placer.currentFrameIsValueAtMax)
				{
					base.characterMemoria.RegistrarEmocionMax(placer);
				}
			}
			for (int m = 0; m < m_miedos.Count; m++)
			{
				Fear fear = m_miedos[m];
				if (fear.currentFrameIsValueAtMax)
				{
					base.characterMemoria.RegistrarEmocionMax(fear);
				}
			}
		}
	}
}
