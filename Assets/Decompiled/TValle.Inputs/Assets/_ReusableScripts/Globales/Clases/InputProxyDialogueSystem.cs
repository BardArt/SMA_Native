namespace Assets._ReusableScripts.Globales.Clases
{
	public sealed class InputProxyDialogueSystem : InputProxyGrupoFinal
	{
		public SMAActions.DialogueSystemActions acciones => m_actions.DialogueSystem;

		public override bool activo
		{
			get
			{
				if (base.activo)
				{
					return m_actions.DialogueSystem.enabled;
				}
				return false;
			}
			set
			{
				base.activo = value;
			}
		}
	}
}
