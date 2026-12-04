using System;
using System.Collections;
using Assets.Base.Plugins.Runtime;
using Assets._ReusableScripts.CuchiCuchi;
using Assets._ReusableScripts.CuchiCuchi.AI;
using Assets._ReusableScripts.CuchiCuchi.Characters.Memorias;
using Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.DialogueSystem;
using Assets._ReusableScripts.CuchiCuchi.Ropa;
using UnityEngine;

namespace Assets.TValle.Pro.Entrevista.Runtime.Actividades
{
	public abstract class ActividadConSoloFemaleCharacter : TValleActividadSavedWithinTheScene
	{
		[Header("-> Scena Con Female Characteres Manager <-")]
		[ReadOnlyUI]
		[SerializeField]
		private FemaleChar femaleCharacterEnScena;

		[NonSerialized]
		private Personalidad femaleCharacterPersonalidad;

		[NonSerialized]
		private MemoriaDeCharacterGeneralTemporal femaleCharacterMemoriaTemporal;

		[NonSerialized]
		private MemoriaDeCharacterGeneralPermanente femaleCharacterMemoriaPermanente;

		[NonSerialized]
		private AlteradoresDeAparienciaFemenina femaleCharacterAlteradoresApariencia;

		[NonSerialized]
		private AlteradoresDePersonalidadFemenina femaleCharacterAlteradoresPersonalidad;

		private ICharacterConversador m_ICharacterConversador;

		[SerializeField]
		[ReadOnlyUI]
		private CharacterPuedeConversar femaleCharacterPuedeConversar;

		public FemaleChar currentFemaleCharacter => femaleCharacterEnScena;

		public ICharacterConversador currentFemaleCharacterConversador => m_ICharacterConversador;

		public ModificableDeBool puedeConversarModificable => femaleCharacterPuedeConversar.puedeConversarModificable;

		public Personalidad currentFemaleCharacterPersonalidad => femaleCharacterPersonalidad;

		public MemoriaDeCharacterGeneralTemporal currentFemaleCharacterMemoriaTemporal => femaleCharacterMemoriaTemporal;

		public MemoriaDeCharacterGeneralPermanente currentFemaleCharacterMemoriaPermanente => femaleCharacterMemoriaPermanente;

		public AlteradoresDeAparienciaFemenina currentFemaleCharacterAlteradoresApariencia => femaleCharacterAlteradoresApariencia;

		public AlteradoresDePersonalidadFemenina currentFemaleCharacterAlteradoresPersonalidad => femaleCharacterAlteradoresPersonalidad;

		public sealed override Character mainNonPlayerCharacter => femaleCharacterEnScena;

		protected abstract bool generateFemaleRopa { get; }

		public event Action<FemaleChar, ActividadConSoloFemaleCharacter> onScenaAndFemaleCharacterLoaded;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
		}

		protected override IEnumerator OnStart()
		{
			if (CurrentMainCharacter<CurrentTargetChar, TargetChar>.current.character == null)
			{
				yield return InstantiateFemaleCharacter(delegate(FemaleChar c)
				{
					femaleCharacterEnScena = c;
				});
			}
			else
			{
				femaleCharacterEnScena = CurrentMainCharacter<CurrentTargetChar, TargetChar>.current.character as FemaleChar;
			}
			if (femaleCharacterEnScena == null)
			{
				throw new ArgumentNullException("femaleCharacterEnScena", "femaleCharacterEnScena null reference.");
			}
			OnMainNonPlayerChanged(femaleCharacterEnScena, null);
			LoadCharacter();
			Transform childNotNull = femaleCharacterEnScena.transform.GetChildNotNull("ScenaManagersLogic");
			OnScenaAndFemaleCharacterLoaded(femaleCharacterEnScena, childNotNull);
			this.onScenaAndFemaleCharacterLoaded?.Invoke(femaleCharacterEnScena, this);
			IRopaDeCharacterAdmin admin = femaleCharacterEnScena.GetComponentInChildren<IRopaDeCharacterAdmin>();
			if (generateFemaleRopa)
			{
				if (!admin.estaGenerando && admin.manager.loadedConjunto == null)
				{
					admin.onGenerated += Admin_onGenerated;
					yield return null;
					float num = 1f - femaleCharacterPersonalidad.GetTraitScore(TraitHumano.pobreza).GetWeigthDeScore();
					float exhibicionismoPorPersonalidad = femaleCharacterPersonalidad.exhibicionismoPorPersonalidad;
					float perverticidadPorPersonalidad = femaleCharacterPersonalidad.perverticidadPorPersonalidad;
					float t = num * 0.7f + exhibicionismoPorPersonalidad * 0.2f + perverticidadPorPersonalidad * 0.1f;
					ItemQuality lookingFor = (ItemQuality)Mathf.RoundToInt(Mathf.Lerp(4f, 11f, t));
					StartCoroutine(admin.Generar(lookingFor, 33f));
				}
			}
			else
			{
				admin.manager.conjuntoLoaded += Manager_conjuntoLoaded;
			}
		}

		private void Manager_conjuntoLoaded(IRopaManager obj)
		{
			obj.conjuntoLoaded -= Manager_conjuntoLoaded;
			currentFemaleCharacterMemoriaTemporal.RegistrarInitialOutfitWasLoaded();
			EscribirFemaleRopaToMemory(obj.loadedConjunto);
		}

		private void Admin_onGenerated(IRopaDeCharacterAdmin obj)
		{
			obj.onGenerated -= Admin_onGenerated;
			currentFemaleCharacterMemoriaTemporal.RegistrarInitialOutfitWasLoaded();
			EscribirFemaleRopaToMemory(obj.manager.loadedConjunto);
		}

		protected abstract void EscribirFemaleRopaToMemory(IConjuntoDeRopa loadedConjunto);

		protected void LoadCharacter()
		{
			try
			{
				Transform childNotNull = femaleCharacterEnScena.transform.GetChildNotNull("ScenaManagersLogic");
				femaleCharacterPuedeConversar = childNotNull.GetComponentNotNull<CharacterPuedeConversar>();
				m_ICharacterConversador = femaleCharacterEnScena.GetComponentInChildren<ICharacterConversador>();
				m_ICharacterConversador.UpdateDelegados();
				femaleCharacterPersonalidad = femaleCharacterEnScena.GetComponentInChildren<Personalidad>();
				femaleCharacterMemoriaTemporal = femaleCharacterEnScena.GetComponentInChildren<MemoriaDeCharacterGeneralTemporal>();
				femaleCharacterMemoriaPermanente = femaleCharacterEnScena.GetComponentInChildren<MemoriaDeCharacterGeneralPermanente>();
				femaleCharacterAlteradoresApariencia = femaleCharacterEnScena.GetComponentInChildren<AlteradoresDeAparienciaFemenina>();
				femaleCharacterAlteradoresPersonalidad = femaleCharacterEnScena.GetComponentInChildren<AlteradoresDePersonalidadFemenina>();
				if (!femaleCharacterPersonalidad.isStared)
				{
					femaleCharacterPersonalidad.stared += OnFemalePersonalidadCargada;
				}
				else
				{
					OnFemalePersonalidadCargada(femaleCharacterPersonalidad);
				}
			}
			finally
			{
				OnCharacterLoaded();
			}
		}

		protected abstract IEnumerator InstantiateMaleCharacter(Action<MaleChar> result);

		protected abstract IEnumerator InstantiateFemaleCharacter(Action<FemaleChar> result);

		protected abstract void OnCharacterLoaded();

		protected abstract void OnScenaAndFemaleCharacterLoaded(FemaleChar characterEnScena, Transform rootForManagerLogicInCharacter);

		protected void OnFemalePersonalidadCargada(object sender)
		{
		}
	}
}
