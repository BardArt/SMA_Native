using UnityEngine;

namespace Assets._ReusableScripts.Bones.V2
{
	public class BoneRootCleaner : AplicableBehaviour
	{
		public int iterations = 10;

		protected override CustomMonobehaviourBotonConfig Boton2()
		{
			return new CustomMonobehaviourBotonConfig
			{
				text = "Limpiar",
				playTimeVisible = false,
				confirmar = true
			};
		}

		protected override void OnAplicar2()
		{
			base.OnAplicar2();
			for (int i = 0; i < iterations; i++)
			{
				Component[] componentsInChildren = GetComponentsInChildren<Component>();
				for (int num = componentsInChildren.Length - 1; num >= 0; num--)
				{
					Component component = componentsInChildren[num];
					if (!(component is Transform) && !(component == this))
					{
						Object.DestroyImmediate(component);
					}
				}
			}
		}
	}
}
