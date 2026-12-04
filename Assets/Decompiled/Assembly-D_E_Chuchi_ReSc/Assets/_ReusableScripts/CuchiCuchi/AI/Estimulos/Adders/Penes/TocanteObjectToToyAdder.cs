using System;
using Assets.TValle.BeachGirl.Runtime.Males;
using Assets._ReusableScripts.CuchiCuchi.Estimulos;

namespace Assets._ReusableScripts.CuchiCuchi.AI.Estimulos.Adders.Penes
{
	public class TocanteObjectToToyAdder : CustomMonobehaviour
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
				item.physicBone.GetComponentNotNull<TocanteObjeto>();
			}
		}
	}
}
