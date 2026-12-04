using System;
using UnityEngine.Events;

namespace Assets._ReusableScripts.UI
{
	[Serializable]
	public class OnCheckDescriptionOverridedEvent : UnityEvent<DescriptionOverridedEventArgs, object>
	{
	}
}
