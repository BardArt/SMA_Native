using System;
using System.Collections.Generic;
using System.Linq;
using Assets.Base.RootMotion.BeachGirl.Interacciones;
using Assets.Base.RootMotion.BeachGirl.Runtime.Controllers.Interacciones;
using Assets._ReusableScripts.CuchiCuchi.AI;
using Assets._ReusableScripts.CuchiCuchi.Ropa;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Controllers.Interacciones.AI
{
	[RequireComponent(typeof(Interaccion))]
	[RequireComponent(typeof(PoseQueExponePartes))]
	public class InteraccionPersonalidadData : CustomMonobehaviour, IPartesExpuestaDeInteraccion
	{
		[Serializable]
		internal class ParPerTipoDificultad
		{
			public Personalidad.Tipo tipo;

			[SerializeField]
			[Tooltip("Dificultad")]
			public float consentMod = 1f;
		}

		public bool usarEspuestasCalculadas;

		[SerializeField]
		[Tooltip("Dificultad")]
		private float m_consentMod = 1f;

		[SerializeField]
		[Tooltip("Dificultad especifica de tipo de personalidad")]
		private List<ParPerTipoDificultad> m_dificultadSegunTipoDePersonalidadV2 = new List<ParPerTipoDificultad>
		{
			new ParPerTipoDificultad
			{
				consentMod = 0.9f,
				tipo = (Personalidad.Tipo.sumiso | Personalidad.Tipo.pervertido | Personalidad.Tipo.exhibicionista)
			},
			new ParPerTipoDificultad
			{
				consentMod = 1.1f,
				tipo = (Personalidad.Tipo.timido | Personalidad.Tipo.respetuoso | Personalidad.Tipo.grosero)
			}
		};

		[Header("no modificar en run-time")]
		[SerializeField]
		[CoolArrayItem]
		private List<ParteDelCuerpoHumano> m_expone = new List<ParteDelCuerpoHumano>();

		[NonSerialized]
		private List<ParteDelCuerpoHumano> m_exponeCalculed = new List<ParteDelCuerpoHumano>();

		[NonSerialized]
		private HashSet<int> m_exponeCalculedSet = new HashSet<int>();

		private PoseQueExponePartes m_PoseQueExponePartes;

		private IRopaManager m_ropaManager;

		private Interaccion m_interaccion;

		[Obsolete("", true)]
		public IReadOnlyList<ParteDelCuerpoHumano> expone => m_expone;

		[Obsolete("", true)]
		public IReadOnlyCollection<int> exponeSet
		{
			get
			{
				throw new NotSupportedException();
			}
		}

		bool IPartesExpuestaDeInteraccion.usarEspuestasCalculadas
		{
			get
			{
				return usarEspuestasCalculadas;
			}
			set
			{
				usarEspuestasCalculadas = value;
			}
		}

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_PoseQueExponePartes = GetComponent<PoseQueExponePartes>();
			m_interaccion = GetComponent<InteraccionPrimariaBase>();
			if (m_interaccion.owner == null)
			{
				m_interaccion.addedTo += M_interaccion_addedTo;
				SetInicializable();
				SetManualStart();
			}
		}

		private void M_interaccion_addedTo(Interaccion arg1, IInteraccionesDeCharacter arg2)
		{
			Initialize();
			ManualStart();
			m_interaccion.addedTo -= M_interaccion_addedTo;
		}

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			m_ropaManager = m_interaccion.owner?.character?.GetComponentEnRoot<IRopaManager>();
			if (m_ropaManager == null)
			{
				throw new ArgumentNullException("m_ropaManager", "m_ropaManager null reference.");
			}
		}

		public float ObtenerDificultadDeTipoDePersonalidad(Personalidad.Tipo tipo)
		{
			ParPerTipoDificultad parPerTipoDificultad = m_dificultadSegunTipoDePersonalidadV2.FirstOrDefault((ParPerTipoDificultad i) => ((int)i.tipo).HasFlag((int)tipo));
			if (parPerTipoDificultad == null)
			{
				return m_consentMod;
			}
			return parPerTipoDificultad.consentMod * m_consentMod;
		}

		public void ReemplazarPartesExponiendo(IReadOnlyList<ParteDelCuerpoHumano> exponiendoNuevas)
		{
			m_expone.Clear();
			if (exponiendoNuevas != null)
			{
				m_expone.AddRange(exponiendoNuevas);
			}
		}

		public void ObtenerExponiendoPartes(out IReadOnlyList<ParteDelCuerpoHumano> exponiendo, ParteDelCuerpoHumano? defaultParte = null)
		{
			ObtenerExponiendoPartes(out exponiendo, out var _, defaultParte);
		}

		public void ObtenerExponiendoPartes(out IReadOnlyList<ParteDelCuerpoHumano> exponiendo, out IReadOnlyCollection<int> exponiendoSet, ParteDelCuerpoHumano? defaultParte = null)
		{
			if (!base.isStared)
			{
				throw new InvalidOperationException();
			}
			m_exponeCalculed.Clear();
			m_exponeCalculedSet.Clear();
			m_ropaManager.TransferirCorregiendoPartesExpuestasSiEstanVestidas(m_expone, m_exponeCalculed, m_exponeCalculedSet);
			if (usarEspuestasCalculadas)
			{
				m_PoseQueExponePartes.UpdateCurrentExposingPartes();
				m_ropaManager.TransferirCorregiendoPartesExpuestasSiEstanVestidas(m_PoseQueExponePartes.exponiendoPartes, m_exponeCalculed, m_exponeCalculedSet);
			}
			exponiendo = m_exponeCalculed;
			exponiendoSet = m_exponeCalculedSet;
			if (defaultParte.HasValue && m_exponeCalculedSet.Count == 0)
			{
				m_exponeCalculed.Add(defaultParte.Value);
				m_exponeCalculedSet.Add((int)defaultParte.Value);
			}
		}
	}
}
