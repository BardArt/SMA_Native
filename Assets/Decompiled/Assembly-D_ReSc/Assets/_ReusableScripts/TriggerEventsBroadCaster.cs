using System;
using System.Collections.Generic;
using UnityEngine;

namespace Assets._ReusableScripts
{
	public class TriggerEventsBroadCaster : CustomUpdatedMonobehaviourBase
	{
		public event Action<Collider> onTriggerEnter;

		public event Action<Collider> onTriggerStay;

		public event Action<Collider> onTriggerExit;

		public event Action<Collider> onTriggerAny;

		public void IgnoreColliders(IList<Collider> toIgnore, bool ignore)
		{
			Rigidbody componentInParent = GetComponentInParent<Rigidbody>();
			Collider[] ass = ((!(componentInParent == null)) ? componentInParent.GetComponentsInChildren<Collider>() : GetComponentsInChildren<Collider>());
			ExtendedMonoBehaviour.IgnorarCollisiones(ass, toIgnore, ignore);
		}

		private void OnTriggerEnter(Collider other)
		{
			if (this.onTriggerEnter != null)
			{
				this.onTriggerEnter(other);
			}
			if (this.onTriggerAny != null)
			{
				this.onTriggerAny(other);
			}
		}

		private void OnTriggerStay(Collider other)
		{
			if (this.onTriggerStay != null)
			{
				this.onTriggerStay(other);
			}
			if (this.onTriggerAny != null)
			{
				this.onTriggerAny(other);
			}
		}

		private void OnTriggerExit(Collider other)
		{
			if (this.onTriggerExit != null)
			{
				this.onTriggerExit(other);
			}
			if (this.onTriggerAny != null)
			{
				this.onTriggerAny(other);
			}
		}
	}
}
