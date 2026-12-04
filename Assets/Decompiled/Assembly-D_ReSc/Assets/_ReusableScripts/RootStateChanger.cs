using System;
using Assets._ReusableScripts.Miscellaneous.TransformsEstados;
using UnityEngine;

namespace Assets._ReusableScripts
{
	public class RootStateChanger : AplicableBehaviour
	{
		[SerializeField]
		private Transform m_rootSegundarioCrearDesde;

		[SerializeField]
		private HerarquiaEstado m_inicial = new HerarquiaEstado();

		[SerializeField]
		private HerarquiaEstado m_segundario = new HerarquiaEstado();

		public HerarquiaEstado inicial => m_inicial;

		public HerarquiaEstado segundario => m_segundario;

		protected sealed override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_inicial.CrearDe(base.transform);
		}

		public void LoadInicial()
		{
			m_inicial.Load();
		}

		public void LoadSegundario()
		{
			m_segundario.Load();
		}

		public void CrearSegundarioCrearDesde()
		{
			if (m_rootSegundarioCrearDesde == null)
			{
				throw new ArgumentNullException("m_rootSegundarioCrearDesde", "m_rootSegundarioCrearDesde null reference.");
			}
			if (m_rootSegundarioCrearDesde == base.transform)
			{
				m_segundario.CrearDe(base.transform);
			}
			else
			{
				m_segundario.CrearDe(m_rootSegundarioCrearDesde, base.transform);
			}
			m_rootSegundarioCrearDesde = null;
		}

		protected sealed override CustomMonobehaviourBotonConfig Boton2()
		{
			return new CustomMonobehaviourBotonConfig
			{
				text = "Crear Estado Segundario",
				playTimeVisible = false
			};
		}

		protected sealed override void OnAplicar2()
		{
			base.OnAplicar2();
			CrearSegundarioCrearDesde();
		}

		protected sealed override CustomMonobehaviourBotonConfig Boton3()
		{
			return new CustomMonobehaviourBotonConfig
			{
				text = "Load Inicial",
				editorTimeVisible = false
			};
		}

		protected sealed override void OnAplicar3()
		{
			base.OnAplicar3();
			LoadInicial();
		}

		protected sealed override CustomMonobehaviourBotonConfig Boton4()
		{
			return new CustomMonobehaviourBotonConfig
			{
				text = "Load Segundario",
				editorTimeVisible = false
			};
		}

		protected sealed override void OnAplicar4()
		{
			base.OnAplicar4();
			LoadSegundario();
		}
	}
}
