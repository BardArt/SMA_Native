using Assets._ReusableScripts.CuchiCuchi;
using Assets._ReusableScripts.Globales;
using UnityEngine;

namespace Assets.Productos.Juegos.Reception.Scripts.Dependientes.ScenaManagers
{
	public class DocExamenMedico : ConDoctoraScenaManager
	{
		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
		private static void BeforeJuegoLanzado()
		{
			SceneSingletonV2.Finalizar();
		}

		protected override void OnDocStared(FemaleChar doc)
		{
		}
	}
}
