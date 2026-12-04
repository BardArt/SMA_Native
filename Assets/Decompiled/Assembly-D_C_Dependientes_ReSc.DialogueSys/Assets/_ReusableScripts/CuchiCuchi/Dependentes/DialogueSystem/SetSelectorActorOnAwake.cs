using PixelCrushers.DialogueSystem;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.DialogueSystem
{
	[RequireComponent(typeof(Selector))]
	public class SetSelectorActorOnAwake : MonoBehaviour
	{
		private void Awake()
		{
			Selector component = GetComponent<Selector>();
			Animator componentInChildren = GetComponentInParent<Character>().GetComponentInChildren<Animator>();
			component.actorTransform = componentInChildren.transform;
		}
	}
}
