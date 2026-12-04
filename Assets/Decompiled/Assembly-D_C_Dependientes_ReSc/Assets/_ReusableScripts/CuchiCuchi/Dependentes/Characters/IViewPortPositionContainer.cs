using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Characters
{
	public interface IViewPortPositionContainer
	{
		Vector2 viewportPosition { get; set; }

		Vector2 viewportLookAtPosition { get; set; }
	}
}
