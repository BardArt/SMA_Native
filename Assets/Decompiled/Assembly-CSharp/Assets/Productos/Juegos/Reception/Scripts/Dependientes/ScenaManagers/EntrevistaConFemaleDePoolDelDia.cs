using System;
using Assets.Productos.Juegos.Reception.Scripts.Entrevistas;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets.TValle.Pro.Entrevista.Tiempo.Runtime.Genetica;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.DialogueSystem;
using Assets._ReusableScripts.Globales;
using InterfaceFields;
using UnityEngine;

namespace Assets.Productos.Juegos.Reception.Scripts.Dependientes.ScenaManagers
{
	[Obsolete("", true)]
	public sealed class EntrevistaConFemaleDePoolDelDia : ScenaConFemaleCharFromPoolDelDia, IUsadoListener
	{
		[Header("-> Entrevista Calificable Con Female Character <-")]
		[SerializeField]
		[ConstraintType(typeof(IUsable))]
		private UnityEngine.Object m_door;

		[SerializeField]
		private PanelDeEntrevistaCalificacion m_panelDeCalificacion;

		private UsableCallback m_callback;

		public IUsable door => m_door as IUsable;

		public StringKeyFloatValueDictionary flagScoreAparienciaCurrentFemaleV2 => Singleton<PiscinaDeCampaingActual>.instance.flagScoreAparienciaCurrentFemaleV2;

		public StringKeyFloatValueDictionary flagScorePersonalidadCurrentFemaleV2 => Singleton<PiscinaDeCampaingActual>.instance.flagScorePersonalidadCurrentFemaleV2;

		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
		private static void BeforeJuegoLanzado()
		{
			SceneSingletonV2.Finalizar();
		}

		protected override void OnAwake()
		{
			base.OnAwake();
			if (door == null)
			{
				throw new ArgumentNullException("door", "door null reference.");
			}
			if (m_panelDeCalificacion == null)
			{
				throw new ArgumentNullException("m_panelDeCalificacion", "m_panelDeCalificacion null reference.");
			}
			m_callback = door.gameObject.AddComponent<UsableCallback>();
			m_callback.Init(this);
		}

		protected override void OnDestroyed()
		{
			base.OnDestroyed();
			if ((bool)m_callback)
			{
				UnityEngine.Object.Destroy(m_callback);
			}
		}

		public override void OnUpdateEvent1()
		{
			base.OnUpdateEvent1();
			door.puedeUsarse = m_panelDeCalificacion.isBinded;
		}

		public void CalificarCurrentFemale()
		{
			if (!Singleton<PiscinaDeCampaingActual>.IsInScene)
			{
				Debug.LogError("No se pudo calificar Char: " + base.currentFemaleCharacter.ID_Unico.ToString() + ", por q piscina Campaing no existe", this);
				return;
			}
			Guid iD_Unico = base.currentFemaleCharacter.ID_Unico;
			Singleton<PiscinaDeCampaingActual>.instance.SetFemaleRate(iD_Unico);
		}

		public void CurrentFemaleWasInterviewed()
		{
			if (!Singleton<PiscinaDeCampaingActual>.IsInScene)
			{
				Debug.LogError("No se pudo calificar Char: " + base.currentFemaleCharacter.ID_Unico.ToString() + ", por q piscina Campaing no existe", this);
				return;
			}
			Guid iD_Unico = base.currentFemaleCharacter.ID_Unico;
			Singleton<PiscinaDeCampaingActual>.instance.SetFemaleAsInterviewed(iD_Unico);
		}

		void IUsadoListener.OnUsado(IUsable usado, Transform por)
		{
			if (usado == door)
			{
				Debug.Log("saliendo");
			}
		}

		protected override CustomMonobehaviourBotonConfig Boton4()
		{
			if (flagScoreAparienciaCurrentFemaleV2.Count == 0 || flagScorePersonalidadCurrentFemaleV2.Count == 0)
			{
				return null;
			}
			return new CustomMonobehaviourBotonConfig
			{
				text = "Calificar",
				editorTimeVisible = false,
				confirmar = true
			};
		}

		protected override void OnAplicar4()
		{
			base.OnAplicar4();
			CalificarCurrentFemale();
		}
	}
}
