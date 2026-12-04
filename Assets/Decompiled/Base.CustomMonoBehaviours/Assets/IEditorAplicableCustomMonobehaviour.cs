namespace Assets
{
	public interface IEditorAplicableCustomMonobehaviour
	{
		CustomMonobehaviourBotonConfig boton1Config { get; }

		CustomMonobehaviourBotonConfig boton2Config { get; }

		CustomMonobehaviourBotonConfig boton3Config { get; }

		CustomMonobehaviourBotonConfig boton4Config { get; }

		CustomMonobehaviourBotonConfig boton5Config { get; }

		CustomMonobehaviourBotonConfig boton6Config { get; }

		void Aplicar1();

		void Aplicar2();

		void Aplicar3();

		void Aplicar4();

		void Aplicar5();

		void Aplicar6();
	}
}
