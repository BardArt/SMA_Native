using System;
using System.Collections.Generic;
using Assets._ReusableScripts.UI.Interacciones.Donas;
using UnityEngine;

namespace Assets.TValle.IU.Runtime.Interacciones.Donas
{
	[Obsolete("usar el nuevo loader")]
	public abstract class LoaderOpcionesDeDonaBase : CustomMonobehaviour
	{
		private static List<IOpcionesDeDonaProductor> m_temp3 = new List<IOpcionesDeDonaProductor>();

		private static List<IOpcionesDeDonaAcceptProductor> m_temp4 = new List<IOpcionesDeDonaAcceptProductor>();

		public abstract bool isDrawing { get; }

		public abstract DonaDeInteraccionBase dona { get; }

		public abstract void Show();

		public abstract void Hide();

		protected static void LoadFrom(Transform target, List<IOpcionesDeDonaProductor> result)
		{
			try
			{
				target.GetComponents(m_temp3);
				for (int i = 0; i < m_temp3.Count; i++)
				{
					IOpcionesDeDonaProductor opcionesDeDonaProductor = m_temp3[i];
					Behaviour behaviour = opcionesDeDonaProductor as Behaviour;
					if (!(behaviour != null) || behaviour.isActiveAndEnabled)
					{
						result.Add(opcionesDeDonaProductor);
					}
				}
			}
			finally
			{
				m_temp3.Clear();
			}
		}

		protected static void LoadFrom(Transform target, ref IOpcionesDeDonaAcceptProductor result)
		{
			try
			{
				if (result != null)
				{
					return;
				}
				target.GetComponents(m_temp4);
				for (int i = 0; i < m_temp4.Count; i++)
				{
					IOpcionesDeDonaAcceptProductor opcionesDeDonaAcceptProductor = m_temp4[i];
					Behaviour behaviour = opcionesDeDonaAcceptProductor as Behaviour;
					if (!(behaviour != null) || behaviour.isActiveAndEnabled)
					{
						result = opcionesDeDonaAcceptProductor;
						break;
					}
				}
			}
			finally
			{
				m_temp4.Clear();
			}
		}
	}
}
