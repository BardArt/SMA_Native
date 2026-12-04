using UnityEngine;

namespace Assets._ReusableScripts.Miscellaneous
{
	public class EditorInstanciador : AplicableBehaviour
	{
		[SerializeField]
		private GameObject prefab;

		[SerializeField]
		private GameObject lastResult;

		protected override void OnAplicar2()
		{
			base.OnAplicar2();
			lastResult = Object.Instantiate(prefab);
		}

		protected override CustomMonobehaviourBotonConfig Boton2()
		{
			return new CustomMonobehaviourBotonConfig
			{
				text = "Instanciar"
			};
		}
	}
}
