using System.Collections.Generic;
using Assets._ReusableScripts.CuchiCuchi.AI.Dialogos.Objetos.Clases;
using Assets._ReusableScripts.CuchiCuchi.Dialogos;
using Assets._ReusableScripts.CuchiCuchi.Dialogos.Genericos.Objetos;
using Assets._ReusableScripts.CuchiCuchi.Dialogos.Globales.Abstracts;
using Assets._ReusableScripts.CuchiCuchi.Dialogos.Objetos;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.AI.Dialogos.Objetos.Genericos
{
	[CreateAssetMenu(fileName = "CapsulaConCondicionesParaDialogosGenericos", menuName = "Objetos/Dialogos/Genericos/Capsula Con Condiciones Para Dialogos Genericos")]
	public class CapsulaConCondicionesParaDialogosGenericos : EnvolturaCondicionalDeGrupoDeDialogos, IDialogosDePersonalidadesPuntajeCalculador
	{
		[SerializeField]
		[CoolArrayItem]
		private DummyHoderDeDialogosGenericos[] m_dummies;

		public CondicionesDeEvolturaCondicional condiciones = new CondicionesDeEvolturaCondicional();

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

		public float Calcular(object arg)
		{
			return condiciones.Puntaje(arg as ICalculoDeEstimulo);
		}
	}
}
