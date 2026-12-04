using System;
using System.Collections.Generic;
using System.Linq;
using Assets.Base.Plugins.Runtime.UI;
using Assets.TValle.IU.Runtime.Drawing;
using Assets._ReusableScripts.CuchiCuchi;
using Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores;
using Assets._ReusableScripts.UI.Drawing;
using Assets._ReusableScripts.UI.Drawing.Elementos.Abstracts;
using Assets._ReusableScripts.UI.Drawing.Reflecciones;
using TMPro;
using UnityEngine;

namespace Assets.Productos.Juegos.Scripts.BeachGirl.UI.EditingModels.Modelos
{
	[Serializable]
	[Modelo]
	[FontProConfigUI(alignment = TextAlignmentOptions.MidlineLeft)]
	[Label("Groups")]
	[Panel(tipo = TipoDePanel.nestedContainerConTitulo, width = 300)]
	public class DesignerEditApparenceHoldersModel
	{
		[ClickableLabelConValor]
		[FontProConfigUI(alignment = TextAlignmentOptions.MidlineLeft)]
		public List<MultipleValorElemento<string, object>> holders;

		public event Action<MultipleValorElemento<string, object>, int, HolderDeAlteradores> itemClicked;

		public void LoadElements()
		{
			TargetChar current = CurrentMainCharacter<CurrentTargetChar, TargetChar>.current;
			if (current == null)
			{
				Debug.LogError("No se pudo obtener el personaje target");
				return;
			}
			AlteradoresDeAparienciaFemenina alteradoresDeAparienciaFemenina = current.character?.GetComponentInChildren<AlteradoresDeAparienciaFemenina>();
			if ((UnityEngine.Object)(object)alteradoresDeAparienciaFemenina == null)
			{
				Debug.LogError("No se pudo obtener appariencia fisica de personaje " + current.character?.nombreCompleto, current);
				return;
			}
			holders = (from h in ((Component)(object)alteradoresDeAparienciaFemenina).GetComponentsInChildren<HolderDeAlteradores>()
				select new MultipleValorElemento<string, object>(DibujadorDynamico.instance.GetCurrentLabelOrDefaul<LabelLocalizadoAttribute>(h.GetType()), new SerializableType(h.GetType()))).ToList();
		}

		[MemberBotonClickedListener(member = "holders")]
		protected void OnHolderClicked(IUIBoton elemento)
		{
			IUIElementoConValor iUIElementoConValor = elemento as IUIElementoConValor;
			MultipleValorElemento<string, object> valueOrDefault = holders.GetValueOrDefault(elemento.modelItemIndex);
			SerializableType serializableType = null;
			if (iUIElementoConValor != null)
			{
				serializableType = iUIElementoConValor.GetValor() as SerializableType;
			}
			if (serializableType == null)
			{
				serializableType = valueOrDefault.item2 as SerializableType;
			}
			if (serializableType == null)
			{
				Debug.LogError("No se pudo obtener el typo de holder de alteradores de nombre " + valueOrDefault.item1);
				return;
			}
			TargetChar current = CurrentMainCharacter<CurrentTargetChar, TargetChar>.current;
			if (current == null)
			{
				Debug.LogError("No se pudo obtener el personaje target");
				return;
			}
			HolderDeAlteradores holderDeAlteradores = current.character?.GetComponentInChildren(serializableType.type) as HolderDeAlteradores;
			if (holderDeAlteradores == null)
			{
				Debug.LogError("No se pudo obtener holder de alteradores de apariencia de personaje " + current.character?.nombreCompleto, current);
			}
			else
			{
				this.itemClicked?.Invoke(valueOrDefault, elemento.modelItemIndex, holderDeAlteradores);
			}
		}
	}
}
