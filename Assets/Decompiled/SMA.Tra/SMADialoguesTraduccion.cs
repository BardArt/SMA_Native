using UnityEngine;

public class SMADialoguesTraduccion : ScriptableObject
{
	[HideInInspector]
	public string db;

	[HideInInspector]
	public string[] keys;

	[HideInInspector]
	public int[] indexes;

	[HideInInspector]
	public SMADialoguesTraduccionLineas lines;
}
