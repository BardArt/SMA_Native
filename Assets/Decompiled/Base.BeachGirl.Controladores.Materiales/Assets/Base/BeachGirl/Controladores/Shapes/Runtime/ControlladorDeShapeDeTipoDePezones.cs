using System;
using System.Collections.Generic;
using Assets.Base.Controllers;
using Assets._ReusableScripts.CuchiCuchi;
using Assets._ReusableScripts.Globales.Mapas;

namespace Assets.Base.BeachGirl.Controladores.Shapes.Runtime
{
	public sealed class ControlladorDeShapeDeTipoDePezones : ControlladorDeShapeDeBody
	{
		[Obsolete("", true)]
		protected override void GetTargetShapeKeys(List<string> resultado)
		{
			MapaDeFemaleBlendShapes instance = MapaSingleton<MapaDeFemaleBlendShapes>.instance;
			resultado.Add(instance.PEZON_tipo_A_Normales);
			resultado.Add(instance.PEZON_tipo_A);
			resultado.Add(instance.PEZON_tipo_A_Extra);
			resultado.Add(instance.PEZON_tipo_B);
			resultado.Add(instance.PEZON_tipo_B_Extra);
			resultado.Add(instance.PEZON_tipo_C);
			resultado.Add(instance.PEZON_tipo_D);
			resultado.Add(instance.PEZON_tipo_D_Extra);
		}

		protected override void InstantiateShapeKeys(List<IShapeKey> resultado)
		{
			MapaDeFemaleBlendShapes instance = MapaSingleton<MapaDeFemaleBlendShapes>.instance;
			resultado.Add(new ShapeKey(instance.PEZON_tipo_A_Normales));
			resultado.Add(new ShapeKey(instance.PEZON_tipo_A));
			resultado.Add(new ShapeKey(instance.PEZON_tipo_A_Extra));
			resultado.Add(new ShapeKey(instance.PEZON_tipo_B));
			resultado.Add(new ShapeKey(instance.PEZON_tipo_B_Extra));
			resultado.Add(new ShapeKey(instance.PEZON_tipo_C));
			resultado.Add(new ShapeKey(instance.PEZON_tipo_D));
			resultado.Add(new ShapeKey(instance.PEZON_tipo_D_Extra));
		}

		protected override void OnShapeKeyValoresCreado(ShapeKeyValores valores, IShapeKey shapeKey)
		{
			base.OnShapeKeyValoresCreado(valores, shapeKey);
			valores.range = new ClampRange
			{
				minValue = (shapeKey.polar ? (-100f) : 0f),
				maxValue = 100f
			};
			valores.silenciarAlertaDeRangos = true;
		}
	}
}
