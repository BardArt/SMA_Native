using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.DialogueSystem
{
	public interface IUsadoListener
	{
		void OnUsado(IUsable usado, Transform por);
	}
}
