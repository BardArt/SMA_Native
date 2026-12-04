using System;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets.TValle.Inputs.Runtime.Globales;
using Assets._ReusableScripts.Globales.Clases;
using Assets._ReusableScripts.Globales.Updater;
using UnityEngine;

namespace Assets._ReusableScripts
{
	public abstract class TValleInputProxy<TProxy> : Singleton<TProxy>, IActivableInput, IActivable where TProxy : TValleInputProxy<TProxy>
	{
		public bool activoOverall = true;

		public bool activoMovement = true;

		public bool activoView = true;

		public bool activoAction = true;

		public bool activoUI = true;

		[SerializeField]
		private ModificableDeBool m_activoModificableOverallAND = new ModificableDeBool(DefaultValueDeModificadorAlInstanciar: true);

		[SerializeField]
		private ModificableDeBool m_activoModificableMovementAND = new ModificableDeBool(DefaultValueDeModificadorAlInstanciar: true);

		[SerializeField]
		private ModificableDeBool m_activoModificableMovementOR = new ModificableDeBool(DefaultValueDeModificadorAlInstanciar: false);

		[SerializeField]
		private ModificableDeBool m_activoModificableViewAND = new ModificableDeBool(DefaultValueDeModificadorAlInstanciar: true);

		[SerializeField]
		private ModificableDeBool m_activoModificableActionAND = new ModificableDeBool(DefaultValueDeModificadorAlInstanciar: true);

		[SerializeField]
		private ModificableDeBool m_activoModificableUIAND = new ModificableDeBool(DefaultValueDeModificadorAlInstanciar: true);

		public ModificableDeBool activoModificableOverallAND => m_activoModificableOverallAND;

		public ModificableDeBool activoModificableMovementAND => m_activoModificableMovementAND;

		public ModificableDeBool activoModificableMovementOR => m_activoModificableMovementOR;

		public ModificableDeBool activoModificableViewAND => m_activoModificableViewAND;

		public ModificableDeBool activoModificableActionAND => m_activoModificableActionAND;

		public ModificableDeBool activoModificableActionUIAND => m_activoModificableUIAND;

		public abstract InputProxyFiringV2 fire1 { get; }

		public abstract InputProxyFiringV2 fire2 { get; }

		public abstract InputProxyFiringV2 fire3 { get; }

		public abstract InputProxyVirtualesV2 cameraView { get; }

		public abstract InputProxyVirtualesV2 characterMovement { get; }

		public abstract InputProxyVirtualesV2 characterActions { get; }

		public abstract InputProxyVirtualesV2 toolMovement { get; }

		public abstract InputProxyVirtualesV2 toolActions { get; }

		public abstract InputProxyKeysV2 keysUI { get; }

		public abstract InputProxyKeysV2 keysMovement { get; }

		public abstract InputProxyVirtualesV2 virtualesUI { get; }

		public abstract InputProxyDialogueSystem dialogueSystem { get; }

		public bool activado
		{
			get
			{
				if (Singleton<ConfiguracionGeneralDeInputs>.IsInScene && !Singleton<ConfiguracionGeneralDeInputs>.instance.isActivoOverall)
				{
					return false;
				}
				return m_activoModificableOverallAND.And(activoOverall);
			}
			set
			{
				activoOverall = value;
			}
		}

		public bool movementActivado
		{
			get
			{
				if (activado)
				{
					return m_activoModificableMovementOR.Or(m_activoModificableMovementAND.And(activoMovement));
				}
				return false;
			}
			set
			{
				activoMovement = value;
			}
		}

		public bool viewActivado
		{
			get
			{
				if (activado)
				{
					return m_activoModificableViewAND.And(activoView);
				}
				return false;
			}
			set
			{
				activoView = value;
			}
		}

		public bool actionActivado
		{
			get
			{
				if (activado)
				{
					return m_activoModificableActionAND.And(activoAction);
				}
				return false;
			}
			set
			{
				activoAction = value;
			}
		}

		public bool UIActivado
		{
			get
			{
				if (activado)
				{
					return m_activoModificableUIAND.And(activoUI);
				}
				return false;
			}
			set
			{
				activoUI = value;
			}
		}

		protected override void InitData(bool esEditorTime)
		{
			if (!esEditorTime)
			{
				InitGrupo(keysUI, TipoDeInput.UI);
				InitGrupo(virtualesUI, TipoDeInput.UI);
				InitGrupo(fire1, TipoDeInput.action);
				InitGrupo(fire2, TipoDeInput.view);
				InitGrupo(fire3, TipoDeInput.view);
				InitGrupo(cameraView, TipoDeInput.view);
				InitGrupo(characterMovement, TipoDeInput.movement);
				InitGrupo(characterActions, TipoDeInput.action);
				InitGrupo(toolMovement, TipoDeInput.movement);
				InitGrupo(toolActions, TipoDeInput.action);
				InitGrupo(keysMovement, TipoDeInput.movement);
				fire1.InitIndex(Singleton<SMAInputSytem>.instance.controls.Player.HoldToGrab);
				fire2.InitIndex(Singleton<SMAInputSytem>.instance.controls.Player.HoldToLook);
				fire3.InitIndex(Singleton<SMAInputSytem>.instance.controls.Player.ToolModeChange);
				InitGrupoFinal(dialogueSystem);
				GlobalUpdater.instancia.beforeUpdate += Instancia_beforeUpdate;
			}
		}

		protected override void Initiated()
		{
			base.Initiated();
			Singleton<ConfiguracionGeneralDeInputs>.instance.onInversedViewInputsChanged += Instance_oninversedViewInputsChanged;
		}

		protected override void OnDestroyed(bool wasInitiated)
		{
			base.OnDestroyed(wasInitiated);
			if (Singleton<ConfiguracionGeneralDeInputs>.IsInScene)
			{
				Singleton<ConfiguracionGeneralDeInputs>.instance.onInversedViewInputsChanged -= Instance_oninversedViewInputsChanged;
			}
		}

		private void Instance_oninversedViewInputsChanged(ConfiguracionGeneralDeInputs arg1, bool inverted)
		{
			if (inverted)
			{
				fire2.tipo = TipoDeInput.action;
			}
			else
			{
				fire2.tipo = TipoDeInput.view;
			}
		}

		private void Instancia_beforeUpdate()
		{
			bool heldDown = fire2.heldDown;
			try
			{
				if (fire1.clickedUp && !fire1.waitingClick)
				{
					fire1.lastClickTime = Time.time;
					fire1.waitingClick = true;
				}
				else if (fire1.waitingClick && Time.time - fire1.lastClickTime > fire1.dobleClickTime)
				{
					fire1.waitingClick = false;
				}
				if (fire2.lastHeldDownState)
				{
					fire2.wasHeldDownTime += Time.deltaTime;
				}
				else
				{
					fire2.wasHeldDownTime = 0f;
				}
			}
			finally
			{
				fire2.lastHeldDownState = heldDown;
			}
		}

		[Obsolete]
		private void InitGrupo(InputProxyGrupo grupo, TipoDeInput tipo)
		{
			grupo.Init((TProxy)this, tipo);
		}

		private void InitGrupo(InputProxyGrupoV2 grupo, TipoDeInput tipo)
		{
			grupo.Init((TProxy)this, tipo);
		}

		private void InitGrupoFinal(InputProxyGrupoFinal grupo)
		{
			grupo.Init((TProxy)this);
		}
	}
}
