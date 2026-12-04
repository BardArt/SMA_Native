using Assets._ReusableScripts.CuchiCuchi.AI;
using Assets._ReusableScripts.CuchiCuchi.Dialogos.Objetos;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dialogos.Genericos.Objetos
{
	[CreateAssetMenu(fileName = "DialogosLocalizadosDeTipoDeRespuesta", menuName = "Objetos/Dialogos/Genericos/Dialogos Localizados De Tipo De Respuesta")]
	public class DialogosLocalizadosDeTipoDeRespuesta : ListaDeDialogosLocalizados<DialogoInfo>
	{
		public Personalidad.TipoDeRespuestaDeDialogoDeHeroina para = (Personalidad.TipoDeRespuestaDeDialogoDeHeroina)(-1);
	}
}
