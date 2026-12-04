using System;
using System.Collections.Generic;
using Assets.Base.Controllers;
using Assets._ReusableScripts.CuchiCuchi;
using Assets._ReusableScripts.Globales.Mapas;

namespace Assets.Base.BeachGirl.Controladores.Shapes.Runtime
{
	public sealed class ControlladorDeShapeDePezonesFlat : ControlladorDeShapeDeBody
	{
		[Obsolete("", true)]
		protected override void GetTargetShapeKeys(List<string> resultado)
		{
			MapaDeFemaleBlendShapes instance = MapaSingleton<MapaDeFemaleBlendShapes>.instance;
			resultado.Add(instance.PEZON_tipo_Zero);
		}

		protected override void InstantiateShapeKeys(List<IShapeKey> resultado)
		{
			MapaDeFemaleBlendShapes instance = MapaSingleton<MapaDeFemaleBlendShapes>.instance;
			resultado.Add(new ShapeKey(instance.PEZON_tipo_Zero));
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
