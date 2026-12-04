using System;
using Assets._ReusableScripts.Globales;
using Assets._ReusableScripts.Memorias;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi
{
	public class CharacteresExistentesEnScena : CharacteresEnScena<CharacteresExistentesEnScena>, IBuscadorDeCharactersUnicosExistentes
	{
		ICharacterUnico IBuscadorDeCharactersUnicosExistentes.TryFind(Guid ID_Unico)
		{
			return Obtener(ID_Unico);
		}

		protected override void DoAwake()
		{
			base.DoAwake();
			if (!SingletonV2<MemoriaJson>.IsInScene)
			{
				SingletonV2<MemoriaJson>.TryIniciar();
			}
			GlobalSingletonV2<MemoriaJson>.instance.root.saving += Root_saving;
			GlobalSingletonV2<MemoriaJson>.instance.root.loaded += Root_loaded;
		}

		protected override void OnDestroyed(bool wasInitiated)
		{
			base.OnDestroyed(wasInitiated);
			if (SingletonV2<MemoriaJson>.IsInScene)
			{
				GlobalSingletonV2<MemoriaJson>.instance.root.saving -= Root_saving;
				GlobalSingletonV2<MemoriaJson>.instance.root.loaded -= Root_loaded;
			}
		}

		private void Root_loaded(IMemoryNode<string, string> obj)
		{
			foreach (ICharacterUnico charactere in base.characteres)
			{
				if (charactere is ICharacterGuardableToMemory characterGuardableToMemory)
				{
					if (characterGuardableToMemory.doLoadOnlyWhenActive && !charactere.transform.gameObject.activeInHierarchy)
					{
						Debug.LogWarning("Trying to call DoLoadFromMemory on inactive character: " + charactere.nombreCompleto + " when is not ok", characterGuardableToMemory as Component);
					}
					else
					{
						characterGuardableToMemory?.DoLoadFromMemory(GlobalSingletonV2<MemoriaJson>.instance);
					}
				}
			}
		}

		private void Root_saving(IMemoryNode<string, string> obj)
		{
			foreach (ICharacterUnico charactere in base.characteres)
			{
				if (charactere is ICharacterGuardableToMemory characterGuardableToMemory)
				{
					if (characterGuardableToMemory.doSaveOnlyWhenActive && !charactere.transform.gameObject.activeInHierarchy)
					{
						Debug.LogWarning("Trying to call DoSaveToMemory on inactive character: " + charactere.nombreCompleto + " when is not ok", characterGuardableToMemory as Component);
					}
					else
					{
						characterGuardableToMemory?.DoSaveToMemory(GlobalSingletonV2<MemoriaJson>.instance);
					}
				}
			}
		}
	}
}
