using System;
using Assets.TValle.BeachGirl.Runtime.Males;
using Assets._ReusableScripts.Sonidos;

namespace Assets._ReusableScripts.CuchiCuchi.Penes.Adders.Sonidos
{
	public class SonidoProductorToToyParts : CustomMonobehaviour
	{
		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			CharacterToyAdder component = GetComponent<CharacterToyAdder>();
			if (component == null)
			{
				throw new ArgumentNullException("adder", "adder null reference.");
			}
			if (!component.wasAdded)
			{
				component.added += Adder_added;
			}
			else
			{
				Adder_added(component);
			}
		}

		private void Adder_added(BehaviourAdder obj)
		{
			foreach (PenisPart item in (obj as CharacterToyAdder).penis.enumerator)
			{
				SonidoProductor componentNotNull = item.physicBone.GetComponentNotNull<SonidoProductor>();
				componentNotNull.textura = TexturaDeObjetoSonoro.skin;
				componentNotNull.forma = FormaDeObjetoSonoro.macisa;
				componentNotNull.volumenMod = 1f;
				componentNotNull.pitchMod = 1f;
			}
		}
	}
}
