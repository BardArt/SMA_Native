using System;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Controllers.Interacciones.Testing
{
	[RequireComponent(typeof(Interaccion))]
	public sealed class InteraccionInterfaceActivadorTESTING : CustomUpdatedMonobehaviourBase
	{
		public float time = -1f;

		public float space = 30f;

		private Interaccion m_interaccion;

		private string detenerLabel;

		private string ejecutarLabel;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_interaccion = GetComponent<Interaccion>();
			if (m_interaccion == null)
			{
				throw new ArgumentNullException("m_interaccion", "m_interaccion null reference.");
			}
			detenerLabel = "Detener Interaccion " + m_interaccion.name;
			ejecutarLabel = "Ejecutar Interaccion " + m_interaccion.name + " por " + time + " segundos";
		}

		private void OnGUI()
		{
			if (!base.isActiveAndEnabled)
			{
				return;
			}
			GUILayout.Space(space);
			if (m_interaccion.algunaEstaEjecutandose)
			{
				if (GUILayout.Button(detenerLabel))
				{
					m_interaccion.Detener();
				}
			}
			else if (GUILayout.Button(ejecutarLabel))
			{
				m_interaccion.Ejecutar(int.MaxValue, time, ControllerPrioridadConfig.prioridad, 1f, 1f, usarTransicionEntreInteracionesEnMismoLayerSiDisponible: false);
			}
		}
	}
}
