using Assets._ReusableScripts.Globales.Clases;
using Assets._ReusableScripts.Globales.Inputs.Emuladores;
using UnityEngine;

namespace Assets._ReusableScripts
{
	public sealed class PlayerInputProxy : TValleInputProxy<PlayerInputProxy>
	{
		[SerializeField]
		private InputProxyFiringV2 m_fire1 = new InputProxyFiringV2();

		[SerializeField]
		private InputProxyFiringV2 m_fire2 = new InputProxyFiringV2();

		[SerializeField]
		private InputProxyFiringV2 m_fire3 = new InputProxyFiringV2();

		[SerializeField]
		private InputProxyVirtualesV2 m_cameraView = new InputProxyVirtualesV2();

		[SerializeField]
		private InputProxyVirtualesV2 m_characterMovement = new InputProxyVirtualesV2();

		[SerializeField]
		private InputProxyVirtualesV2 m_characterActions = new InputProxyVirtualesV2();

		[SerializeField]
		private InputProxyVirtualesV2 m_toolMovement = new InputProxyVirtualesV2();

		[SerializeField]
		private InputProxyVirtualesV2 m_toolActions = new InputProxyVirtualesV2();

		[SerializeField]
		private InputProxyVirtualesV2 m_virtualesUI = new InputProxyVirtualesV2();

		[SerializeField]
		private InputProxyKeysV2 m_keysUI = new InputProxyKeysV2();

		[SerializeField]
		private InputProxyKeysV2 m_keysMovement = new InputProxyKeysV2();

		[SerializeField]
		private InputProxyDialogueSystem m_dialogueSystem = new InputProxyDialogueSystem();

		private PlayerInputEmulable m_emulables;

		public override InputProxyFiringV2 fire1 => m_fire1;

		public override InputProxyFiringV2 fire2 => m_fire2;

		public override InputProxyFiringV2 fire3 => m_fire3;

		public override InputProxyVirtualesV2 cameraView => m_cameraView;

		public override InputProxyVirtualesV2 characterMovement => m_characterMovement;

		public override InputProxyVirtualesV2 characterActions => m_characterActions;

		public override InputProxyVirtualesV2 toolMovement => m_toolMovement;

		public override InputProxyVirtualesV2 toolActions => m_toolActions;

		public override InputProxyVirtualesV2 virtualesUI => m_virtualesUI;

		public override InputProxyKeysV2 keysUI => m_keysUI;

		public override InputProxyKeysV2 keysMovement => m_keysMovement;

		public override InputProxyDialogueSystem dialogueSystem => m_dialogueSystem;

		public IEmulableMovementInputs emulables => m_emulables;

		protected override void InitData(bool esEditorTime)
		{
			base.InitData(esEditorTime);
			if (!esEditorTime)
			{
				m_emulables = this.GetComponentNotNull<PlayerInputEmulable>();
			}
		}
	}
}
