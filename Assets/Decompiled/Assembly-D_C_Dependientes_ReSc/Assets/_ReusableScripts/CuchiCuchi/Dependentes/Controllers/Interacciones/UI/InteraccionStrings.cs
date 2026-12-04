using System;
using InterfaceFields;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Controllers.Interacciones.UI
{
	[RequireComponent(typeof(Interaccion))]
	public sealed class InteraccionStrings : CustomUpdatedMonobehaviourBase
	{
		[Serializable]
		public class Persona
		{
			public IInteraccionesDeCharacter interaciones;

			private Interaccion m_Interaccion;

			[SerializeField]
			[ConstraintType(typeof(INombrableLocalizado))]
			private UnityEngine.Object m_Start;

			[SerializeField]
			[ConstraintType(typeof(INombrableLocalizado))]
			private UnityEngine.Object m_Stop;

			[SerializeField]
			[ReadOnlyUI]
			private bool m_esPrimaria;

			public INombrableLocalizado start => m_Start as INombrableLocalizado;

			public INombrableLocalizado stop => m_Stop as INombrableLocalizado;

			public string startTextFormal
			{
				get
				{
					if (start != null)
					{
						return start.nombre.GetLocalizedText().FirstLetterOrDefaultToUpperCaseOthersToLower();
					}
					return m_Interaccion.name;
				}
			}

			public string stopTextFormal
			{
				get
				{
					if (stop != null)
					{
						return stop.nombre.GetLocalizedText().FirstLetterOrDefaultToUpperCaseOthersToLower();
					}
					return "Default";
				}
			}

			public string startTextLower
			{
				get
				{
					if (start != null)
					{
						return start.nombre.GetLocalizedText().FirstLetterOrDefaultToUpperCaseOthersToLower();
					}
					return m_Interaccion.name;
				}
			}

			public string stopTextLower
			{
				get
				{
					if (stop != null)
					{
						return stop.nombre.GetLocalizedText().FirstLetterOrDefaultToUpperCaseOthersToLower();
					}
					return "Default";
				}
			}

			public bool esPrimaria => m_esPrimaria;

			[Obsolete("se debe especificar por fuera si es stop", true)]
			public string currentTextFormal
			{
				get
				{
					if (!m_esPrimaria || interaciones == null)
					{
						if (m_Interaccion.algunaEstaEjecutandose)
						{
							return stopTextFormal;
						}
						return startTextFormal;
					}
					if (interaciones.ObtenerFirstEjecutandosePrimaria() != null)
					{
						return stopTextFormal;
					}
					return startTextFormal;
				}
			}

			[Obsolete("se debe especificar por fuera si es stop", true)]
			public string currentTextLower
			{
				get
				{
					if (!m_esPrimaria || interaciones == null)
					{
						if (m_Interaccion.algunaEstaEjecutandose)
						{
							return stopTextLower;
						}
						return startTextLower;
					}
					if (interaciones.ObtenerFirstEjecutandosePrimaria() != null)
					{
						return stopTextLower;
					}
					return startTextLower;
				}
			}

			public void Init(Interaccion Inter)
			{
				if (Inter == null)
				{
					throw new ArgumentNullException("Inter", "Inter null reference.");
				}
				m_Interaccion = Inter;
				m_esPrimaria = m_Interaccion.interactionLayer == 0;
			}

			public string CurrentTextFormal(bool esDetener)
			{
				if (esDetener)
				{
					return stopTextFormal;
				}
				return startTextFormal;
			}

			public string CurrentTextLower(bool esDetener)
			{
				if (esDetener)
				{
					return stopTextLower;
				}
				return startTextLower;
			}

			public bool GenericEsDetener()
			{
				if (!m_esPrimaria || interaciones == null)
				{
					if (m_Interaccion.algunaEstaEjecutandose)
					{
						return true;
					}
					return false;
				}
				if (interaciones.ObtenerFirstEjecutandosePrimaria() != null)
				{
					return true;
				}
				return false;
			}
		}

		private IInteraccionesDeCharacter m_interacciones;

		public Persona primera = new Persona();

		public Persona segunda = new Persona();

		private Interaccion m_Interaccion;

		public IInteraccionesDeCharacter interacciones => m_interacciones;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_Interaccion = GetComponent<Interaccion>();
			primera.Init(m_Interaccion);
			segunda.Init(m_Interaccion);
		}

		protected override void OnEnableUnityEvent()
		{
			base.OnEnableUnityEvent();
			m_Interaccion.addedTo += M_Interaccion_addedTo;
		}

		protected override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			if (m_Interaccion != null)
			{
				m_Interaccion.addedTo -= M_Interaccion_addedTo;
			}
		}

		private void M_Interaccion_addedTo(Interaccion arg1, IInteraccionesDeCharacter arg2)
		{
			primera.interaciones = (segunda.interaciones = (m_interacciones = arg2));
		}
	}
}
