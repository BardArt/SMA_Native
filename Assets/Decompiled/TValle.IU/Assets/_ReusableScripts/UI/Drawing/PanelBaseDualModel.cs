using System;
using UnityEngine;

namespace Assets._ReusableScripts.UI.Drawing
{
	public abstract class PanelBaseDualModel : PanelBase
	{
		[SerializeReference]
		protected object m_a;

		[SerializeReference]
		protected object m_b;

		private Func<int> m_selector;

		public void InstantiateModelA<TModel>() where TModel : class, new()
		{
			m_a = new TModel();
		}

		public void InstantiateModelB<TModel>() where TModel : class, new()
		{
			m_b = new TModel();
		}

		public void SetModelA(object Model)
		{
			m_a = Model;
		}

		public void SetModelB(object Model)
		{
			m_b = Model;
		}

		public void SetSelector(Func<int> selector)
		{
			m_selector = selector;
		}

		protected override object ObtenerModeloAUsar(bool esParaDibujar)
		{
			int num = m_selector();
			return num switch
			{
				0 => m_a, 
				1 => m_b, 
				_ => throw new ArgumentOutOfRangeException(num.ToString()), 
			};
		}
	}
	public abstract class PanelBaseDualModel<TModelA, TModelB> : PanelBase where TModelA : class, new() where TModelB : class, new()
	{
		[SerializeField]
		protected TModelA m_a = new TModelA();

		[SerializeField]
		protected TModelB m_b = new TModelB();
	}
}
