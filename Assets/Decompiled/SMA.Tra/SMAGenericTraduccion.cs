using UnityEngine;

public class SMAGenericTraduccion : ScriptableObject
{
	[HideInInspector]
	public string frase;

	[HideInInspector]
	public string tipo;

	[HideInInspector]
	public SMAGenericTranslationKey[] keys;

	[HideInInspector]
	public int[] indexes;

	[HideInInspector]
	public SMAGenericTraduccionLineas lines;
}
