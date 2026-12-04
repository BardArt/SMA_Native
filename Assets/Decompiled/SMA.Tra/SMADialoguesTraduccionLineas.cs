using System.Collections.Generic;
using UnityEngine;

public class SMADialoguesTraduccionLineas : ScriptableObject
{
	[HideInInspector]
	public string traductionID;

	[HideInInspector]
	public string db;

	[HideInInspector]
	public List<string> textos;

	[HideInInspector]
	public SMATraduccionLineasInfo originalesAsset;

	[HideInInspector]
	public SMATraduccionLineasInfo contextosAsset;
}
