using System.Collections.Generic;
using Assets._ReusableScripts.CuchiCuchi.Dialogos.Objetos;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dialogos.Genericos.Objetos
{
	[CreateAssetMenu(fileName = "CapsulaDummyDeDialogosGenericos", menuName = "Objetos/Dialogos/Genericos/Capsula Dummy De Dialogos Genericos")]
	public class CapsulaDummyDeDialogosGenericos : EnvolturaCondicionalDeGrupoDeDialogos
	{
		[SerializeField]
		[CoolArrayItem]
		private DummyHoderDeDialogosGenericos[] m_dummies;

		public override IReadOnlyList<IHolderDeCollecionDeDialogoInfo> grupos => m_dummies;

		public override bool IsValid()
		{
			for (int i = 0; i < m_dummies.Length; i++)
			{
				if (!m_dummies[i].IsValid())
				{
					return false;
				}
			}
			return m_dummies.Length != 0;
		}
	}
}
