using System;
using System.Collections.Generic;
using Assets.Base.Plugins.Runtime.UI;
using Assets.TValle.IU.Runtime.Drawing;
using Assets._ReusableScripts.CuchiCuchi.Ropa;
using Assets._ReusableScripts.UI.Drawing;
using Assets._ReusableScripts.UI.Drawing.Elementos.Abstracts;
using TMPro;
using UnityEngine;

namespace Assets.Productos.Juegos.Scripts.BeachGirl.UI.EditingModels.Modelos
{
	[Serializable]
	[Modelo]
	[FontProConfigUI(alignment = TextAlignmentOptions.MidlineLeft)]
	[Panel(tipo = TipoDePanel.nestedContainerConTitulo, height = 170)]
	[UnTittle]
	public class DesignerEditOutfitEditMaterialModel
	{
		public const int height = 170;

		public int materialIndex;

		[Ignore]
		public List<MaterialParaRopaData> materialsData;

		[Label("Material", "US")]
		[DescripcionLocalizado("Some materials do not allow color alteration; check for materials named 'Blanco'", "US")]
		[DesplegableLabelCorto]
		public string material;

		[Label("Hue", "US")]
		[DeslizableLabelCorto(wholeNumbers = false, decimalesDibujar = 0)]
		[Range(0f, 100f)]
		public float hue;

		[Label("Saturation", "US")]
		[DeslizableLabelCorto(wholeNumbers = false, decimalesDibujar = 0)]
		[Range(0f, 100f)]
		public float saturation;

		[Label("Value", "US")]
		[DeslizableLabelCorto(wholeNumbers = false, decimalesDibujar = 0)]
		[Range(0f, 100f)]
		public float value;

		[Label("Alpha", "US")]
		[DescripcionLocalizado("Some materials are incompatible with transparency; look for the word 'transparente' in the name.", "US")]
		[DeslizableLabelCorto(wholeNumbers = false, decimalesDibujar = 0)]
		[Range(0f, 100f)]
		public float alpha;

		[Ignore]
		[ModeloExtraData(para = "material")]
		public string[] materialesPosiblesDisplay { get; set; }

		[Ignore]
		public Color color
		{
			get
			{
				Color result = Color.HSVToRGB(hue / 100f, saturation / 100f, value / 100f);
				result.a = alpha / 100f;
				return result;
			}
			set
			{
				Color.RGBToHSV(value, out var H, out var S, out var V);
				hue = H * 100f;
				saturation = S * 100f;
				this.value = V * 100f;
				alpha = value.a * 100f;
			}
		}

		public event Action<MaterialParaRopaData, DesignerEditOutfitEditMaterialModel> materialChanged;

		public event Action<Color, DesignerEditOutfitEditMaterialModel> colorChanged;

		[MemberValueChangedListener(member = "material")]
		protected void OnMaterialChanged(IUIElementoConValor elemento)
		{
			string text = elemento.GetValor() as string;
			if (string.IsNullOrWhiteSpace(text))
			{
				Debug.LogError("No se pudo actualizar material : " + text);
				return;
			}
			material = text;
			int num = materialesPosiblesDisplay.IndexOf(material);
			if (num >= 0 && materialsData.ContieneIndex(num))
			{
				this.materialChanged?.Invoke(materialsData[num], this);
			}
			else
			{
				Debug.LogError("No se pudo actualizar material : " + material);
			}
		}

		private void OnColorChanged()
		{
			this.colorChanged?.Invoke(color, this);
		}

		[MemberValueChangedListener(member = "hue")]
		protected void OnHueChanged(IUIElementoConValor elemento)
		{
			hue = Convert.ToSingle(elemento.GetValor());
			OnColorChanged();
		}

		[MemberValueChangedListener(member = "saturation")]
		protected void OnSaturationChanged(IUIElementoConValor elemento)
		{
			saturation = Convert.ToSingle(elemento.GetValor());
			OnColorChanged();
		}

		[MemberValueChangedListener(member = "value")]
		protected void OnValueChanged(IUIElementoConValor elemento)
		{
			value = Convert.ToSingle(elemento.GetValor());
			OnColorChanged();
		}

		[MemberValueChangedListener(member = "alpha")]
		protected void OnAlphaChanged(IUIElementoConValor elemento)
		{
			alpha = Convert.ToSingle(elemento.GetValor());
			OnColorChanged();
		}
	}
}
