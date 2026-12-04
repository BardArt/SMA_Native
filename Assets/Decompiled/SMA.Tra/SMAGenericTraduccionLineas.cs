using System.Collections.Generic;
using UnityEngine;

public class SMAGenericTraduccionLineas : ScriptableObject
{
	[HideInInspector]
	public string traductionID;

	[HideInInspector]
	public string frase;

	[HideInInspector]
	public string tipo;

	[HideInInspector]
	public List<string> lines;

	[HideInInspector]
	public List<string> originales;

	[HideInInspector]
	public bool done;

	[HideInInspector]
	public bool originalesDone;
}
