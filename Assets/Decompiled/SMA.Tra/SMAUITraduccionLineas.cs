using System.Collections.Generic;
using UnityEngine;

public class SMAUITraduccionLineas : ScriptableObject
{
	[HideInInspector]
	public string folder;

	[HideInInspector]
	public List<string> keys;

	[HideInInspector]
	public List<string> originales;

	[HideInInspector]
	public List<string> textos;
}
