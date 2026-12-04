using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets.TValle.Tools.Runtime.Characters.Intections;
using Assets.TValle.Tools.Runtime.Characters.Scenes;
using Assets._ReusableScripts.CuchiCuchi.Scenas;

namespace Assets._ReusableScripts.CuchiCuchi.Characters.Memorias
{
	public class ReportadorInteraccionesEnScenaAMemoria : CustomMonobehaviour
	{
		private SceneCharacter m_ownSceneCharacter;

		public event OnRegistroChangedHandler onRegistroRecibidoChanged;

		public event OnRegistroChangedHandler onRegistroDadoChanged;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_ownSceneCharacter = this.GetComponentEnRoot<SceneCharacter>();
		}

		protected override void OnEnableUnityEvent()
		{
			base.OnEnableUnityEvent();
			if (Singleton<InteraccionesEnScena>.IsInScene)
			{
				Singleton<InteraccionesEnScena>.instance.onRegister += Instance_onRegister;
			}
		}

		protected override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			if (Singleton<InteraccionesEnScena>.IsInScene)
			{
				Singleton<InteraccionesEnScena>.instance.onRegister -= Instance_onRegister;
			}
		}

		private void Instance_onRegister(ref Interaction register, ICharactersSceneInteractions Interactions, SceneCharacter from, SceneCharacter to, ISceneInteractions sender)
		{
			if (m_ownSceneCharacter == from)
			{
				this.onRegistroDadoChanged?.Invoke(ref register);
			}
			if (m_ownSceneCharacter == to)
			{
				this.onRegistroRecibidoChanged?.Invoke(ref register);
			}
		}
	}
}
