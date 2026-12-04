using UnityEngine;

namespace Assets._ReusableScripts.Miscellaneous
{
	public class PrintAnimatorFloat : CustomUpdatedMonobehaviourBase
	{
		public Animator animator;

		public string value;

		public bool printSoloSiValorEsMayorOIgual;

		public float valorTarget;

		[HideInInspector]
		[SerializeField]
		private int m_value;

		public override int updateEvent1Index => 38;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_value = Animator.StringToHash(value);
		}

		protected override void OnValidateUnityEvent()
		{
			base.OnValidateUnityEvent();
			m_value = Animator.StringToHash(value);
		}

		public override void OnUpdateEvent1()
		{
			base.OnUpdateEvent1();
			if (!(animator == null))
			{
				float num = animator.GetFloat(m_value);
				if (!printSoloSiValorEsMayorOIgual)
				{
					MonoBehaviour.print(animator.name + "." + value + "= " + num);
				}
				else if (printSoloSiValorEsMayorOIgual && num >= valorTarget)
				{
					Debug.LogError("***Target Alcanzado***" + animator.name + "." + value + "= " + num);
				}
			}
		}
	}
}
