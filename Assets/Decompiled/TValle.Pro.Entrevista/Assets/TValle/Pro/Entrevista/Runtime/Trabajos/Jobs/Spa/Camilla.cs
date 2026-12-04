using System.Collections.Generic;
using System.Linq;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.ScenaManagers.GoTo;
using UnityEngine;

namespace Assets.TValle.Pro.Entrevista.Runtime.Trabajos.Jobs.Spa
{
	public class Camilla : CustomMonobehaviour
	{
		[SerializeField]
		private string m_id;

		[ReadOnlyUI]
		[SerializeField]
		private GoToTarget[] m_gotos;

		private Dictionary<string, GoToTarget> m_gotoDeID;

		public string id => m_id;

		public IReadOnlyList<GoToTarget> gotos => m_gotos;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_gotos = GetComponentsInChildren<GoToTarget>();
			m_gotoDeID = m_gotos.ToDictionary((GoToTarget g) => g.data.Id);
		}

		public GoToTarget GetGoTo(string id)
		{
			if (m_gotoDeID.TryGetValue(id, out var value))
			{
				return value;
			}
			return null;
		}
	}
}
