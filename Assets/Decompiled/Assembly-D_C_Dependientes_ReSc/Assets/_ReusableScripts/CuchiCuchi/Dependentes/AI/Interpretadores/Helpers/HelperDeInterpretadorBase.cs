using System;
using Assets.Base.BeachGirl.Controladores.Materiales.Runtime;
using Assets.TValle.BeachGirl.Sexual;
using Assets._ReusableScripts.CuchiCuchi.AI;
using Assets._ReusableScripts.CuchiCuchi.AI.Emociones.Handlers;
using Assets._ReusableScripts.CuchiCuchi.AI.Emociones.Handlers.FrameCalculos;
using Assets._ReusableScripts.CuchiCuchi.AI.Emociones.Ropa.Handlers.FrameCalculos;
using Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores;
using Assets._ReusableScripts.CuchiCuchi.Chars.Controladores;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Characters.Controlladores.Apariencia;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Controllers.Interacciones.AI.Emociones.Handlers;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Hair;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Ai.Interpretadores.Helpers
{
	public abstract class HelperDeInterpretadorBase : AplicableCustomMonobehaviour
	{
		private Personalidad m_Personalidad;

		private Deseos m_Deseos;

		private ConsentNecesario m_consentNecesario;

		private EmocionesFemeninas m_EmocionesFemeninas;

		private DolorPorToques m_DolorPorToques;

		private DolorPorGolpes m_DolorPorGolpes;

		private DolorPorPenetracion m_DolorPorPenetracion;

		private PlacerPorToques m_PlacerPorToques;

		private PlacerPorPenetraciones m_PlacerPorPenetraciones;

		private PlacerPorSerVistoPorMain m_PlacerPorSerVistoPorMain;

		private PlacerPorVerPartesMasculinas m_PlacerPorVerPartesMasculinas;

		private RagePorToques m_RagePorToques;

		private RagePorGolpes m_RagePorGolpes;

		private RagePorPenetracion m_RagePorPenetracion;

		private RagePorVerPartesMasculinas m_RagePorVerPartesMasculinas;

		private RagePorSerVistoPorMain m_RagePorSerVistoPorMain;

		private RagePorSerDesvestidoPorMain m_RagePorSerDesvestidoPorMain;

		private RagePorPeticionDesvestidirPorMain m_RagePorPeticionDesvestidirPorMain;

		private RagePorEjecucionDePose m_RagePorEjecucionDePose;

		private RagePorPeticionDeEjecucionDePose m_RagePorPeticionDeEjecucionDePose;

		private ControlladorDeCabelloGpu m_ControlladorDeCabelloGpu;

		private ControlladorDeFemalePubesApariencia m_ControlladorDeFemalePubesApariencia;

		private ControlladorDeFemalePiel m_ControlladorDeFemalePiel;

		private ControlladorDeFemaleMakeUp m_ControlladorDeFemaleMakeUp;

		private ControlladorDeEyeAdvanceColores m_ControlladorDeEyeAdvanceColores;

		private ControlladorDeFemaleCejasApariencia m_ControlladorDeFemaleCejasApariencia;

		private AlteradoresDeAparienciaFemenina m_AlteradoresDeAparienciaFemenina;

		private AlteradoresDePersonalidadFemenina m_AlteradoresDePersonalidadFemenina;

		private IBocaHole m_boca;

		private IVagHole m_vag;

		private IAnusHole m_anus;

		private ICharacter m_Character;

		public ICharacter character => m_Character;

		public Personalidad personalidad => m_Personalidad;

		public Deseos deseos => m_Deseos;

		public ConsentNecesario consentNecesario => m_consentNecesario;

		public EmocionesFemeninas emocionesFemeninas => m_EmocionesFemeninas;

		public IBocaHole boca => m_boca;

		public IVagHole vag => m_vag;

		public IAnusHole anus => m_anus;

		public DolorPorToques dolorPorToques => m_DolorPorToques;

		public DolorPorGolpes dolorPorGolpes => m_DolorPorGolpes;

		public DolorPorPenetracion dolorPorPenetracion => m_DolorPorPenetracion;

		public PlacerPorToques placerPorToques => m_PlacerPorToques;

		public PlacerPorPenetraciones placerPorPenetraciones => m_PlacerPorPenetraciones;

		public PlacerPorSerVistoPorMain placerPorSerVistoPorMain => m_PlacerPorSerVistoPorMain;

		public PlacerPorVerPartesMasculinas placerPorVerPartesMasculinas => m_PlacerPorVerPartesMasculinas;

		public RagePorToques ragePorToques => m_RagePorToques;

		public RagePorGolpes ragePorGolpes => m_RagePorGolpes;

		public RagePorPenetracion ragePorPenetracion => m_RagePorPenetracion;

		public RagePorVerPartesMasculinas ragePorVerPartesMasculinas => m_RagePorVerPartesMasculinas;

		public RagePorSerVistoPorMain ragePorSerVistoPorMain => m_RagePorSerVistoPorMain;

		public RagePorSerDesvestidoPorMain ragePorSerDesvestidoPorMain => m_RagePorSerDesvestidoPorMain;

		public RagePorPeticionDesvestidirPorMain ragePorPeticionDesvestidirPorMain => m_RagePorPeticionDesvestidirPorMain;

		public RagePorEjecucionDePose ragePorEjecucionDePose => m_RagePorEjecucionDePose;

		public RagePorPeticionDeEjecucionDePose ragePorPeticionDeEjecucionDePose => m_RagePorPeticionDeEjecucionDePose;

		public ControlladorDeCabelloGpu controlladorDeCabelloGpu => m_ControlladorDeCabelloGpu;

		public ControlladorDeFemalePubesApariencia controlladorDeFemalePubesApariencia => m_ControlladorDeFemalePubesApariencia;

		public ControlladorDeFemalePiel controlladorDeFemalePiel => m_ControlladorDeFemalePiel;

		public ControlladorDeFemaleMakeUp controlladorDeFemaleMakeUp => m_ControlladorDeFemaleMakeUp;

		public ControlladorDeEyeAdvanceColores controlladorDeEyeAdvanceColores => m_ControlladorDeEyeAdvanceColores;

		public ControlladorDeFemaleCejasApariencia ControlladorDeFemaleCejasApariencia => m_ControlladorDeFemaleCejasApariencia;

		public AlteradoresDeAparienciaFemenina alteradoresDeAparienciaFemenina => m_AlteradoresDeAparienciaFemenina;

		public AlteradoresDePersonalidadFemenina alteradoresDePersonalidadFemenina => m_AlteradoresDePersonalidadFemenina;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			ICharacterRoot root = this.GetRoot();
			m_Character = root.GetComponentInChildren<ICharacter>();
			m_Personalidad = root.GetComponentInChildren<Personalidad>();
			m_Deseos = root.GetComponentInChildren<Deseos>();
			m_consentNecesario = root.GetComponentInChildren<ConsentNecesario>();
			m_EmocionesFemeninas = root.GetComponentInChildren<EmocionesFemeninas>();
			m_boca = root.GetComponentInChildren<IBocaHole>();
			m_vag = root.GetComponentInChildren<IVagHole>();
			m_anus = root.GetComponentInChildren<IAnusHole>();
			m_ControlladorDeCabelloGpu = root.GetComponentInChildren<ControlladorDeCabelloGpu>();
			m_ControlladorDeFemalePubesApariencia = root.GetComponentInChildren<ControlladorDeFemalePubesApariencia>();
			m_ControlladorDeFemalePiel = root.GetComponentInChildren<ControlladorDeFemalePiel>();
			m_ControlladorDeFemaleMakeUp = root.GetComponentInChildren<ControlladorDeFemaleMakeUp>();
			m_ControlladorDeEyeAdvanceColores = root.GetComponentInChildren<ControlladorDeEyeAdvanceColores>();
			m_ControlladorDeFemaleCejasApariencia = root.GetComponentInChildren<ControlladorDeFemaleCejasApariencia>();
			m_AlteradoresDeAparienciaFemenina = root.GetComponentInChildren<AlteradoresDeAparienciaFemenina>();
			m_AlteradoresDePersonalidadFemenina = root.GetComponentInChildren<AlteradoresDePersonalidadFemenina>();
			if (m_Character == null)
			{
				throw new ArgumentNullException("m_Character", "m_Character null reference.");
			}
			if (m_EmocionesFemeninas == null)
			{
				throw new ArgumentNullException("m_EmocionesFemeninas", "m_EmocionesFemeninas null reference.");
			}
			if (m_consentNecesario == null)
			{
				throw new ArgumentNullException("m_consentNecesario", "m_consentNecesario null reference.");
			}
			if (m_Personalidad == null)
			{
				throw new ArgumentNullException("m_Personalidad", "m_Personalidad null reference.");
			}
			if (m_Deseos == null)
			{
				throw new ArgumentNullException("m_Deseos", "m_Deseos null reference.");
			}
			if (m_boca == null)
			{
				throw new ArgumentNullException("m_boca", "m_boca null reference.");
			}
			if (m_vag == null)
			{
				throw new ArgumentNullException("m_vag", "m_vag null reference.");
			}
			if (m_anus == null)
			{
				throw new ArgumentNullException("m_anus", "m_anus null reference.");
			}
			if (m_ControlladorDeCabelloGpu == null)
			{
				throw new ArgumentNullException("m_ControlladorDeCabelloGpu", "m_ControlladorDeCabelloGpu null reference.");
			}
			if (m_ControlladorDeFemalePubesApariencia == null)
			{
				throw new ArgumentNullException("m_ControlladorDeFemalePubesApariencia", "m_ControlladorDeFemalePubesApariencia null reference.");
			}
			if (m_ControlladorDeFemalePiel == null)
			{
				throw new ArgumentNullException("m_ControlladorDeFemalePiel", "m_ControlladorDeFemalePiel null reference.");
			}
			if (m_ControlladorDeFemaleMakeUp == null)
			{
				throw new ArgumentNullException("m_ControlladorDeFemaleMakeUp", "m_ControlladorDeFemaleMakeUp null reference.");
			}
			if (m_ControlladorDeEyeAdvanceColores == null)
			{
				throw new ArgumentNullException("m_ControlladorDeEyeAdvanceColores", "m_ControlladorDeEyeAdvanceColores null reference.");
			}
			if (m_ControlladorDeFemaleCejasApariencia == null)
			{
				throw new ArgumentNullException("m_ControlladorDeFemaleCejasApariencia", "m_ControlladorDeFemaleCejasApariencia null reference.");
			}
			if (m_AlteradoresDeAparienciaFemenina == null)
			{
				throw new ArgumentNullException("m_AlteradoresDeAparienciaFemenina", "m_AlteradoresDeAparienciaFemenina null reference.");
			}
			if (m_AlteradoresDePersonalidadFemenina == null)
			{
				throw new ArgumentNullException("m_AlteradoresDePersonalidadFemenina", "m_AlteradoresDePersonalidadFemenina null reference.");
			}
			m_DolorPorToques = m_EmocionesFemeninas.GetComponentInChildren<DolorPorToques>();
			m_DolorPorGolpes = m_EmocionesFemeninas.GetComponentInChildren<DolorPorGolpes>();
			m_DolorPorPenetracion = m_EmocionesFemeninas.GetComponentInChildren<DolorPorPenetracion>();
			m_PlacerPorToques = m_EmocionesFemeninas.GetComponentInChildren<PlacerPorToques>();
			m_PlacerPorPenetraciones = m_EmocionesFemeninas.GetComponentInChildren<PlacerPorPenetraciones>();
			m_PlacerPorSerVistoPorMain = m_EmocionesFemeninas.GetComponentInChildren<PlacerPorSerVistoPorMain>();
			m_PlacerPorVerPartesMasculinas = m_EmocionesFemeninas.GetComponentInChildren<PlacerPorVerPartesMasculinas>();
			m_RagePorToques = m_EmocionesFemeninas.GetComponentInChildren<RagePorToques>();
			m_RagePorGolpes = m_EmocionesFemeninas.GetComponentInChildren<RagePorGolpes>();
			m_RagePorPenetracion = m_EmocionesFemeninas.GetComponentInChildren<RagePorPenetracion>();
			m_RagePorVerPartesMasculinas = m_EmocionesFemeninas.GetComponentInChildren<RagePorVerPartesMasculinas>();
			m_RagePorSerVistoPorMain = m_EmocionesFemeninas.GetComponentInChildren<RagePorSerVistoPorMain>();
			m_RagePorSerDesvestidoPorMain = m_EmocionesFemeninas.GetComponentInChildren<RagePorSerDesvestidoPorMain>();
			m_RagePorPeticionDesvestidirPorMain = m_EmocionesFemeninas.GetComponentInChildren<RagePorPeticionDesvestidirPorMain>();
			m_RagePorEjecucionDePose = m_EmocionesFemeninas.GetComponentInChildren<RagePorEjecucionDePose>();
			m_RagePorPeticionDeEjecucionDePose = m_EmocionesFemeninas.GetComponentInChildren<RagePorPeticionDeEjecucionDePose>();
			if (m_DolorPorToques == null)
			{
				throw new ArgumentNullException("m_DolorPorToques", "m_DolorPorToques null reference.");
			}
			if (m_DolorPorGolpes == null)
			{
				throw new ArgumentNullException("m_DolorPorGolpes", "m_DolorPorGolpes null reference.");
			}
			if (m_DolorPorPenetracion == null)
			{
				throw new ArgumentNullException("m_DolorPorPenetracion", "m_DolorPorPenetracion null reference.");
			}
			if (m_PlacerPorToques == null)
			{
				throw new ArgumentNullException("m_PlacerPorToques", "m_PlacerPorToques null reference.");
			}
			if (m_PlacerPorPenetraciones == null)
			{
				throw new ArgumentNullException("m_PlacerPorPenetraciones", "m_PlacerPorPenetraciones null reference.");
			}
			if (m_PlacerPorSerVistoPorMain == null)
			{
				throw new ArgumentNullException("m_PlacerPorSerVistoPorMain", "m_PlacerPorSerVistoPorMain null reference.");
			}
			if (m_PlacerPorVerPartesMasculinas == null)
			{
				throw new ArgumentNullException("m_PlacerPorVerPartesMasculinas", "m_PlacerPorVerPartesMasculinas null reference.");
			}
			if (m_RagePorToques == null)
			{
				throw new ArgumentNullException("m_RagePorToques", "m_RagePorToques null reference.");
			}
			if (m_RagePorGolpes == null)
			{
				throw new ArgumentNullException("m_RagePorGolpes", "m_RagePorGolpes null reference.");
			}
			if (m_RagePorPenetracion == null)
			{
				throw new ArgumentNullException("m_RagePorPenetracion", "m_RagePorPenetracion null reference.");
			}
			if (m_RagePorVerPartesMasculinas == null)
			{
				throw new ArgumentNullException("m_RagePorVerPartesMasculinas", "m_RagePorVerPartesMasculinas null reference.");
			}
			if (m_RagePorSerVistoPorMain == null)
			{
				throw new ArgumentNullException("m_RagePorSerVistoPorMain", "m_RagePorSerVistoPorMain null reference.");
			}
			if (m_RagePorSerDesvestidoPorMain == null)
			{
				throw new ArgumentNullException("m_RagePorSerDesvestidoPorMain", "m_RagePorSerDesvestidoPorMain null reference.");
			}
			if (m_RagePorPeticionDesvestidirPorMain == null)
			{
				throw new ArgumentNullException("m_RagePorPeticionDesvestidirPorMain", "m_RagePorPeticionDesvestidirPorMain null reference.");
			}
			if (m_RagePorEjecucionDePose == null)
			{
				throw new ArgumentNullException("m_RagePorEjecucionDePose", "m_RagePorEjecucionDePose null reference.");
			}
			if (m_RagePorPeticionDeEjecucionDePose == null)
			{
				throw new ArgumentNullException("m_RagePorPeticionDeEjecucionDePose", "m_RagePorPeticionDeEjecucionDePose null reference.");
			}
		}
	}
}
