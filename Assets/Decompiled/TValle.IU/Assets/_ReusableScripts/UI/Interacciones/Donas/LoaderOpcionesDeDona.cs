using System;
using System.Collections.Generic;
using Assets.TValle.IU.Runtime.Interacciones.Donas;
using Assets._ReusableScripts.UI.Drawing.Elementos;
using UnityEngine;

namespace Assets._ReusableScripts.UI.Interacciones.Donas
{
	[Obsolete("usar el nuevo loader")]
	public sealed class LoaderOpcionesDeDona : LoaderOpcionesDeDonaBase
	{
		[SerializeField]
		private BotonElementConValor m_itemPrefab;

		private DonaDeInteraccion m_dona;

		private List<IOpcionesDeDonaProductor> m_temp = new List<IOpcionesDeDonaProductor>();

		private List<DonaDeInteraccionBase.Item> m_temp2 = new List<DonaDeInteraccionBase.Item>();

		private static List<ICheckerIsGreyOut> m_Checkers = new List<ICheckerIsGreyOut>();

		public override bool isDrawing => m_dona.isDrawing;

		public override DonaDeInteraccionBase dona => m_dona;

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			m_dona = DonaDeInteraccion.main;
			if (m_dona == null)
			{
				throw new ArgumentNullException("dona", "dona null reference.");
			}
			if (m_itemPrefab == null)
			{
				throw new ArgumentNullException("m_itemPrefab", "m_itemPrefab null reference.");
			}
		}

		private void Load()
		{
			LoaderOpcionesDeDonaBase.LoadFrom(base.transform, m_temp);
			foreach (Transform item in base.transform)
			{
				LoaderOpcionesDeDonaBase.LoadFrom(item, m_temp);
			}
			foreach (IOpcionesDeDonaProductor item2 in m_temp)
			{
				m_temp2.AddRange(item2.ObtenerItems(this));
			}
		}

		private void UnLoad()
		{
			m_temp.Clear();
			m_temp2.Clear();
		}

		public void OnCheckGreyOut(EsGreyOutEventArgs args, object sender)
		{
			if (args.esGreyOut)
			{
				return;
			}
			try
			{
				base.transform.GetComponents(m_Checkers);
				for (int i = 0; i < m_Checkers.Count; i++)
				{
					if (m_Checkers[i]?.isGreyOut ?? false)
					{
						args.esGreyOut = true;
						return;
					}
				}
				Load();
				args.esGreyOut = m_temp2.Count == 0;
			}
			finally
			{
				m_Checkers.Clear();
				UnLoad();
			}
		}

		public override void Show()
		{
			try
			{
				Load();
				m_dona.Draw(this, m_itemPrefab, m_temp2);
			}
			finally
			{
				UnLoad();
			}
		}

		public override void Hide()
		{
			m_dona.StopDrawing();
		}
	}
}
