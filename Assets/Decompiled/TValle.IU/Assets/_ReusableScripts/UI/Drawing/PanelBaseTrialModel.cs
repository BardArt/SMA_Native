using UnityEngine;

namespace Assets._ReusableScripts.UI.Drawing
{
	public abstract class PanelBaseTrialModel<TModelA, TModelB, TModelC> : PanelBase where TModelA : class, new() where TModelB : class, new() where TModelC : class, new()
	{
		[SerializeField]
		protected TModelA m_a = new TModelA();

		[SerializeField]
		protected TModelB m_b = new TModelB();

		[SerializeField]
		protected TModelC m_c = new TModelC();
	}
}
