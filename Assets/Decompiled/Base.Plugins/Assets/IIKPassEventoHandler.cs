using UnityEngine;

namespace Assets
{
	public delegate void IIKPassEventoHandler(IIKUpdater updater, Component IK, ref IKEventData IKEventData, ref IKPassEventData PassEventData);
}
