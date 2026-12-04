using System;
using System.Text;
using Assets.Base.Behaviours.Runtime.Cameras;
using Assets.Productos.Juegos.Reception;
using Assets.TValle.BeachGirl;
using Assets._ReusableScripts;
using Assets._ReusableScripts.CuchiCuchi;
using Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.Mapas.Genetica.NPCs.Handlers;
using Assets._ReusableScripts.Genetica.NPCs;
using Assets._ReusableScripts.Memorias.Archivos;
using UnityEngine;

namespace Assets.Productos.Juegos.Scripts.BeachGirl.Testing
{
	[RequireComponent(typeof(CameraRendingTextureTakeAPhoto))]
	public class LoadSaveImageCharacterTesting : AplicableCustomMonobehaviour
	{
		private CameraRendingTextureTakeAPhoto m_CameraRendingTextureTakeAPhoto;

		public string nameToLoad;

		[TextArea]
		public string customDataToLoaded;

		public Texture2D lastSaved;

		public Texture2D lastLoaded;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_CameraRendingTextureTakeAPhoto = GetComponent<CameraRendingTextureTakeAPhoto>();
		}

		protected override void OnDestroyUnityEvent(bool quitting)
		{
			base.OnDestroyUnityEvent(quitting);
			if (lastSaved != null)
			{
				UnityEngine.Object.Destroy(lastSaved);
			}
			lastSaved = null;
			if (lastLoaded != null)
			{
				UnityEngine.Object.Destroy(lastLoaded);
			}
			lastLoaded = null;
		}

		protected override CustomMonobehaviourBotonConfig Boton2()
		{
			return new CustomMonobehaviourBotonConfig
			{
				editorTimeVisible = false,
				text = "Save a Character"
			};
		}

		protected override void OnAplicar2()
		{
			if (lastSaved != null)
			{
				UnityEngine.Object.Destroy(lastSaved);
			}
			lastSaved = null;
			IFemaleChar obj = TargetChar.instance?.character as IFemaleChar;
			ICharacterIdentificable characterIdentificable = obj?.self as ICharacterIdentificable;
			if (obj == null || characterIdentificable == null)
			{
				return;
			}
			Texture2D target = null;
			if (m_CameraRendingTextureTakeAPhoto.TryTakeAPhoto(ref target))
			{
				ISujetoIdentificableNpc newNPCAssetFromCharacter = LoaderDeNpcFemeninos.GetNewNPCAssetFromCharacter(characterIdentificable, generateNewNpcID: true);
				if (newNPCAssetFromCharacter == null)
				{
					throw new NotSupportedException("Por ahora solo se puede guardar sujetos de la piscina actual");
				}
				MemoriaJsonGenerica memoriaJsonGenerica = new MemoriaJsonGenerica();
				MemoriaDeSujetosNpcFemenina.EscribirNpcAMemoriaCompleto(memoriaJsonGenerica, newNPCAssetFromCharacter);
				LoaderDeNpcFemeninos.SaveToMemory(memoriaJsonGenerica, characterIdentificable);
				byte[] bytes = Encoding.UTF8.GetBytes(memoriaJsonGenerica.root.Save());
				newNPCAssetFromCharacter.Destruir();
				SaveLoadCharacters.Guardar(characterIdentificable.nombreCompleto, target, bytes);
				lastSaved = target;
			}
		}

		protected override CustomMonobehaviourBotonConfig Boton3()
		{
			return new CustomMonobehaviourBotonConfig
			{
				editorTimeVisible = false,
				text = "Load a Character"
			};
		}

		protected override void OnAplicar3()
		{
			if (lastLoaded != null)
			{
				UnityEngine.Object.Destroy(lastLoaded);
			}
			lastLoaded = null;
			if (string.IsNullOrWhiteSpace(nameToLoad))
			{
				return;
			}
			TargetChar instance = TargetChar.instance;
			if (!(instance == null))
			{
				SaveLoadCharacters.Cargar(nameToLoad, out var image, out var extradata);
				if (SaveLoadCharacters.CustomDataIsZipped(extradata))
				{
					customDataToLoaded = Zipiry.Unzip(extradata);
				}
				else
				{
					customDataToLoaded = Encoding.UTF8.GetString(extradata);
				}
				MemoriaJsonGenerica memoriaJsonGenerica = new MemoriaJsonGenerica();
				memoriaJsonGenerica.root.Load(customDataToLoaded);
				ISujetoIdentificableNpc npc = MemoriaDeSujetosNpcFemenina.LeerNpcEnMemoriaFirstOrDefault(memoriaJsonGenerica);
				LoaderDeNpcFemeninos.Load(instance.character, npc, updateNombrables: true, memoriaJsonGenerica);
				lastLoaded = image;
			}
		}
	}
}
