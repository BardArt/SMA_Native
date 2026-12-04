using System.Text;
using Assets._ReusableScripts.CuchiCuchi;
using Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.Mapas.Genetica.NPCs.Handlers;
using Assets._ReusableScripts.Memorias.Archivos;
using UnityEngine;

namespace Assets.Productos.Juegos.Reception.Scripts.Dependientes
{
	public class LoadModelFromDiskDEBUG : AplicableCustomMonobehaviour
	{
		public string fileName;

		protected override CustomMonobehaviourBotonConfig Boton2()
		{
			return new CustomMonobehaviourBotonConfig
			{
				editorTimeVisible = false,
				text = "Load"
			};
		}

		protected override void OnAplicar2()
		{
			base.OnAplicar2();
			SaveLoadCharacters.Cargar(fileName, out var image, out var extradata);
			try
			{
				string loadData = ((!SaveLoadCharacters.CustomDataIsZipped(extradata)) ? Encoding.UTF8.GetString(extradata) : Zipiry.Unzip(extradata));
				TargetChar instance = TargetChar.instance;
				MemoriaJsonGenerica memoriaJsonGenerica = new MemoriaJsonGenerica();
				memoriaJsonGenerica.root.Load(loadData);
				LoaderDeNpcFemeninos.Load(npc: MemoriaDeSujetosNpcFemenina.LeerNpcEnMemoriaFirstOrDefault(memoriaJsonGenerica), character: instance.character, updateNombrables: true, fromMemory: memoriaJsonGenerica);
			}
			finally
			{
				Object.Destroy(image);
			}
		}
	}
}
