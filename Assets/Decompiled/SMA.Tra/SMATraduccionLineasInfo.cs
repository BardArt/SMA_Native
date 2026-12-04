using System.Collections.Generic;
using UnityEngine;

public class SMATraduccionLineasInfo : ScriptableObject
{
	[HideInInspector]
	[NonReorderable]
	public List<string> info;

	public bool done;
}
