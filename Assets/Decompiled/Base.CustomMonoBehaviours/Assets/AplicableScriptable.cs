using UnityEngine;

namespace Assets
{
	public abstract class AplicableScriptable : ScriptableObject, IEditorAplicableCustomMonobehaviour
	{
		CustomMonobehaviourBotonConfig IEditorAplicableCustomMonobehaviour.boton1Config => Boton1();

		CustomMonobehaviourBotonConfig IEditorAplicableCustomMonobehaviour.boton2Config => Boton2();

		CustomMonobehaviourBotonConfig IEditorAplicableCustomMonobehaviour.boton3Config => Boton3();

		CustomMonobehaviourBotonConfig IEditorAplicableCustomMonobehaviour.boton4Config => Boton4();

		CustomMonobehaviourBotonConfig IEditorAplicableCustomMonobehaviour.boton5Config => Boton5();

		CustomMonobehaviourBotonConfig IEditorAplicableCustomMonobehaviour.boton6Config => Boton6();

		protected virtual void OnAplicar1()
		{
		}

		protected virtual void OnAplicar2()
		{
		}

		protected virtual void OnAplicar3()
		{
		}

		protected virtual void OnAplicar4()
		{
		}

		protected virtual void OnAplicar5()
		{
		}

		protected virtual void OnAplicar6()
		{
		}

		protected virtual CustomMonobehaviourBotonConfig Boton1()
		{
			return null;
		}

		protected virtual CustomMonobehaviourBotonConfig Boton2()
		{
			return null;
		}

		protected virtual CustomMonobehaviourBotonConfig Boton3()
		{
			return null;
		}

		protected virtual CustomMonobehaviourBotonConfig Boton4()
		{
			return null;
		}

		protected virtual CustomMonobehaviourBotonConfig Boton5()
		{
			return null;
		}

		protected virtual CustomMonobehaviourBotonConfig Boton6()
		{
			return null;
		}

		void IEditorAplicableCustomMonobehaviour.Aplicar1()
		{
			OnAplicar1();
		}

		void IEditorAplicableCustomMonobehaviour.Aplicar2()
		{
			OnAplicar2();
		}

		void IEditorAplicableCustomMonobehaviour.Aplicar3()
		{
			OnAplicar3();
		}

		void IEditorAplicableCustomMonobehaviour.Aplicar4()
		{
			OnAplicar4();
		}

		void IEditorAplicableCustomMonobehaviour.Aplicar5()
		{
			OnAplicar5();
		}

		void IEditorAplicableCustomMonobehaviour.Aplicar6()
		{
			OnAplicar6();
		}
	}
}
