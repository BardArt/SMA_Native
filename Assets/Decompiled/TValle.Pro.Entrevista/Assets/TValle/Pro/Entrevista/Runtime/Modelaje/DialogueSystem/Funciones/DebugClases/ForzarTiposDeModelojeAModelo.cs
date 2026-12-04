using System.Collections;
using Assets.TValle.Pro.Entrevista.Runtime.General.Memoria;
using Assets._ReusableScripts;
using Assets._ReusableScripts.CuchiCuchi;
using Assets._ReusableScripts.CuchiCuchi.AI;
using Assets._ReusableScripts.CuchiCuchi.Characters.Memorias;
using Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.Mapas.Genetica.NPCs.Handlers;
using Assets._ReusableScripts.Globales;
using Assets._ReusableScripts.Globales.Updater;
using PixelCrushers.DialogueSystem;
using UnityEngine;

namespace Assets.TValle.Pro.Entrevista.Runtime.Modelaje.DialogueSystem.Funciones.DebugClases
{
	public class ForzarTiposDeModelojeAModelo : AplicableBehaviour
	{
		public bool AceptoFotografias;

		public bool AceptoPosar;

		public bool AceptoDesvestirse;

		public bool AceptoSetTocada;

		public bool esSumisa;

		private ModificadorDeFloat m_sumisaValueMod;

		private Character m_self;

		public override GlobalUpdater.UpdateType? updateEvent1
		{
			get
			{
				if (!Application.isEditor)
				{
					return null;
				}
				return GlobalUpdater.UpdateType.update1;
			}
		}

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			SetYieldStart();
		}

		protected override IEnumerator YieldStartUnityEvent()
		{
			yield return new WaitForSeconds(3f);
			if (!Application.isEditor)
			{
				yield break;
			}
			m_self = this.GetComponentEnRoot<Character>();
			MemoriaDeCharacterGeneralPermanente componentEnRoot = this.GetComponentEnRoot<MemoriaDeCharacterGeneralPermanente>();
			RegistroDeFuncionesDeModelaje registroDeFuncionesDeModelaje = Object.FindFirstObjectByType<RegistroDeFuncionesDeModelaje>();
			DialogueLua.SetVariable("ConversantID", componentEnRoot.owner.ID_UnicoString);
			if (AceptoFotografias)
			{
				if (!Application.isEditor)
				{
					Debug.LogError("THIS IS MARKED A DEBUG BUILD PLEASE CHECK IF REALY IS A DEBUG BUILD", this);
				}
				componentEnRoot.RegistrarCurrentMainCharacterComoConocido();
				MemoriaDeSMAModelosFemeninas.RegistrarHabloSobreTipoDeModelaje(GlobalSingletonV2<MemoriaJson>.instance, componentEnRoot.owner.ID_UnicoString);
				MemoriaDeSMAModelosFemeninas.RegistrarAceptoFotografias(GlobalSingletonV2<MemoriaJson>.instance, componentEnRoot.owner.ID_UnicoString);
				registroDeFuncionesDeModelaje?.AceptoModelajeFotografias();
			}
			if (AceptoPosar)
			{
				if (!Application.isEditor)
				{
					Debug.LogError("THIS IS MARKED A DEBUG BUILD PLEASE CHECK IF REALY IS A DEBUG BUILD", this);
				}
				componentEnRoot.RegistrarCurrentMainCharacterComoConocido();
				MemoriaDeSMAModelosFemeninas.RegistrarHabloSobreTipoDeModelaje(GlobalSingletonV2<MemoriaJson>.instance, componentEnRoot.owner.ID_UnicoString);
				MemoriaDeSMAModelosFemeninas.RegistrarAceptoFotografias(GlobalSingletonV2<MemoriaJson>.instance, componentEnRoot.owner.ID_UnicoString);
				MemoriaDeSMAModelosFemeninas.RegistrarAceptoModelar(GlobalSingletonV2<MemoriaJson>.instance, componentEnRoot.owner.ID_UnicoString);
				registroDeFuncionesDeModelaje?.AceptoModelaje();
			}
			if (AceptoDesvestirse)
			{
				if (!Application.isEditor)
				{
					Debug.LogError("THIS IS MARKED A DEBUG BUILD PLEASE CHECK IF REALY IS A DEBUG BUILD", this);
				}
				componentEnRoot.RegistrarCurrentMainCharacterComoConocido();
				MemoriaDeSMAModelosFemeninas.RegistrarHabloSobreTipoDeModelaje(GlobalSingletonV2<MemoriaJson>.instance, componentEnRoot.owner.ID_UnicoString);
				MemoriaDeSMAModelosFemeninas.RegistrarAceptoFotografias(GlobalSingletonV2<MemoriaJson>.instance, componentEnRoot.owner.ID_UnicoString);
				MemoriaDeSMAModelosFemeninas.RegistrarAceptoModelar(GlobalSingletonV2<MemoriaJson>.instance, componentEnRoot.owner.ID_UnicoString);
				MemoriaDeSMAModelosFemeninas.RegistrarAceptoLingerie(GlobalSingletonV2<MemoriaJson>.instance, componentEnRoot.owner.ID_UnicoString);
				registroDeFuncionesDeModelaje?.AceptoModelajeUndies();
			}
			if (AceptoSetTocada)
			{
				if (!Application.isEditor)
				{
					Debug.LogError("THIS IS MARKED A DEBUG BUILD PLEASE CHECK IF REALY IS A DEBUG BUILD", this);
				}
				componentEnRoot.RegistrarCurrentMainCharacterComoConocido();
				MemoriaDeSMAModelosFemeninas.RegistrarHabloSobreTipoDeModelaje(GlobalSingletonV2<MemoriaJson>.instance, componentEnRoot.owner.ID_UnicoString);
				MemoriaDeSMAModelosFemeninas.RegistrarAceptoFotografias(GlobalSingletonV2<MemoriaJson>.instance, componentEnRoot.owner.ID_UnicoString);
				MemoriaDeSMAModelosFemeninas.RegistrarAceptoModelar(GlobalSingletonV2<MemoriaJson>.instance, componentEnRoot.owner.ID_UnicoString);
				MemoriaDeSMAModelosFemeninas.RegistrarAceptoLingerie(GlobalSingletonV2<MemoriaJson>.instance, componentEnRoot.owner.ID_UnicoString);
				MemoriaDeSMAModelosFemeninas.RegistrarAceptoErotico(GlobalSingletonV2<MemoriaJson>.instance, componentEnRoot.owner.ID_UnicoString);
				registroDeFuncionesDeModelaje?.AceptoModelajeEro();
			}
			PersonalidadDinamica rasgos = this.GetComponentEnRoot<Personalidad>().currentPersonalidad.personalidad.rasgos;
			m_sumisaValueMod = rasgos.GetMod(PersonalidadRasgoCompleto.sumiso).sumable.ObtenerModificadorNotNull(this);
		}

		public override void OnUpdateEvent1()
		{
			m_sumisaValueMod.valor.valor = (esSumisa ? 100 : 0);
		}

		protected override void OnAplicar2()
		{
			base.OnAplicar2();
			MemoriaDeNpc.SetFatigue(GlobalSingletonV2<MemoriaJson>.instance, m_self.ID_UnicoString, 0f);
		}

		protected override CustomMonobehaviourBotonConfig Boton2()
		{
			return new CustomMonobehaviourBotonConfig
			{
				activado = true,
				text = "Clear Fatigue"
			};
		}
	}
}
