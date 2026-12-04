using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Controllers.Interacciones
{
	public abstract class DatosDeInteraccionDynamicaGenerica : DatosDeInteraccionDynamica
	{
		protected override void OnAdded(Interaccion arg1, IInteraccionesDeCharacter arg2)
		{
			base.transform.parent = arg2.GetRootDeLayer(arg1.interactionLayer);
			base.transform.localPosition = Vector3.zero;
			base.transform.localRotation = Quaternion.identity;
			base.transform.localScale = Vector3.one;
		}

		protected override void OnRemoved(Interaccion arg1, IInteraccionesDeCharacter arg2)
		{
			Object.Destroy(base.gameObject);
		}
	}
}
