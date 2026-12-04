using UnityEngine;

namespace Assets._ReusableScripts.UI.Drawing
{
	public abstract class PanelBaseQuadModel<TModelA, TModelB, TModelC, TModelD> : PanelBase where TModelA : class, new() where TModelB : class, new() where TModelC : class, new() where TModelD : class, new()
	{
		[SerializeField]
		protected TModelA m_a = new TModelA();

		[SerializeField]
		protected TModelB m_b = new TModelB();

		[SerializeField]
		protected TModelC m_c = new TModelC();

		[SerializeField]
		protected TModelD m_d = new TModelD();
	}
}
