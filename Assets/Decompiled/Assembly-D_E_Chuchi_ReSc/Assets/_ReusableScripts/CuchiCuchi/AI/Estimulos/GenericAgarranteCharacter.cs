using System.Collections.Generic;
using System.Linq;
using Assets._ReusableScripts.CuchiCuchi.AI.Estimulos.ObjetosEstimulantes;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.AI.Estimulos
{
	[RequireComponent(typeof(Character))]
	public class GenericAgarranteCharacter : CustomMonobehaviour, IAgarranteCharacter
	{
		[ReadOnlyUI]
		[SerializeField]
		private AgarranteObjeto[] m_agarrantes;

		[ReadOnlyUI]
		[SerializeField]
		private bool m_listoParaAgarrar;

		private Character m_Character;

		public Character character => m_Character;

		public IReadOnlyList<AgarranteObjeto> agarrantes => m_agarrantes;

		public bool listoParaAgarrar => m_listoParaAgarrar;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_Character = GetComponent<Character>();
		}

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			m_agarrantes = GetComponentsInChildren<AgarranteObjeto>();
			m_agarrantes.ForEach(delegate(AgarranteObjeto a)
			{
				a.Init(this);
			});
			m_listoParaAgarrar = m_agarrantes.Length != 0;
		}

		public bool ListoParaAgarrarCon(AgarranteObjeto agarrante)
		{
			if (listoParaAgarrar && !agarrante.sosteniendo)
			{
				return agarrantes.Contains(agarrante);
			}
			return false;
		}
	}
}
