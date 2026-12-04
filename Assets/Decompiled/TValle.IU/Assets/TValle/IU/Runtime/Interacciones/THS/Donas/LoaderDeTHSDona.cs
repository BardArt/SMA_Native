using System;
using System.Collections.Generic;
using Assets._ReusableScripts.UI;
using Assets._ReusableScripts.UI.Interacciones.Donas;
using InterfaceFields;
using UnityEngine;

namespace Assets.TValle.IU.Runtime.Interacciones.THS.Donas
{
	public class LoaderDeTHSDona : CustomMonobehaviour, IModeloDeTHSDonaProductor
	{
		public string aceptarText = "Accept";

		[ConstraintType(typeof(IModeloDeTHSDonaProductor), false)]
		[SerializeField]
		private UnityEngine.Object m_previus;

		public THSDonaController.CurrentUserData.Config config = new THSDonaController.CurrentUserData.Config();

		private HashSetList<IModeloDeTHSDonaProductorDeItemInfo> m_inyected = new HashSetList<IModeloDeTHSDonaProductorDeItemInfo>();

		private List<IModeloDeTHSDonaProductorDeItemInfo> m_temp = new List<IModeloDeTHSDonaProductorDeItemInfo>();

		private int m_temp2;

		private static List<ICheckerIsGreyOut> m_Checkers = new List<ICheckerIsGreyOut>();

		private static List<IModeloDeTHSDonaProductorDeItemInfo> m_temp3 = new List<IModeloDeTHSDonaProductorDeItemInfo>();

		public IModeloDeTHSDonaProductor previus
		{
			get
			{
				return m_previus as IModeloDeTHSDonaProductor;
			}
			private set
			{
				m_previus = value as UnityEngine.Object;
			}
		}

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
		}

		public THSDonaController.CurrentUserData ObtenerModelo()
		{
			Load();
			try
			{
				THSDonaController.OnEventoSimpleHandler onEventoSimpleHandler = null;
				THSDonaController.OnEventoSimpleHandler onEventoSimpleHandler2 = null;
				THSDonaController.OnEventoSimpleHandler onEventoSimpleHandler3 = null;
				THSDonaController.OnEventoSimpleHandler onEventoSimpleHandler4 = delegate
				{
					GoBack();
				};
				List<THSDonaController.RadialItemData> list = new List<THSDonaController.RadialItemData>();
				THSDonaController.CurrentUserData currentUserData = new THSDonaController.CurrentUserData();
				currentUserData.user = this;
				currentUserData.config = config;
				currentUserData.aceptarText = aceptarText.GetLocalizedText();
				for (int num = 0; num < m_temp.Count; num++)
				{
					THSDonaController.OnEventoSimpleHandler onShowed;
					THSDonaController.OnEventoSimpleHandler onClosed;
					THSDonaController.OnEventoSimpleHandler onAceptar;
					THSDonaController.OnEventoSimpleHandler onGoBack;
					List<THSDonaController.RadialItemData> collection = m_temp[num].ObtenerModelos(out onShowed, out onClosed, out onAceptar, out onGoBack, this);
					if (onShowed != null)
					{
						onEventoSimpleHandler = (THSDonaController.OnEventoSimpleHandler)Delegate.Combine(onEventoSimpleHandler, onShowed);
					}
					if (onClosed != null)
					{
						onEventoSimpleHandler2 = (THSDonaController.OnEventoSimpleHandler)Delegate.Combine(onEventoSimpleHandler2, onClosed);
					}
					if (onAceptar != null)
					{
						onEventoSimpleHandler3 = (THSDonaController.OnEventoSimpleHandler)Delegate.Combine(onEventoSimpleHandler3, onAceptar);
					}
					if (onGoBack != null)
					{
						onEventoSimpleHandler4 = (THSDonaController.OnEventoSimpleHandler)Delegate.Combine(onEventoSimpleHandler4, onShowed);
					}
					list.AddRange(collection);
				}
				currentUserData.onShowed = onEventoSimpleHandler;
				currentUserData.onClosed = onEventoSimpleHandler2;
				currentUserData.onAceptar = onEventoSimpleHandler3;
				currentUserData.onGoBack = onEventoSimpleHandler4;
				currentUserData.radialItemsData = list;
				return currentUserData;
			}
			finally
			{
				UnLoad();
			}
		}

		public void DrawFromSelection(THSDonaController.CurrentUserData userData, THSDonaController dona, THSDonaController.RadialItemData itemData, object sender)
		{
			IModeloDeTHSDonaProductor modeloDeTHSDonaProductor = userData?.user as IModeloDeTHSDonaProductor;
			if (modeloDeTHSDonaProductor == null)
			{
				Debug.LogError("current user no es loader, no sera compatible con go back", this);
			}
			Draw(modeloDeTHSDonaProductor);
		}

		public bool Draw(IModeloDeTHSDonaProductor Previus)
		{
			if (THSDonaController.instance.enUso)
			{
				THSDonaController.instance.StopDrawing();
			}
			THSDonaController.CurrentUserData currentUserData = ObtenerModelo();
			if (currentUserData == null || currentUserData.radialItemsData.Count == 0)
			{
				return false;
			}
			previus = Previus;
			try
			{
				THSDonaController.instance.Draw(currentUserData);
				return true;
			}
			catch (Exception exception)
			{
				Debug.LogException(exception);
				GoBack();
				return false;
			}
		}

		public void Close()
		{
			THSDonaController.instance.StopDrawing();
		}

		public void GoBack()
		{
			if (previus == null)
			{
				Close();
			}
			else
			{
				previus.Draw(previus.previus);
			}
		}

		public void Inyect(IModeloDeTHSDonaProductorDeItemInfo modelo)
		{
			m_inyected.Add(modelo);
		}

		public void UnInyect(IModeloDeTHSDonaProductorDeItemInfo modelo)
		{
			m_inyected.Remove(modelo);
		}

		private void Load()
		{
			if (m_inyected.Count > 0)
			{
				m_temp.AddRange(m_inyected);
				m_temp2 += m_inyected.Count;
			}
			LoadFrom(base.transform, m_temp);
			foreach (Transform item in base.transform)
			{
				LoadFrom(item, m_temp);
			}
			m_temp2 += m_temp.Count;
		}

		private void UnLoad()
		{
			m_temp.Clear();
			m_temp2 = 0;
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
				args.esGreyOut = m_temp2 <= 0;
			}
			finally
			{
				m_Checkers.Clear();
				UnLoad();
			}
		}

		protected static void LoadFrom(Transform target, List<IModeloDeTHSDonaProductorDeItemInfo> result)
		{
			try
			{
				target.GetComponents(m_temp3);
				for (int i = 0; i < m_temp3.Count; i++)
				{
					IModeloDeTHSDonaProductorDeItemInfo modeloDeTHSDonaProductorDeItemInfo = m_temp3[i];
					Behaviour behaviour = modeloDeTHSDonaProductorDeItemInfo as Behaviour;
					if (!(behaviour != null) || behaviour.isActiveAndEnabled)
					{
						result.Add(modeloDeTHSDonaProductorDeItemInfo);
					}
				}
			}
			finally
			{
				m_temp3.Clear();
			}
		}
	}
}
