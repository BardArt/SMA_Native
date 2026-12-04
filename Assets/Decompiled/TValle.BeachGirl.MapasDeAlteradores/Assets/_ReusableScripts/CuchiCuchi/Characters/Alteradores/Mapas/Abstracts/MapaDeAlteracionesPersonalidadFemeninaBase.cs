using Assets._ReusableScripts.CuchiCuchi.Characters.Alteradores.Mapas.Handlers.Abstracts;
using Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.Mapas.Abstracts;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Characters.Alteradores.Mapas.Abstracts
{
	public abstract class MapaDeAlteracionesPersonalidadFemeninaBase : MapaDeValoresDeAlteradoresBase
	{
		public virtual ICharacter TryLoadToMainFemaleInScene()
		{
			IDEBUG_MapLoaderToFemale iDEBUG_MapLoaderToFemale = Object.FindObjectOfType<IDEBUG_MapLoaderToFemale>();
			if (iDEBUG_MapLoaderToFemale == null)
			{
				Debug.LogError("No se pudo cargar mapa: " + base.name + " a female, no existe Loader", this);
			}
			else
			{
				iDEBUG_MapLoaderToFemale.TryLoadToMainFemaleInScene(this);
			}
			return iDEBUG_MapLoaderToFemale?.target;
		}

		protected sealed override CustomMonobehaviourBotonConfig Boton3()
		{
			return new CustomMonobehaviourBotonConfig
			{
				activado = true,
				editorTimeVisible = false,
				text = "Try Load"
			};
		}

		protected sealed override void OnAplicar3()
		{
			base.OnAplicar3();
			TryLoadToMainFemaleInScene();
		}
	}
}
