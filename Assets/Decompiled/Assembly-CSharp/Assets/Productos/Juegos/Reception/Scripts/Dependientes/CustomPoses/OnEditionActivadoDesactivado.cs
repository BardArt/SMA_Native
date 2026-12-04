using Assets.Base.Bones.Gizmos.Runtime;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets._ReusableScripts;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.DialogueSystem;
using Battlehub.RTHandles;

namespace Assets.Productos.Juegos.Reception.Scripts.Dependientes.CustomPoses
{
	public class OnEditionActivadoDesactivado : CustomMonobehaviour
	{
		private ModificadorDeBool m_canHideCursor;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_canHideCursor = Singleton<ConfiguracionGeneralDeMouse>.instance.canHideCursorModificableAnd.ObtenerModificadorNotNull(this);
		}

		protected override void OnEnableUnityEvent()
		{
			base.OnEnableUnityEvent();
			Singleton<SkeletonEditorMode>.instance.onModoChanging += Instance_onModoChanging;
			Singleton<SkeletonEditorMode>.instance.onModoChanged += Instance_onModoChanged;
			Singleton<MainDialogueSystemEvents>.instance.conversacionStart += Instance_conversacionStart;
		}

		protected override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			if (Singleton<SkeletonEditorMode>.IsInScene)
			{
				Singleton<SkeletonEditorMode>.instance.onModoChanging -= Instance_onModoChanging;
				Singleton<SkeletonEditorMode>.instance.onModoChanged -= Instance_onModoChanged;
			}
			if (Singleton<MainDialogueSystemEvents>.IsInScene)
			{
				Singleton<MainDialogueSystemEvents>.instance.conversacionStart -= Instance_conversacionStart;
			}
		}

		private void Instance_onModoChanging(SkeletonEditorMode obj)
		{
			if (!obj.activado)
			{
				BaseHandle[] componentsInChildren = obj.boneEditionRoot.GetComponentsInChildren<BaseHandle>();
				for (int i = 0; i < componentsInChildren.Length; i++)
				{
					componentsInChildren[i]?.EndDrag();
				}
			}
		}

		private void Instance_onModoChanged(SkeletonEditorMode obj)
		{
			bool activado = obj.activado;
			Singleton<PlayerInputProxy>.instance.activado = !activado;
			m_canHideCursor.valor.valor = !activado;
			if (!Singleton<SkeletonEditorMode>.instance.activado)
			{
				Singleton<SkeletonEditorMode>.instance.editor.Selection.activeGameObject = null;
			}
		}

		private void Instance_conversacionStart()
		{
			Singleton<SkeletonEditorMode>.instance.DesactivarParaTodos(fastSwitch: false);
		}
	}
}
