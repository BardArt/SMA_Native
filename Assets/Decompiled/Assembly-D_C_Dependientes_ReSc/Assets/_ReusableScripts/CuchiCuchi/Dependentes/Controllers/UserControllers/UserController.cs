using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Controllers.UserControllers
{
	public class UserController : AplicableBehaviour
	{
		public bool debugUserInputs;

		protected void PrintInput(object value)
		{
			Debug.Log(base.name + " Input: " + value, base.gameObject);
		}
	}
}
