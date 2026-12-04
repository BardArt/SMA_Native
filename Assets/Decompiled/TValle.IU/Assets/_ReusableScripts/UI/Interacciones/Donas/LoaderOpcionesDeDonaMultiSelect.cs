using System;
using System.Collections.Generic;
using Assets.TValle.IU.Runtime.Drawing.Elementos;
using Assets.TValle.IU.Runtime.Interacciones.Donas;
using Assets._ReusableScripts.UI.Drawing.Elementos;
using UnityEngine;

namespace Assets._ReusableScripts.UI.Interacciones.Donas
{
	[Obsolete("usar el nuevo loader")]
	public sealed class LoaderOpcionesDeDonaMultiSelect : LoaderOpcionesDeDonaBase
	{
		[SerializeField]
		private ToggleElementSinDescripcion m_itemPrefab;

		[SerializeField]
		private BotonElementConValor m_aceptarPrefab;

		private DonaDeInteraccionMultiSelect m_dona;

		private IOpcionesDeDonaAcceptProductor m_tempAcceptar;

		private DonaDeInteraccionBase.Item m_tempAcceptarConfig;

		private List<IOpcionesDeDonaProductor> m_temp = new List<IOpcionesDeDonaProductor>();

		private List<DonaDeInteraccionBase.Item> m_temp2 = new List<DonaDeInteraccionBase.Item>();

		private static List<ICheckerIsGreyOut> m_Checkers = new List<ICheckerIsGreyOut>();

		public override bool isDrawing => m_dona.isDrawing;

		public override DonaDeInteraccionBase dona => m_dona;

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			m_dona = DonaDeInteraccionMultiSelect.main;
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
			LoaderOpcionesDeDonaBase.LoadFrom(base.transform, ref m_tempAcceptar);
			if (m_tempAcceptar == null)
			{
				foreach (Transform item3 in base.transform)
				{
					LoaderOpcionesDeDonaBase.LoadFrom(item3, ref m_tempAcceptar);
				}
			}
			m_tempAcceptarConfig = m_tempAcceptar?.ObtenerItem(this);
		}

		private void UnLoad()
		{
			m_tempAcceptar = null;
			m_tempAcceptarConfig = null;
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
				if (m_tempAcceptarConfig != null)
				{
					m_dona.DrawAceptar(this, m_aceptarPrefab, m_tempAcceptarConfig);
				}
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
