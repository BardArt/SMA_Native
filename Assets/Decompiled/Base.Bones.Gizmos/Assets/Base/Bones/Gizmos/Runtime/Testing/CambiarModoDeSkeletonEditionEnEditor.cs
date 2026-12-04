using System.Collections.Generic;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;

namespace Assets.Base.Bones.Gizmos.Runtime.Testing
{
	public class CambiarModoDeSkeletonEditionEnEditor : AplicableCustomMonobehaviour
	{
		public List<GizmosDeSkeleton> toShow = new List<GizmosDeSkeleton>();

		protected override void OnAplicar2()
		{
			base.OnAplicar2();
			Singleton<SkeletonEditorMode>.instance.ActivarEnSkeletons(toShow, fastSwitch: false, invisibleMode: false);
			toShow.Clear();
		}

		protected override CustomMonobehaviourBotonConfig Boton2()
		{
			return new CustomMonobehaviourBotonConfig
			{
				editorTimeVisible = false,
				text = "Show"
			};
		}

		protected override void OnAplicar3()
		{
			base.OnAplicar3();
			Singleton<SkeletonEditorMode>.instance.DesactivarParaTodos(fastSwitch: false);
		}

		protected override CustomMonobehaviourBotonConfig Boton3()
		{
			return new CustomMonobehaviourBotonConfig
			{
				editorTimeVisible = false,
				text = "Hide"
			};
		}
	}
}
