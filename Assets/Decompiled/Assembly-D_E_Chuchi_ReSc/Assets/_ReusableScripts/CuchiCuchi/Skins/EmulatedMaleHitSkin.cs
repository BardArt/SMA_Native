using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Skins
{
	public abstract class EmulatedMaleHitSkin : MaleHitSkinBasica
	{
		[SerializeField]
		[ReadOnlyUI]
		private ParteQuePuedeEstimular m_parte;

		private Character m_myCharacter;

		public sealed override ParteQuePuedeEstimular parteQuePuedeEstimular => m_parte;

		public override bool PointIsInside(Vector3 worldPoint)
		{
			return false;
		}

		protected void InitEmulated(ParteQuePuedeEstimular Parte, Transform boneTarget, Skin VisualSkin)
		{
			m_parte = Parte;
			m_myCharacter = GetComponentInParent<Character>();
			InitBasica(boneTarget, VisualSkin);
			foreach (Collider item in skinCollidersSet)
			{
				item.gameObject.AddComponent<ColliderDeEmulatedMaleHitSkin>().Init(this);
			}
		}

		public bool ContieneCollider(Collider collider)
		{
			return skinCollidersSet.Contains(collider);
		}
	}
}
