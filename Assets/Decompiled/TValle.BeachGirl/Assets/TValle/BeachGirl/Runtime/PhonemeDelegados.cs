using System;
using InterfaceFields;
using UnityEngine;

namespace Assets.TValle.BeachGirl.Runtime
{
	[Serializable]
	public class PhonemeDelegados
	{
		[SerializeField]
		[ConstraintType(typeof(IPhonemeDelegado))]
		private Component m_A1;

		[SerializeField]
		[ConstraintType(typeof(IPhonemeDelegado))]
		private Component m_A2;

		[SerializeField]
		[ConstraintType(typeof(IPhonemeDelegado))]
		private Component m_A3;

		[SerializeField]
		[ConstraintType(typeof(IPhonemeDelegado))]
		private Component m_B1;

		[SerializeField]
		[ConstraintType(typeof(IPhonemeDelegado))]
		private Component m_B2;

		[SerializeField]
		[ConstraintType(typeof(IPhonemeDelegado))]
		private Component m_B3;

		[SerializeField]
		[ConstraintType(typeof(IPhonemeDelegado))]
		private Component m_C1;

		[SerializeField]
		[ConstraintType(typeof(IPhonemeDelegado))]
		private Component m_C2;

		[SerializeField]
		[ConstraintType(typeof(IPhonemeDelegado))]
		private Component m_D1;

		[SerializeField]
		[ConstraintType(typeof(IPhonemeDelegado))]
		private Component m_D2;

		public IPhonemeDelegado A1 => (IPhonemeDelegado)m_A1;

		public IPhonemeDelegado A2 => (IPhonemeDelegado)m_A2;

		public IPhonemeDelegado A3 => (IPhonemeDelegado)m_A3;

		public IPhonemeDelegado B1 => (IPhonemeDelegado)m_B1;

		public IPhonemeDelegado B2 => (IPhonemeDelegado)m_B2;

		public IPhonemeDelegado B3 => (IPhonemeDelegado)m_B3;

		public IPhonemeDelegado C1 => (IPhonemeDelegado)m_C1;

		public IPhonemeDelegado C2 => (IPhonemeDelegado)m_C2;

		public IPhonemeDelegado D1 => (IPhonemeDelegado)m_D1;

		public IPhonemeDelegado D2 => (IPhonemeDelegado)m_D2;
	}
}
