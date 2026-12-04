using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Chars.Tela
{
	[RequireComponent(typeof(Cloth))]
	public class CargarTelaCollidersDeTargetPrincipal : CustomUpdatedMonobehaviourBase
	{
		private Cloth m_Cloth;

		private Character m_currentChar;

		public override int updateEvent1Index => 0;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_Cloth = GetComponent<Cloth>();
		}

		public override void OnUpdateEvent1()
		{
			base.OnUpdateEvent1();
			if (m_currentChar == TargetChar.current)
			{
				return;
			}
			m_currentChar = TargetChar.current;
			if (!(m_currentChar == null))
			{
				CharClothColliders componentInChildren = m_currentChar.GetComponentInChildren<CharClothColliders>();
				if (!(componentInChildren == null))
				{
					m_Cloth.sphereColliders = componentInChildren.pares;
				}
			}
		}
	}
}
