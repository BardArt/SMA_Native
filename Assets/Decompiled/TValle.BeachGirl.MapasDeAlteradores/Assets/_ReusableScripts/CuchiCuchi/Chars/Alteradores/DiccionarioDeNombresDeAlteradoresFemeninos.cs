using System;
using Assets.TValle.BeachGirl.MapasDeAlteradores.Runtime.Clases.Nombres.Body;
using Assets.TValle.BeachGirl.MapasDeAlteradores.Runtime.Nombres;

namespace Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores
{
	public class DiccionarioDeNombresDeAlteradoresFemeninos : DiccionarioDeNombresDeAlteradores<DiccionarioDeNombresDeAlteradoresFemeninos>
	{
		[LabelLocalizado("Tonsillitis", "US")]
		public static string Sick_Amigdalitis => DiccionarioDeNombresDeAlteradoresFemeninosCondicionesMedicas.Amigdalitis;

		[LabelLocalizado("Constipation", "US")]
		public static string Sick_Constripacion => DiccionarioDeNombresDeAlteradoresFemeninosCondicionesMedicas.Constripacion;

		[LabelLocalizado("Irritable Bowel Syndrome", "US")]
		public static string Sick_ColonIrritable => DiccionarioDeNombresDeAlteradoresFemeninosCondicionesMedicas.ColonIrritable;

		[LabelLocalizado("Fibrocystic Breast Changes", "US")]
		public static string Sick_FibrocysticBreast => DiccionarioDeNombresDeAlteradoresFemeninosCondicionesMedicas.FibrocysticBreast;

		[LabelLocalizado("Elevated Body Temperature", "US")]
		public static string Sick_Fiebre => DiccionarioDeNombresDeAlteradoresFemeninosCondicionesMedicas.Fiebre;

		[LabelLocalizado("Mucosal Vascular Prominence", "US")]
		public static string Sick_MucosalVascularProminence => DiccionarioDeNombresDeAlteradoresFemeninosCondicionesMedicas.MucosalVascularProminence;

		[LabelLocalizado("Benign Vaginal Cyst", "US")]
		public static string Sick_VaginalCyst => DiccionarioDeNombresDeAlteradoresFemeninosCondicionesMedicas.VaginalCyst;

		[LabelLocalizado("Hemorrhoids", "US")]
		public static string Sick_Hemorroides => DiccionarioDeNombresDeAlteradoresFemeninosCondicionesMedicas.Hemorroides;

		[LabelLocalizado("Nabothian Cysts", "US")]
		public static string Sick_NabothianCysts => DiccionarioDeNombresDeAlteradoresFemeninosCondicionesMedicas.NabothianCysts;

		[LabelLocalizado("Mucosal Irregularity", "US")]
		public static string Sick_MucosalIrregularity => DiccionarioDeNombresDeAlteradoresFemeninosCondicionesMedicas.MucosalIrregularity;

		[LabelLocalizado("Posterior Fornix Swelling", "US")]
		public static string Sick_FornixSwelling => DiccionarioDeNombresDeAlteradoresFemeninosCondicionesMedicas.FornixSwelling;

		[LabelLocalizado("Height", "US")]
		public static string Scala_Puppet => DiccionarioDeNombresDeAlteradoresFemeninosAltura.Scala_Puppet;

		[LabelLocalizado("Body Fat", "US")]
		public static string Morpher_BODY_fat => DiccionarioDeNombresDeAlteradoresFemeninosBodyGeneral.Morpher_BODY_fat;

		[LabelLocalizado("Head Size", "US")]
		public static string Scaler_Cabeza => DiccionarioDeNombresDeAlteradoresFemeninosHead.Scaler_Cabeza;

		[LabelLocalizado("Neck Size", "US")]
		public static string Scaler_Cuello => DiccionarioDeNombresDeAlteradoresFemeninosHead.Scaler_Cuello;

		[LabelLocalizado("Neck Length", "US")]
		public static string Desplazador_Cuello => DiccionarioDeNombresDeAlteradoresFemeninosHead.Desplazador_Cuello;

		[LabelLocalizado("Hair Style", "US")]
		public static string Reemplazador_StyloDeCabello => DiccionarioDeNombresDeAlteradoresFemeninosCabelloGeneral.Reemplazador_StyloDeCabello;

		[LabelLocalizado("Hair Strand Thickness", "US")]
		public static string Scaler_CerdasDeCabello => DiccionarioDeNombresDeAlteradoresFemeninosCabelloForma.Scaler_CerdasDeCabello;

		[LabelLocalizado("Hair Curls Axis", "US")]
		public static string Scaler_AxisDeRisosDeCabello => DiccionarioDeNombresDeAlteradoresFemeninosCabelloForma.Scaler_AxisDeRisosDeCabello;

		[LabelLocalizado("Hair Curls Scale", "US")]
		public static string Scaler_RisosDeCabello => DiccionarioDeNombresDeAlteradoresFemeninosCabelloForma.Scaler_RisosDeCabello;

		[LabelLocalizado("Hair Curls Frequency", "US")]
		public static string Incrementador_FrequenciaRisosDeCabello => DiccionarioDeNombresDeAlteradoresFemeninosCabelloForma.Incrementador_FrequenciaRisosDeCabello;

		[LabelLocalizado("Hair Interpolation", "US")]
		public static string Interpolador_CabelloTip => DiccionarioDeNombresDeAlteradoresFemeninosCabelloForma.Interpolador_Tip;

		[LabelLocalizado("Hair Color", "US")]
		public static string Coloreador_StyloDeCabello => "Coloreador_StyloDeCabello_";

		[LabelLocalizado("Hair Trimming", "US")]
		public static string Encojedor_CerdasDeCabello => DiccionarioDeNombresDeAlteradoresFemeninosCabelloMateriales.Encojedor_CerdasDeCabello;

		[LabelLocalizado("Hair Gloss", "US")]
		public static string Coloreador_BrilloDeCabello => DiccionarioDeNombresDeAlteradoresFemeninosCabelloMateriales.Coloreador_BrilloDeCabello;

		[LabelLocalizado("Facial Bone Scale", "US")]
		public static string Scaler_Facial => DiccionarioDeNombresDeAlteradoresFemeninosCaraGeneral.Scaler_Facial;

		[LabelLocalizado("Face Heart", "US")]
		public static string Morpher_FACE_Heart => DiccionarioDeNombresDeAlteradoresFemeninosCaraGeneral.Morpher_FACE_Heart;

		[LabelLocalizado("Face Narrow", "US")]
		public static string Morpher_FACE_Narrow => DiccionarioDeNombresDeAlteradoresFemeninosCaraGeneral.Morpher_FACE_Narrow;

		[LabelLocalizado("Face Round", "US")]
		public static string Morpher_FACE_Round => DiccionarioDeNombresDeAlteradoresFemeninosCaraGeneral.Morpher_FACE_Round;

		[LabelLocalizado("Face Square", "US")]
		public static string Morpher_FACE_Square => DiccionarioDeNombresDeAlteradoresFemeninosCaraGeneral.Morpher_FACE_Square;

		[LabelLocalizado("Forehead Width", "US")]
		public static string Morpher_FACE_FrenteAncho => DiccionarioDeNombresDeAlteradoresFemeninosHead.Morpher_FACE_FrenteAncho;

		[LabelLocalizado("Forehead Projection", "US")]
		public static string Morpher_FACE_FrenteAdelante => DiccionarioDeNombresDeAlteradoresFemeninosHead.Morpher_FACE_FrenteAdelante;

		[LabelLocalizado("Face Old", "US")]
		public static string Morpher_FACE_Old => DiccionarioDeNombresDeAlteradoresFemeninosCaraEdad.Morpher_FACE_Old;

		[LabelLocalizado("Face Young", "US")]
		public static string Morpher_FACE_Young => DiccionarioDeNombresDeAlteradoresFemeninosCaraEdad.Morpher_FACE_Young;

		[LabelLocalizado("Left Eyebrow Size", "US")]
		public static string Scaler_Ceja_L => DiccionarioDeNombresDeAlteradoresFemeninosCejasGeneral.Scaler_Ceja_L;

		[LabelLocalizado("Right Eyebrow Size", "US")]
		public static string Scaler_Ceja_R => DiccionarioDeNombresDeAlteradoresFemeninosCejasGeneral.Scaler_Ceja_R;

		[LabelLocalizado("Left Eyebrow Position", "US")]
		public static string Desplazador_Ceja_L => DiccionarioDeNombresDeAlteradoresFemeninosCejasGeneral.Desplazador_Ceja_L;

		[LabelLocalizado("Right Eyebrow Position", "US")]
		public static string Desplazador_Ceja_R => DiccionarioDeNombresDeAlteradoresFemeninosCejasGeneral.Desplazador_Ceja_R;

		[LabelLocalizado("Eyebrows Height", "US")]
		public static string Morpher_FACE_Brow_Lower => DiccionarioDeNombresDeAlteradoresFemeninosCejasForma.Morpher_FACE_Brow_Lower;

		[LabelLocalizado("Eyebrows Closeness", "US")]
		public static string Morpher_FACE_Brow_Near_Brown => DiccionarioDeNombresDeAlteradoresFemeninosCejasForma.Morpher_FACE_Brow_Near_Brown;

		[LabelLocalizado("Eyebrows Width", "US")]
		public static string Morpher_FACE_Brow_Width => DiccionarioDeNombresDeAlteradoresFemeninosCejasForma.Morpher_FACE_Brow_Width;

		[LabelLocalizado("Eyebrows Angle", "US")]
		public static string Morpher_FACE_Brown_Angle => DiccionarioDeNombresDeAlteradoresFemeninosCejasForma.Morpher_FACE_Brown_Angle;

		[LabelLocalizado("Eyebrows Depth", "US")]
		public static string Morpher_FACE_Brown_Depth => DiccionarioDeNombresDeAlteradoresFemeninosCejasForma.Morpher_FACE_Brown_Depth;

		[LabelLocalizado("Eyebrows Wrinkle", "US")]
		public static string Morpher_FACE_Brow__Wrinkle => DiccionarioDeNombresDeAlteradoresFemeninosCejasForma.Morpher_FACE_Brow__Wrinkle;

		[LabelLocalizado("Left Eyebrow Style", "US")]
		public static string Textureador_Ceja_L => DiccionarioDeNombresDeAlteradoresFemeninosCejasMateriales.Textureador_Ceja_L;

		[LabelLocalizado("Right Eyebrow Style", "US")]
		public static string Textureador_Ceja_R => DiccionarioDeNombresDeAlteradoresFemeninosCejasMateriales.Textureador_Ceja_R;

		[LabelLocalizado("Eyebrows Color", "US")]
		public static string Coloreador_Cejas => "Coloreador_Cejas_";

		[LabelLocalizado("Eyebrows Texture", "US")]
		public static string Coloreador_NormalCejas => DiccionarioDeNombresDeAlteradoresFemeninosCejasMateriales.Coloreador_NormalCejas;

		[Obsolete]
		public static string Coloreador_OclusionCejas => DiccionarioDeNombresDeAlteradoresFemeninosCejasMateriales.Coloreador_OclusionCejas;

		[LabelLocalizado("Right Eye Position", "US")]
		public static string Desplazador_Ojo_R => DiccionarioDeNombresDeAlteradoresFemeninosOjosGeneral.Desplazador_Ojo_R;

		[LabelLocalizado("Left Eye Position", "US")]
		public static string Desplazador_Ojo_L => DiccionarioDeNombresDeAlteradoresFemeninosOjosGeneral.Desplazador_Ojo_L;

		[LabelLocalizado("Right Eye Size", "US")]
		public static string Scaler_Ojo_R => DiccionarioDeNombresDeAlteradoresFemeninosOjosGeneral.Scaler_Ojo_R;

		[LabelLocalizado("Left Eye Size", "US")]
		public static string Scaler_Ojo_L => DiccionarioDeNombresDeAlteradoresFemeninosOjosGeneral.Scaler_Ojo_L;

		[LabelLocalizado("Eyes Inner Almond", "US")]
		public static string Morpher_FACE_Eye_Almond_Inner => DiccionarioDeNombresDeAlteradoresFemeninosOjosForma.Morpher_FACE_Eye_Almond_Inner;

		[LabelLocalizado("Eyes Inner Height", "US")]
		public static string Morpher_FACE_Eye_Height_Inner => DiccionarioDeNombresDeAlteradoresFemeninosOjosForma.Morpher_FACE_Eye_Height_Inner;

		[LabelLocalizado("Eyes Outer Height", "US")]
		public static string Morpher_FACE_Eye_Height_Outer => DiccionarioDeNombresDeAlteradoresFemeninosOjosForma.Morpher_FACE_Eye_Height_Outer;

		[LabelLocalizado("Eyes Lacrimals Pinch", "US")]
		public static string Morpher_FACE_Eye_Lacrimals_Pinch => DiccionarioDeNombresDeAlteradoresFemeninosOjosForma.Morpher_FACE_Eye_Lacrimals_Pinch;

		[LabelLocalizado("Eyes DownTurned", "US")]
		public static string Morpher_FACE_Eye_DownTurned_Eye => DiccionarioDeNombresDeAlteradoresFemeninosOjosForma.Morpher_FACE_Eye_DownTurned_Eye;

		[LabelLocalizado("Eyes Round", "US")]
		public static string Morpher_FACE_Eye_Round => DiccionarioDeNombresDeAlteradoresFemeninosOjosForma.Morpher_FACE_Eye_Round;

		[LabelLocalizado("Eyes Thin", "US")]
		public static string Morpher_FACE_Eye_Thin => DiccionarioDeNombresDeAlteradoresFemeninosOjosForma.Morpher_FACE_Eye_Thin;

		[LabelLocalizado("Eyelid Top Flat", "US")]
		public static string Morpher_FACE_Eyelid_Top_Flat => DiccionarioDeNombresDeAlteradoresFemeninosOjosForma.Morpher_FACE_Eyelid_Top_Flat;

		[LabelLocalizado("Eyelid Top In Height", "US")]
		public static string Morpher_FACE_Eyelid_Top_In_Height => DiccionarioDeNombresDeAlteradoresFemeninosOjosForma.Morpher_FACE_Eyelid_Top_In_Height;

		[LabelLocalizado("Eyelid Bottom Out Height", "US")]
		public static string Morpher_FACE_Eyelid_Bottom_Out_Height => DiccionarioDeNombresDeAlteradoresFemeninosOjosForma.Morpher_FACE_Eyelid_Bottom_Out_Height;

		[LabelLocalizado("Eye Crows Feet", "US")]
		public static string Morpher_FACE_Eye_Crows_Feet => DiccionarioDeNombresDeAlteradoresFemeninosOjosParpadosGeneral.Morpher_FACE_Eye_Crows_Feet;

		[LabelLocalizado("Eyelid Heavy", "US")]
		public static string Morpher_FACE_Eyelid_Heavy => DiccionarioDeNombresDeAlteradoresFemeninosOjosParpadosGeneral.Morpher_FACE_Eyelid_Heavy;

		[LabelLocalizado("Eyelid Double", "US")]
		public static string Morpher_FACE_Eye_Double_eyelid_type => DiccionarioDeNombresDeAlteradoresFemeninosOjosParpadosGeneral.Morpher_FACE_Eye_Double_eyelid_type;

		[LabelLocalizado("Eyelid Inner Depth", "US")]
		public static string Morpher_FACE_Eye_Inner_Depth => DiccionarioDeNombresDeAlteradoresFemeninosOjosParpadosGeneral.Morpher_FACE_Eye_Inner_Depth;

		[LabelLocalizado("Eyelid Smooth", "US")]
		public static string Morpher_FACE_Eyelid_Smooth => DiccionarioDeNombresDeAlteradoresFemeninosOjosParpadosSuperior.Morpher_FACE_Eyelid_Smooth;

		[LabelLocalizado("Eyelid Upper Height", "US")]
		public static string Morpher_FACE_Eyelid_Upper_Height => DiccionarioDeNombresDeAlteradoresFemeninosOjosParpadosSuperior.Morpher_FACE_Eyelid_Upper_Height;

		[LabelLocalizado("Eyelid Inner Wrinkle", "US")]
		public static string Morpher_FACE_Eye_Wrinkle_Inner => DiccionarioDeNombresDeAlteradoresFemeninosOjosParpadosInferior.Morpher_FACE_Eye_Wrinkle_Inner;

		[LabelLocalizado("Eyelid Lower Height", "US")]
		public static string Morpher_FACE_Eyelid_Lower_Height => DiccionarioDeNombresDeAlteradoresFemeninosOjosParpadosInferior.Morpher_FACE_Eyelid_Lower_Height;

		[LabelLocalizado("Eyelid Bottom Define", "US")]
		public static string Morpher_FACE_Eyelid_Bottom_Define => DiccionarioDeNombresDeAlteradoresFemeninosOjosParpadosInferior.Morpher_FACE_Eyelid_Bottom_Define;

		[LabelLocalizado("Right Iris Size", "US")]
		public static string Scaler_Iris_R => DiccionarioDeNombresDeAlteradoresFemeninosOjosIris.Scaler_Iris_R;

		[LabelLocalizado("Left Iris Size", "US")]
		public static string Scaler_Iris_L => DiccionarioDeNombresDeAlteradoresFemeninosOjosIris.Scaler_Iris_L;

		[LabelLocalizado("Right Sclera Size", "US")]
		public static string Scaler_Sclera_R => DiccionarioDeNombresDeAlteradoresFemeninosOjosIris.Scaler_Sclera_R;

		[LabelLocalizado("Left Sclera Size", "US")]
		public static string Scaler_Sclera_L => DiccionarioDeNombresDeAlteradoresFemeninosOjosIris.Scaler_Sclera_L;

		[LabelLocalizado("Upper Eyelashes Length", "US")]
		public static string Morpher_FACE_Eye_Upper_Eyelashes_Length => DiccionarioDeNombresDeAlteradoresFemeninosOjosEyelashes.Morpher_FACE_Eye_Upper_Eyelashes_Length;

		[LabelLocalizado("Lower Eyelashes Length", "US")]
		public static string Morpher_FACE_Eye_Lower_Eyelashes_Length => DiccionarioDeNombresDeAlteradoresFemeninosOjosEyelashes.Morpher_FACE_Eye_Lower_Eyelashes_Length;

		[LabelLocalizado("Eyelashes Style", "US")]
		public static string Textureador_EyeLashes => DiccionarioDeNombresDeAlteradoresFemeninosOjosMateriales.Textureador_EyeLashes;

		[LabelLocalizado("Eyelashes Color", "US")]
		public static string Coloreador_EyeLashes => DiccionarioDeNombresDeAlteradoresFemeninosOjosMateriales.Coloreador_EyeLashes;

		[LabelLocalizado("Right Iris Type", "US")]
		public static string Textureador_Iris_R => DiccionarioDeNombresDeAlteradoresFemeninosOjosMateriales.Textureador_Iris_R;

		[LabelLocalizado("Left Iris Type", "US")]
		public static string Textureador_Iris_L => DiccionarioDeNombresDeAlteradoresFemeninosOjosMateriales.Textureador_Iris_L;

		[LabelLocalizado("Right Iris Color", "US")]
		public static string Coloreador_Iris_R => DiccionarioDeNombresDeAlteradoresFemeninosOjosMateriales.Coloreador_Iris_R;

		[LabelLocalizado("Left Iris Color", "US")]
		public static string Coloreador_Iris_L => DiccionarioDeNombresDeAlteradoresFemeninosOjosMateriales.Coloreador_Iris_L;

		[LabelLocalizado("Right Sclera Color", "US")]
		public static string Coloreador_Sclera_R => DiccionarioDeNombresDeAlteradoresFemeninosOjosMateriales.Coloreador_Sclera_R;

		[LabelLocalizado("Left Sclera Color", "US")]
		public static string Coloreador_Sclera_L => DiccionarioDeNombresDeAlteradoresFemeninosOjosMateriales.Coloreador_Sclera_L;

		[LabelLocalizado("Cheek Bones Height", "US")]
		public static string Morpher_FACE_Cheek_Bones_Height => DiccionarioDeNombresDeAlteradoresFemeninosCheeksGeneral.Morpher_FACE_Cheek_Bones_Height;

		[LabelLocalizado("Cheek Bones Size", "US")]
		public static string Morpher_FACE_Cheek_Bones_Size => DiccionarioDeNombresDeAlteradoresFemeninosCheeksGeneral.Morpher_FACE_Cheek_Bones_Size;

		[LabelLocalizado("Cheek Bones Depth", "US")]
		public static string Morpher_FACE_Cheek_Depth => DiccionarioDeNombresDeAlteradoresFemeninosCheeksGeneral.Morpher_FACE_Cheek_Depth;

		[LabelLocalizado("Cheek Bones Bulge", "US")]
		public static string Morpher_FACE_Cheek_Bones_Bulge => DiccionarioDeNombresDeAlteradoresFemeninosCheeksGeneral.Morpher_FACE_Cheek_Bones_Bulge;

		[LabelLocalizado("Cheek Dimple Crease", "US")]
		public static string Morpher_FACE_Cheek_Dimple_Crease => DiccionarioDeNombresDeAlteradoresFemeninosMejillasGeneral.Morpher_FACE_Cheek_Dimple_Crease;

		[LabelLocalizado("Cheek Mouth Sphincter", "US")]
		public static string Morpher_FACE_Cheek_Mouth_Sphincter => DiccionarioDeNombresDeAlteradoresFemeninosMejillasGeneral.Morpher_FACE_Cheek_Mouth_Sphincter;

		[LabelLocalizado("Cheek Sink", "US")]
		public static string Morpher_FACE_Cheek_Sink => DiccionarioDeNombresDeAlteradoresFemeninosMejillasGeneral.Morpher_FACE_Cheek_Sink;

		[LabelLocalizado("Cheek Inner Crease", "US")]
		public static string Morpher_FACE_Crease_Inner_Cheek => DiccionarioDeNombresDeAlteradoresFemeninosMejillasGeneral.Morpher_FACE_Crease_Inner_Cheek;

		[LabelLocalizado("Cheek Lower Crease", "US")]
		public static string Morpher_FACE_Crease_Lower_Cheek => DiccionarioDeNombresDeAlteradoresFemeninosMejillasGeneral.Morpher_FACE_Crease_Lower_Cheek;

		[LabelLocalizado("Cheek Face Flat", "US")]
		public static string Morpher_FACE_Cheek_Face_Flat => DiccionarioDeNombresDeAlteradoresFemeninosMejillasGeneral.Morpher_FACE_Cheek_Face_Flat;

		[LabelLocalizado("Nose Bone Size", "US")]
		public static string Scaler_Nariz => DiccionarioDeNombresDeAlteradoresFemeninosNarizGeneral.Scaler_Nariz;

		[LabelLocalizado("Nose Position", "US")]
		public static string Desplazador_Nariz => DiccionarioDeNombresDeAlteradoresFemeninosNarizGeneral.Desplazador_Nariz;

		[LabelLocalizado("Nose Chisel", "US")]
		public static string Morpher_FACE_Nose_Chisel_Nose => DiccionarioDeNombresDeAlteradoresFemeninosNarizGeneral.Morpher_FACE_Nose_Chisel_Nose;

		[LabelLocalizado("Nose Pinch", "US")]
		public static string Morpher_FACE_Nose_Pinch => DiccionarioDeNombresDeAlteradoresFemeninosNarizGeneral.Morpher_FACE_Nose_Pinch;

		[LabelLocalizado("Nose Bridge Depth", "US")]
		public static string Morpher_FACE_Nose_Bridge_Depth => DiccionarioDeNombresDeAlteradoresFemeninosNarizSuperior.Morpher_FACE_Nose_Bridge_Depth;

		[LabelLocalizado("Nose Bridge Height", "US")]
		public static string Morpher_FACE_Nose_Bridge_Height => DiccionarioDeNombresDeAlteradoresFemeninosNarizSuperior.Morpher_FACE_Nose_Bridge_Height;

		[LabelLocalizado("Nose Bridge Width", "US")]
		public static string Morpher_FACE_Nose_Ridge_Width => DiccionarioDeNombresDeAlteradoresFemeninosNarizSuperior.Morpher_FACE_Nose_Ridge_Width;

		[LabelLocalizado("Nose Bridge Flatten", "US")]
		public static string Morpher_FACE_Nose_Bridge_Flatten => DiccionarioDeNombresDeAlteradoresFemeninosNarizSuperior.Morpher_FACE_Nose_Bridge_Flatten;

		[LabelLocalizado("Nose Bridge Skew", "US")]
		public static string Morpher_FACE_Nose_Bridge_Skew => DiccionarioDeNombresDeAlteradoresFemeninosNarizMedio.Morpher_FACE_Nose_Bridge_Skew;

		[LabelLocalizado("Nose Bridge Slope", "US")]
		public static string Morpher_FACE_Nose_Bridge_Slope => DiccionarioDeNombresDeAlteradoresFemeninosNarizMedio.Morpher_FACE_Nose_Bridge_Slope;

		[LabelLocalizado("Nose Ridge", "US")]
		public static string Morpher_FACE_Nose_Ridge => DiccionarioDeNombresDeAlteradoresFemeninosNarizMedio.Morpher_FACE_Nose_Ridge;

		[LabelLocalizado("Nose Bump", "US")]
		public static string Morpher_FACE_Nose_Bump => DiccionarioDeNombresDeAlteradoresFemeninosNarizMedio.Morpher_FACE_Nose_Bump;

		[LabelLocalizado("Nose Aquiline", "US")]
		public static string Morpher_FACE_Nose_Aquiline_nose => DiccionarioDeNombresDeAlteradoresFemeninosNarizMedio.Morpher_FACE_Nose_Aquiline_nose;

		[LabelLocalizado("Nose Dorsal Hump", "US")]
		public static string Morpher_FACE_Nose_Dorsal_Hump => DiccionarioDeNombresDeAlteradoresFemeninosNarizMedio.Morpher_FACE_Nose_Dorsal_Hump;

		[LabelLocalizado("Nose Size", "US")]
		public static string Morpher_FACE_Nose_Scale => DiccionarioDeNombresDeAlteradoresFemeninosNarizGeneral.Morpher_FACE_Nose_Scale;

		[LabelLocalizado("Nose Twist", "US")]
		public static string Morpher_FACE_Nose_Twist => DiccionarioDeNombresDeAlteradoresFemeninosNarizInferior.Morpher_FACE_Nose_Twist;

		[LabelLocalizado("Nose Flat", "US")]
		public static string Morpher_FACE_Nose_Flat => DiccionarioDeNombresDeAlteradoresFemeninosNarizPunta.Morpher_FACE_Nose_Flat;

		[LabelLocalizado("Nose Tip Flat", "US")]
		public static string Morpher_FACE_Nose_Tip_Flat => DiccionarioDeNombresDeAlteradoresFemeninosNarizPunta.Morpher_FACE_Nose_Tip_Flat;

		[LabelLocalizado("Nose Tip Round", "US")]
		public static string Morpher_FACE_Nose_Tip_Round => DiccionarioDeNombresDeAlteradoresFemeninosNarizPunta.Morpher_FACE_Nose_Tip_Round;

		[LabelLocalizado("Nose Tip Depth", "US")]
		public static string Morpher_FACE_Nose_Tip_Depth => DiccionarioDeNombresDeAlteradoresFemeninosNarizPunta.Morpher_FACE_Nose_Tip_Depth;

		[LabelLocalizado("Nose Tip Height", "US")]
		public static string Morpher_FACE_Nose_Tip_Height => DiccionarioDeNombresDeAlteradoresFemeninosNarizPunta.Morpher_FACE_Nose_Tip_Height;

		[LabelLocalizado("Nose Tip Slope", "US")]
		public static string Morpher_FACE_Nose_Tip_Slope => DiccionarioDeNombresDeAlteradoresFemeninosNarizPunta.Morpher_FACE_Nose_Tip_Slope;

		[LabelLocalizado("Nose Tip Tone", "US")]
		public static string Morpher_FACE_Nose_Tip_Tone => DiccionarioDeNombresDeAlteradoresFemeninosNarizPunta.Morpher_FACE_Nose_Tip_Tone;

		[LabelLocalizado("Nose Tip Width", "US")]
		public static string Morpher_FACE_Nose_Tip_Width => DiccionarioDeNombresDeAlteradoresFemeninosNarizPunta.Morpher_FACE_Nose_Tip_Width;

		[LabelLocalizado("Nostril Angle", "US")]
		public static string Morpher_FACE_Nostril_Angle => DiccionarioDeNombresDeAlteradoresFemeninosNarizFosas.Morpher_FACE_Nostril_Angle;

		[LabelLocalizado("Nostril Flesh Size", "US")]
		public static string Morpher_FACE_Nostril_Flesh_Size => DiccionarioDeNombresDeAlteradoresFemeninosNarizFosas.Morpher_FACE_Nostril_Flesh_Size;

		[LabelLocalizado("Nostril Height", "US")]
		public static string Morpher_FACE_Nostril_Height => DiccionarioDeNombresDeAlteradoresFemeninosNarizFosas.Morpher_FACE_Nostril_Height;

		[LabelLocalizado("Nostril Scale", "US")]
		public static string Morpher_FACE_Nostril_Scale => DiccionarioDeNombresDeAlteradoresFemeninosNarizFosas.Morpher_FACE_Nostril_Scale;

		[LabelLocalizado("Nostril Flatness", "US")]
		public static string Morpher_FACE_Nostril_Type_A => DiccionarioDeNombresDeAlteradoresFemeninosNarizFosas.Morpher_FACE_Nostril_Type_A;

		[LabelLocalizado("Nostril Width", "US")]
		public static string Morpher_FACE_Nostrils_Width => DiccionarioDeNombresDeAlteradoresFemeninosNarizFosas.Morpher_FACE_Nostrils_Width;

		[LabelLocalizado("Nostril Depth", "US")]
		public static string Morpher_FACE_Nostril_Depth_n => DiccionarioDeNombresDeAlteradoresFemeninosNarizFosas.Morpher_FACE_Nostril_Depth_n;

		[LabelLocalizado("Nose Septum Depth", "US")]
		public static string Morpher_FACE_Nose_Septum_Depth => DiccionarioDeNombresDeAlteradoresFemeninosNarizPulpa.Morpher_FACE_Nose_Septum_Depth;

		[LabelLocalizado("Nose Philtrum Concave", "US")]
		public static string Morpher_FACE_Nose_Philtrum_Concave => DiccionarioDeNombresDeAlteradoresFemeninosNarizPulpa.Morpher_FACE_Nose_Philtrum_Concave;

		[LabelLocalizado("Nose Septum Height", "US")]
		public static string Morpher_FACE_Nose_Septum_Height => DiccionarioDeNombresDeAlteradoresFemeninosNarizPulpa.Morpher_FACE_Nose_Septum_Height;

		[LabelLocalizado("Nose Septum Width", "US")]
		public static string Morpher_FACE_Nose_Septum_Width => DiccionarioDeNombresDeAlteradoresFemeninosNarizPulpa.Morpher_FACE_Nose_Septum_Width;

		[LabelLocalizado("Mouth Angle", "US")]
		public static string Morpher_FACE_Mouth_Angle => DiccionarioDeNombresDeAlteradoresFemeninosBocaGeneral.Morpher_FACE_Mouth_Angle;

		[LabelLocalizado("Mouth Corner", "US")]
		public static string Morpher_FACE_Mouth_Corner_Of_The_Mouth => DiccionarioDeNombresDeAlteradoresFemeninosBocaGeneral.Morpher_FACE_Mouth_Corner_Of_The_Mouth;

		[LabelLocalizado("Mouth Curves", "US")]
		public static string Morpher_FACE_Mouth_Curves => DiccionarioDeNombresDeAlteradoresFemeninosBocaGeneral.Morpher_FACE_Mouth_Curves;

		[LabelLocalizado("Mouth Width", "US")]
		public static string Morpher_FACE_Mouth_Width => DiccionarioDeNombresDeAlteradoresFemeninosBocaGeneral.Morpher_FACE_Mouth_Width;

		[LabelLocalizado("Lips Edge Define", "US")]
		public static string Morpher_FACE_Lip_Edge_Define => DiccionarioDeNombresDeAlteradoresFemeninosBocaLabiosGeneral.Morpher_FACE_Lip_Edge_Define;

		[LabelLocalizado("Lips Tone", "US")]
		public static string Morpher_FACE_Lip_Tone => DiccionarioDeNombresDeAlteradoresFemeninosBocaLabiosGeneral.Morpher_FACE_Lip_Tone;

		[LabelLocalizado("Lips Heart", "US")]
		public static string Morpher_FACE_Lips_Heart => DiccionarioDeNombresDeAlteradoresFemeninosBocaLabiosGeneral.Morpher_FACE_Lips_Heart;

		[LabelLocalizado("Lip Groove Angle", "US")]
		public static string Morpher_FACE_Lip_Upper_Lip_Groove_Angle => DiccionarioDeNombresDeAlteradoresFemeninosBocaLabiosRanura.Morpher_FACE_Lip_Upper_Lip_Groove_Angle;

		[LabelLocalizado("Lip Groove Tone", "US")]
		public static string Morpher_FACE_Lip_Upper_Lip_Groove_Tone => DiccionarioDeNombresDeAlteradoresFemeninosBocaLabiosRanura.Morpher_FACE_Lip_Upper_Lip_Groove_Tone;

		[LabelLocalizado("Lip Groove Width", "US")]
		public static string Morpher_FACE_Lip_Upper_Lip_Groove_Width => DiccionarioDeNombresDeAlteradoresFemeninosBocaLabiosRanura.Morpher_FACE_Lip_Upper_Lip_Groove_Width;

		[LabelLocalizado("Lip Groove Depth", "US")]
		public static string Morpher_FACE_Lip_Upper_Lip_Groove_Depth => DiccionarioDeNombresDeAlteradoresFemeninosBocaLabiosRanura.Morpher_FACE_Lip_Upper_Lip_Groove_Depth;

		[LabelLocalizado("Upper Lip Size", "US")]
		public static string Morpher_FACE_Lip_Upper_Size => DiccionarioDeNombresDeAlteradoresFemeninosBocaLabiosSuperior.Morpher_FACE_Lip_Upper_Size;

		[LabelLocalizado("Lip Peak", "US")]
		public static string Morpher_FACE_Lip_Top_Peak => DiccionarioDeNombresDeAlteradoresFemeninosBocaLabiosSuperior.Morpher_FACE_Lip_Top_Peak;

		[LabelLocalizado("Upper Lip Curves", "US")]
		public static string Morpher_FACE_Lip_Upper_Curves => DiccionarioDeNombresDeAlteradoresFemeninosBocaLabiosSuperior.Morpher_FACE_Lip_Upper_Curves;

		[LabelLocalizado("Upper Lip Middle Fill", "US")]
		public static string Morpher_FACE_Lip_Upper_Lip_Middle_Fill => DiccionarioDeNombresDeAlteradoresFemeninosBocaLabiosSuperior.Morpher_FACE_Lip_Upper_Lip_Middle_Fill;

		[LabelLocalizado("Lower Lip Size", "US")]
		public static string Morpher_FACE_Lip_Lower_Size => DiccionarioDeNombresDeAlteradoresFemeninosBocaLabiosInferior.Morpher_FACE_Lip_Lower_Size;

		[LabelLocalizado("Lower Lip Width", "US")]
		public static string Morpher_FACE_Lip_Lower_Width => DiccionarioDeNombresDeAlteradoresFemeninosBocaLabiosInferior.Morpher_FACE_Lip_Lower_Width;

		[LabelLocalizado("Lower Lip Depth", "US")]
		public static string Morpher_FACE_Lip_Lower_Depth => DiccionarioDeNombresDeAlteradoresFemeninosBocaLabiosInferior.Morpher_FACE_Lip_Lower_Depth;

		[LabelLocalizado("Lips Texture Type", "US")]
		public static string Textureador_NormalLabios => DiccionarioDeNombresDeAlteradoresFemeninosBocaMateriales.Textureador_NormalLabios;

		[LabelLocalizado("Lips Texture", "US")]
		public static string Coloreador_NormalSecondaryLabios => DiccionarioDeNombresDeAlteradoresFemeninosBocaMateriales.Coloreador_NormalSecondaryLabios;

		[LabelLocalizado("Lips Texture 2", "US")]
		public static string Coloreador_NormalLabios => DiccionarioDeNombresDeAlteradoresFemeninosBocaMateriales.Coloreador_NormalLabios;

		[LabelLocalizado("Lips Gloss", "US")]
		public static string Coloreador_BrilloSecondaryLabios => DiccionarioDeNombresDeAlteradoresFemeninosBocaMateriales.Coloreador_BrilloSecondaryLabios;

		[LabelLocalizado("Teeth Color", "US")]
		public static string Coloreador_Dientes => DiccionarioDeNombresDeAlteradoresFemeninosBocaMateriales.Coloreador_Dientes;

		[LabelLocalizado("Lips Color", "US")]
		public static string Coloreador_Labios => DiccionarioDeNombresDeAlteradoresFemeninosBocaMateriales.Coloreador_Labios;

		[LabelLocalizado("Jaw Angle", "US")]
		public static string Morpher_FACE_Jaw_Angle => DiccionarioDeNombresDeAlteradoresFemeninosJawGeneral.Morpher_FACE_Jaw_Angle;

		[LabelLocalizado("Jaw Corner Width", "US")]
		public static string Morpher_FACE_Jaw_Corner_Width => DiccionarioDeNombresDeAlteradoresFemeninosJawGeneral.Morpher_FACE_Jaw_Corner_Width;

		[LabelLocalizado("Jaw Curve", "US")]
		public static string Morpher_FACE_Jaw_Curve => DiccionarioDeNombresDeAlteradoresFemeninosJawGeneral.Morpher_FACE_Jaw_Curve;

		[LabelLocalizado("Jaw Line Depth", "US")]
		public static string Morpher_FACE_Jaw_Line_Depth => DiccionarioDeNombresDeAlteradoresFemeninosJawGeneral.Morpher_FACE_Jaw_Line_Depth;

		[LabelLocalizado("Jaw Size", "US")]
		public static string Morpher_FACE_Jaw_Size => DiccionarioDeNombresDeAlteradoresFemeninosJawGeneral.Morpher_FACE_Jaw_Size;

		[LabelLocalizado("Jaw Define", "US")]
		public static string Morpher_FACE_Jaw_Define => DiccionarioDeNombresDeAlteradoresFemeninosJawGeneral.Morpher_FACE_Jaw_Define;

		[LabelLocalizado("Chin Crease", "US")]
		public static string Morpher_FACE_Chin_Crease => DiccionarioDeNombresDeAlteradoresFemeninosChinGeneral.Morpher_FACE_Chin_Crease;

		[LabelLocalizado("Chin Depth", "US")]
		public static string Morpher_FACE_Chin_Depth => DiccionarioDeNombresDeAlteradoresFemeninosChinGeneral.Morpher_FACE_Chin_Depth;

		[LabelLocalizado("Chin Length", "US")]
		public static string Morpher_FACE_Chin_Length => DiccionarioDeNombresDeAlteradoresFemeninosChinGeneral.Morpher_FACE_Chin_Length;

		[LabelLocalizado("Chin Recede", "US")]
		public static string Morpher_FACE_Chin_Recede => DiccionarioDeNombresDeAlteradoresFemeninosChinGeneral.Morpher_FACE_Chin_Recede;

		[LabelLocalizado("Chin Square", "US")]
		public static string Morpher_FACE_Chin_Square => DiccionarioDeNombresDeAlteradoresFemeninosChinGeneral.Morpher_FACE_Chin_Square;

		[LabelLocalizado("Chin Width", "US")]
		public static string Morpher_FACE_Chin__Width => DiccionarioDeNombresDeAlteradoresFemeninosChinGeneral.Morpher_FACE_Chin__Width;

		[LabelLocalizado("Chin Cleft", "US")]
		public static string Morpher_FACE_Chin_Cleft => DiccionarioDeNombresDeAlteradoresFemeninosChinGeneral.Morpher_FACE_Chin_Cleft;

		[LabelLocalizado("Chin Sharp", "US")]
		public static string Morpher_FACE_Sharp_Chin => DiccionarioDeNombresDeAlteradoresFemeninosChinGeneral.Morpher_FACE_Sharp_Chin;

		[LabelLocalizado("Waist Size", "US")]
		public static string Scaler_Spine01 => DiccionarioDeNombresDeAlteradoresFemeninosWaist_Hip.Scaler_Spine01;

		[LabelLocalizado("Rib Cage Size", "US")]
		public static string Scaler_Spine02 => DiccionarioDeNombresDeAlteradoresFemeninosBodyGeneral.Scaler_Spine02;

		[LabelLocalizado("Right Breast Size", "US")]
		public static string Scaler_Seno_R => DiccionarioDeNombresDeAlteradoresFemeninosSenosGeneral.Scaler_Seno_R;

		[LabelLocalizado("Left Breast Size", "US")]
		public static string Scaler_Seno_L => DiccionarioDeNombresDeAlteradoresFemeninosSenosGeneral.Scaler_Seno_L;

		[LabelLocalizado("Right Nipple Size", "US")]
		public static string Scaler_Pezon_R => DiccionarioDeNombresDeAlteradoresFemeninosSenosGeneral.Scaler_Pezon_R;

		[LabelLocalizado("Left Nipple Size", "US")]
		public static string Scaler_Pezon_L => DiccionarioDeNombresDeAlteradoresFemeninosSenosGeneral.Scaler_Pezon_L;

		[LabelLocalizado("Right Breast Height", "US")]
		public static string DesplazadorAltura_Seno_R => DiccionarioDeNombresDeAlteradoresFemeninosSenosGeneral.DesplazadorAltura_Seno_R;

		[LabelLocalizado("Left Breast Height", "US")]
		public static string DesplazadorAltura_Seno_L => DiccionarioDeNombresDeAlteradoresFemeninosSenosGeneral.DesplazadorAltura_Seno_L;

		[LabelLocalizado("Right Breast Separation", "US")]
		public static string DesplazadorLateral_Seno_R => DiccionarioDeNombresDeAlteradoresFemeninosSenosGeneral.DesplazadorLateral_Seno_R;

		[LabelLocalizado("Left Breast Separation", "US")]
		public static string DesplazadorLateral_Seno_L => DiccionarioDeNombresDeAlteradoresFemeninosSenosGeneral.DesplazadorLateral_Seno_L;

		[LabelLocalizado("Right Breast Rotation", "US")]
		public static string RotadorHorizontal_Seno_R => DiccionarioDeNombresDeAlteradoresFemeninosSenosGeneral.RotadorHorizontal_Seno_R;

		[LabelLocalizado("Left Breast Rotation", "US")]
		public static string RotadorHorizontal_Seno_L => DiccionarioDeNombresDeAlteradoresFemeninosSenosGeneral.RotadorHorizontal_Seno_L;

		[LabelLocalizado("Right Breast Rotation 2", "US")]
		public static string RotadorVertical_Seno_R => DiccionarioDeNombresDeAlteradoresFemeninosSenosGeneral.RotadorVertical_Seno_R;

		[LabelLocalizado("Left Breast Rotation 2", "US")]
		public static string RotadorVertical_Seno_L => DiccionarioDeNombresDeAlteradoresFemeninosSenosGeneral.RotadorVertical_Seno_L;

		[LabelLocalizado("Right Nipple Stretch", "US")]
		public static string Estirador_Pezones_R => DiccionarioDeNombresDeAlteradoresFemeninosSenosGeneral.Estirador_Pezones_R;

		[LabelLocalizado("Left Nipple Stretch", "US")]
		public static string Estirador_Pezones_L => DiccionarioDeNombresDeAlteradoresFemeninosSenosGeneral.Estirador_Pezones_L;

		[LabelLocalizado("Right Nipple Stiffness", "US")]
		public static string Suavizador_Senos_R => DiccionarioDeNombresDeAlteradoresFemeninosSenosGeneral.Suavizador_Senos_R;

		[LabelLocalizado("Left Nipple Stiffness", "US")]
		public static string Suavizador_Senos_L => DiccionarioDeNombresDeAlteradoresFemeninosSenosGeneral.Suavizador_Senos_L;

		[LabelLocalizado("Areola Size", "US")]
		public static string Scaler_SenosAureola => DiccionarioDeNombresDeAlteradoresFemeninosSenosGeneral.Scaler_SenosAureola;

		[Obsolete("reemplazado por tipo de pezones", true)]
		public static string Morpher_DefinicionSenosAureola => DiccionarioDeNombresDeAlteradoresFemeninosSenosGeneral.Morpher_DefinicionSenosAureola;

		[Obsolete("reemplazado por tipo de pezones", true)]
		public static string Morpher_DefinicionSenosNipple => DiccionarioDeNombresDeAlteradoresFemeninosSenosGeneral.Morpher_DefinicionSenosNipple;

		[LabelLocalizado("Nipple Texture", "US")]
		public static string Coloreador_NormalSecondaryPezones => DiccionarioDeNombresDeAlteradoresFemeninosSenosGeneral.Coloreador_NormalSecondaryPezones;

		[LabelLocalizado("Nipple Gloss", "US")]
		public static string Coloreador_BrilloSecondaryPezones => DiccionarioDeNombresDeAlteradoresFemeninosSenosGeneral.Coloreador_BrilloSecondaryPezones;

		[LabelLocalizado("Nipple Color", "US")]
		public static string Coloreador_Pezones => DiccionarioDeNombresDeAlteradoresFemeninosSenosGeneral.Coloreador_Pezones;

		[LabelLocalizado("Nipple Type", "US")]
		public static string Textureador_Pezones => DiccionarioDeNombresDeAlteradoresFemeninosSenosGeneral.Textureador_Pezones;

		[LabelLocalizado("Right Upper Arms Size", "US")]
		public static string Scaler_BrazoSuperior_R => DiccionarioDeNombresDeAlteradoresFemeninosArms.Scaler_BrazoSuperior_R;

		[LabelLocalizado("Left Upper Arms Size", "US")]
		public static string Scaler_BrazoSuperior_L => DiccionarioDeNombresDeAlteradoresFemeninosArms.Scaler_BrazoSuperior_L;

		[LabelLocalizado("Right Upper Forearm Size", "US")]
		public static string Scaler_AnteBrazoSuperior_R => DiccionarioDeNombresDeAlteradoresFemeninosArms.Scaler_AnteBrazoSuperior_R;

		[LabelLocalizado("Left Upper Forearm Size", "US")]
		public static string Scaler_AnteBrazoSuperior_L => DiccionarioDeNombresDeAlteradoresFemeninosArms.Scaler_AnteBrazoSuperior_L;

		[LabelLocalizado("Right Lower Arms Size", "US")]
		public static string Scaler_AnteBrazoInferior_R => DiccionarioDeNombresDeAlteradoresFemeninosArms.Scaler_AnteBrazoInferior_R;

		[LabelLocalizado("Left Lower Arms Size", "US")]
		public static string Scaler_AnteBrazoInferior_L => DiccionarioDeNombresDeAlteradoresFemeninosArms.Scaler_AnteBrazoInferior_L;

		[LabelLocalizado("Right Lower Forearm Size", "US")]
		public static string Scaler_BrazoInferior_R => DiccionarioDeNombresDeAlteradoresFemeninosArms.Scaler_BrazoInferior_R;

		[LabelLocalizado("Left Lower Forearm Size", "US")]
		public static string Scaler_BrazoInferior_L => DiccionarioDeNombresDeAlteradoresFemeninosArms.Scaler_BrazoInferior_L;

		[LabelLocalizado("Right Hand Size", "US")]
		public static string Scaler_Mano_R => DiccionarioDeNombresDeAlteradoresFemeninosArms.Scaler_Mano_R;

		[LabelLocalizado("Left Hand Size", "US")]
		public static string Scaler_Mano_L => DiccionarioDeNombresDeAlteradoresFemeninosArms.Scaler_Mano_L;

		[LabelLocalizado("Right Index Finger Position", "US")]
		public static string Desplazador_indice_R => DiccionarioDeNombresDeAlteradoresFemeninosArms.Desplazador_indice_R;

		[LabelLocalizado("Left Index Finger Position", "US")]
		public static string Desplazador_indice_L => DiccionarioDeNombresDeAlteradoresFemeninosArms.Desplazador_indice_L;

		[LabelLocalizado("Right Middle Finger Position", "US")]
		public static string Desplazador_Corazon_R => DiccionarioDeNombresDeAlteradoresFemeninosArms.Desplazador_Corazon_R;

		[LabelLocalizado("Left Middle Finger Position", "US")]
		public static string Desplazador_Corazon_L => DiccionarioDeNombresDeAlteradoresFemeninosArms.Desplazador_Corazon_L;

		[LabelLocalizado("Right Ring Finger Position", "US")]
		public static string Desplazador_Angular_R => DiccionarioDeNombresDeAlteradoresFemeninosArms.Desplazador_Angular_R;

		[LabelLocalizado("Left Ring Finger Position", "US")]
		public static string Desplazador_Angular_L => DiccionarioDeNombresDeAlteradoresFemeninosArms.Desplazador_Angular_L;

		[LabelLocalizado("Right Little Finger Position", "US")]
		public static string Desplazador_Meñique_R => DiccionarioDeNombresDeAlteradoresFemeninosArms.Desplazador_Meñique_R;

		[LabelLocalizado("Left Little Finger Position", "US")]
		public static string Desplazador_Meñique_L => DiccionarioDeNombresDeAlteradoresFemeninosArms.Desplazador_Meñique_L;

		[LabelLocalizado("Right Hip Size", "US")]
		public static string Scaler_PelvisLat_R => DiccionarioDeNombresDeAlteradoresFemeninosWaist_Hip.Scaler_PelvisLat_R;

		[LabelLocalizado("Left Hip Size", "US")]
		public static string Scaler_PelvisLat_L => DiccionarioDeNombresDeAlteradoresFemeninosWaist_Hip.Scaler_PelvisLat_L;

		[LabelLocalizado("Right Hip Position", "US")]
		public static string Desplazador_PelvisLat_R => DiccionarioDeNombresDeAlteradoresFemeninosWaist_Hip.Desplazador_PelvisLat_R;

		[LabelLocalizado("Left Hip Position", "US")]
		public static string Desplazador_PelvisLat_L => DiccionarioDeNombresDeAlteradoresFemeninosWaist_Hip.Desplazador_PelvisLat_L;

		[LabelLocalizado("Right Glute Size", "US")]
		public static string Scaler_Nalga_R => DiccionarioDeNombresDeAlteradoresFemeninosNalgasGeneral.Scaler_Nalga_R;

		[LabelLocalizado("Right Glute Position", "US")]
		public static string Desplazador_Nalga_R => DiccionarioDeNombresDeAlteradoresFemeninosNalgasGeneral.Desplazador_Nalga_R;

		[LabelLocalizado("Left Glute Size", "US")]
		public static string Scaler_Nalga_L => DiccionarioDeNombresDeAlteradoresFemeninosNalgasGeneral.Scaler_Nalga_L;

		[LabelLocalizado("Left Glute Position", "US")]
		public static string Desplazador_Nalga_L => DiccionarioDeNombresDeAlteradoresFemeninosNalgasGeneral.Desplazador_Nalga_L;

		[LabelLocalizado("Right Glute Stiffness", "US")]
		public static string Suavizador_Nalga_R => DiccionarioDeNombresDeAlteradoresFemeninosNalgasGeneral.Suavizador_Nalga_R;

		[LabelLocalizado("Left Glute Stiffness", "US")]
		public static string Suavizador_Nalga_L => DiccionarioDeNombresDeAlteradoresFemeninosNalgasGeneral.Suavizador_Nalga_L;

		[LabelLocalizado("Right Glute Rotation", "US")]
		public static string Disminuyente_RotacionNalga_R => DiccionarioDeNombresDeAlteradoresFemeninosNalgasGeneral.Disminuyente_RotacionNalga_R;

		[LabelLocalizado("Left Glute Rotation", "US")]
		public static string Disminuyente_RotacionNalga_L => DiccionarioDeNombresDeAlteradoresFemeninosNalgasGeneral.Disminuyente_RotacionNalga_L;

		[LabelLocalizado("Right Glute Aperture", "US")]
		public static string Desplazador_GlutenAperture_R => DiccionarioDeNombresDeAlteradoresFemeninosNalgasGeneral.Desplazador_GlutenAperture_R;

		[LabelLocalizado("Left Glute Aperture", "US")]
		public static string Desplazador_GlutenAperture_L => DiccionarioDeNombresDeAlteradoresFemeninosNalgasGeneral.Desplazador_GlutenAperture_L;

		[LabelLocalizado("Anus Position", "US")]
		public static string Desplazador_Anus => DiccionarioDeNombresDeAlteradoresFemeninosAnusGeneral.Desplazador_Anus;

		[LabelLocalizado("Anus Rotation", "US")]
		public static string Rotador_Anus => DiccionarioDeNombresDeAlteradoresFemeninosAnusGeneral.Rotador_Anus;

		[LabelLocalizado("Anus Size", "US")]
		public static string Scaler_Anus => DiccionarioDeNombresDeAlteradoresFemeninosAnusGeneral.Scaler_Anus;

		[LabelLocalizado("Anus Wear", "US")]
		public static string Controller_AnusDesgaste => DiccionarioDeNombresDeAlteradoresFemeninosAnusGeneral.Controller_AnusDesgaste;

		[LabelLocalizado("Anus Depth (Obsolete)", "US")]
		public static string Controller_AnusProfundidadVirtual => DiccionarioDeNombresDeAlteradoresFemeninosAnusGeneral.Controller_AnusProfundidadVirtual;

		[LabelLocalizado("Anus Width", "US")]
		public static string Controller_AnusAperturaVirtual => DiccionarioDeNombresDeAlteradoresFemeninosAnusGeneral.Controller_AnusAperturaVirtual;

		[LabelLocalizado("Anus Shape A", "US")]
		public static string Morpher_AnusIrregularidadA => DiccionarioDeNombresDeAlteradoresFemeninosAnusGeneral.Morpher_AnusIrregularidadA;

		[LabelLocalizado("Anus Shape B", "US")]
		public static string Morpher_AnusIrregularidadB => DiccionarioDeNombresDeAlteradoresFemeninosAnusGeneral.Morpher_AnusIrregularidadB;

		[LabelLocalizado("Anus Shape C", "US")]
		public static string Morpher_AnusIrregularidadC => DiccionarioDeNombresDeAlteradoresFemeninosAnusGeneral.Morpher_AnusIrregularidadC;

		[LabelLocalizado("Anus Shape D", "US")]
		public static string Morpher_AnusIrregularidadD => DiccionarioDeNombresDeAlteradoresFemeninosAnusGeneral.Morpher_AnusIrregularidadD;

		[LabelLocalizado("Anus Shape E", "US")]
		public static string Morpher_AnusArrugasA => DiccionarioDeNombresDeAlteradoresFemeninosAnusGeneral.Morpher_AnusArrugasA;

		[LabelLocalizado("Anus Depth", "US")]
		public static string Morpher_AnusProfundidad => DiccionarioDeNombresDeAlteradoresFemeninosAnusGeneral.Morpher_AnusProfundidad;

		[LabelLocalizado("Perineum Texture", "US")]
		public static string Morpher_AnusConeccion => DiccionarioDeNombresDeAlteradoresFemeninosAnusGeneral.Morpher_AnusConeccion;

		[LabelLocalizado("Anus Texture", "US")]
		public static string Coloreador_NormalSecondaryAnus => DiccionarioDeNombresDeAlteradoresFemeninosAnusGeneral.Coloreador_NormalSecondaryAnus;

		[LabelLocalizado("Anus Gloss", "US")]
		public static string Coloreador_BrilloSecondaryAnus => DiccionarioDeNombresDeAlteradoresFemeninosAnusGeneral.Coloreador_BrilloSecondaryAnus;

		[LabelLocalizado("Anus Color", "US")]
		public static string Coloreador_Ano => DiccionarioDeNombresDeAlteradoresFemeninosAnusGeneral.Coloreador_Ano;

		[LabelLocalizado("Interstines Size", "US")]
		public static string Scaler_Intestines => DiccionarioDeNombresDeAlteradoresFemeninosAnusGeneral.Scaler_Intestines;

		[LabelLocalizado("Interstines Variation a", "US")]
		public static string Morpher_IntestinesVar1 => DiccionarioDeNombresDeAlteradoresFemeninosAnusGeneral.Morpher_IntestinesVar1;

		[LabelLocalizado("Interstines Variation b", "US")]
		public static string Morpher_IntestinesVar2 => DiccionarioDeNombresDeAlteradoresFemeninosAnusGeneral.Morpher_IntestinesVar2;

		[LabelLocalizado("Interstines Variation c", "US")]
		public static string Morpher_IntestinesVar3 => DiccionarioDeNombresDeAlteradoresFemeninosAnusGeneral.Morpher_IntestinesVar3;

		[LabelLocalizado("Vagina Rotation", "US")]
		public static string Rotador_Vag => DiccionarioDeNombresDeAlteradoresFemeninosVaginaGeneral.Rotador_Vag;

		[LabelLocalizado("Vagina Wear", "US")]
		public static string Controller_VagDesgaste => DiccionarioDeNombresDeAlteradoresFemeninosVaginaGeneral.Controller_VagDesgaste;

		[LabelLocalizado("Vagina Depth (Obsolete)", "US")]
		public static string Controller_VagProfundidadVirtual => DiccionarioDeNombresDeAlteradoresFemeninosVaginaGeneral.Controller_VagProfundidadVirtual;

		[LabelLocalizado("Vagina Width", "US")]
		public static string Controller_VagAperturaVirtual => DiccionarioDeNombresDeAlteradoresFemeninosVaginaGeneral.Controller_VagAperturaVirtual;

		[LabelLocalizado("Vagina Size", "US")]
		public static string Scaler_VagHole => DiccionarioDeNombresDeAlteradoresFemeninosVaginaGeneral.Scaler_VagHole;

		[LabelLocalizado("Labia Size", "US")]
		public static string Scaler_VagLabia => DiccionarioDeNombresDeAlteradoresFemeninosVaginaGeneral.Scaler_VagLabia;

		[LabelLocalizado("Clitoris Size", "US")]
		public static string Scaler_BaseClitoris => DiccionarioDeNombresDeAlteradoresFemeninosVaginaGeneral.Scaler_BaseClitoris;

		[LabelLocalizado("Clitoris Tip Proyection", "US")]
		public static string Scaler_PuntaClitoris => DiccionarioDeNombresDeAlteradoresFemeninosVaginaGeneral.Scaler_PuntaClitoris;

		[LabelLocalizado("Urethra Size", "US")]
		public static string Scaler_Uretra => DiccionarioDeNombresDeAlteradoresFemeninosVaginaGeneral.Scaler_Uretra;

		[LabelLocalizado("Right Labia Stiffness", "US")]
		public static string Controller_VagLabiaFirmesaR => DiccionarioDeNombresDeAlteradoresFemeninosVaginaGeneral.Controller_VagLabiaFirmesaR;

		[LabelLocalizado("Left Labia Stiffness", "US")]
		public static string Controller_VagLabiaFirmesaL => DiccionarioDeNombresDeAlteradoresFemeninosVaginaGeneral.Controller_VagLabiaFirmesaL;

		[LabelLocalizado("Left Labia Nearness", "US")]
		public static string Morpher_VagLavAperturaL => DiccionarioDeNombresDeAlteradoresFemeninosVaginaGeneral.Morpher_VagLavAperturaL;

		[LabelLocalizado("Right Labia Nearness", "US")]
		public static string Morpher_VagLavAperturaR => DiccionarioDeNombresDeAlteradoresFemeninosVaginaGeneral.Morpher_VagLavAperturaR;

		[LabelLocalizado("Vagina Define", "US")]
		public static string Morpher_VagHoleContraste => DiccionarioDeNombresDeAlteradoresFemeninosVaginaGeneral.Morpher_VagHoleContraste;

		[LabelLocalizado("Outer Lower Labia Thickness", "US")]
		public static string Morpher_VagLavAnchoBajos => DiccionarioDeNombresDeAlteradoresFemeninosVaginaGeneral.Morpher_VagLavAnchoBajos;

		[LabelLocalizado("Outer Middle Labia Thickness", "US")]
		public static string Morpher_VagLavAnchoMedios => DiccionarioDeNombresDeAlteradoresFemeninosVaginaGeneral.Morpher_VagLavAnchoMedios;

		[LabelLocalizado("Outer Upper Labia Thickness", "US")]
		public static string Morpher_VagLavAnchoAltos => DiccionarioDeNombresDeAlteradoresFemeninosVaginaGeneral.Morpher_VagLavAnchoAltos;

		[LabelLocalizado("Labia Height", "US")]
		public static string Morpher_VagLavAltura => DiccionarioDeNombresDeAlteradoresFemeninosVaginaGeneral.Morpher_VagLavAltura;

		[LabelLocalizado("Inner Lower Labia Thickness", "US")]
		public static string Morpher_VagLavAnchoDentroBajos => DiccionarioDeNombresDeAlteradoresFemeninosVaginaGeneral.Morpher_VagLavAnchoDentroBajos;

		[LabelLocalizado("Inner Middle Labia Thickness", "US")]
		public static string Morpher_VagLavAnchoDentroMedios => DiccionarioDeNombresDeAlteradoresFemeninosVaginaGeneral.Morpher_VagLavAnchoDentroMedios;

		[LabelLocalizado("Inner Upper Labia Thickness", "US")]
		public static string Morpher_VagLavAnchoDentroAltos => DiccionarioDeNombresDeAlteradoresFemeninosVaginaGeneral.Morpher_VagLavAnchoDentroAltos;

		[LabelLocalizado("Labia Shape A", "US")]
		public static string Morpher_VagLavIrregularidadA => DiccionarioDeNombresDeAlteradoresFemeninosVaginaGeneral.Morpher_VagLavIrregularidadA;

		[LabelLocalizado("Labia Shape B", "US")]
		public static string Morpher_VagLavIrregularidadB => DiccionarioDeNombresDeAlteradoresFemeninosVaginaGeneral.Morpher_VagLavIrregularidadB;

		[LabelLocalizado("Labia Shape C", "US")]
		public static string Morpher_VagLavIrregularidadC => DiccionarioDeNombresDeAlteradoresFemeninosVaginaGeneral.Morpher_VagLavIrregularidadC;

		[LabelLocalizado("Vagina Shape A", "US")]
		public static string Morpher_VagHoleIrregularidadA => DiccionarioDeNombresDeAlteradoresFemeninosVaginaGeneral.Morpher_VagHoleIrregularidadA;

		[LabelLocalizado("Vagina Shape B", "US")]
		public static string Morpher_VagHoleIrregularidadB => DiccionarioDeNombresDeAlteradoresFemeninosVaginaGeneral.Morpher_VagHoleIrregularidadB;

		[LabelLocalizado("Vagina Shape C", "US")]
		public static string Morpher_VagHoleIrregularidadC => DiccionarioDeNombresDeAlteradoresFemeninosVaginaGeneral.Morpher_VagHoleIrregularidadC;

		[LabelLocalizado("Vagina Shape D", "US")]
		public static string Morpher_VagHoleAbierto => DiccionarioDeNombresDeAlteradoresFemeninosVaginaGeneral.Morpher_VagHoleAbierto;

		[LabelLocalizado("Vagina Shape E", "US")]
		public static string Morpher_VagHoleCerrado => DiccionarioDeNombresDeAlteradoresFemeninosVaginaGeneral.Morpher_VagHoleCerrado;

		[LabelLocalizado("Vagina Texture", "US")]
		public static string Coloreador_NormalSecondaryVag => DiccionarioDeNombresDeAlteradoresFemeninosVaginaGeneral.Coloreador_NormalSecondaryVag;

		[LabelLocalizado("Vagina Gloss", "US")]
		public static string Coloreador_BrilloSecondaryVag => DiccionarioDeNombresDeAlteradoresFemeninosVaginaGeneral.Coloreador_BrilloSecondaryVag;

		[LabelLocalizado("Vagina Color", "US")]
		public static string Coloreador_Vag => DiccionarioDeNombresDeAlteradoresFemeninosVaginaGeneral.Coloreador_Vag;

		[LabelLocalizado("Pubes Style", "US")]
		public static string Textureador_Pubes => DiccionarioDeNombresDeAlteradoresFemeninosPubesForma.Textureador_Pubes;

		[LabelLocalizado("Pubes Color", "US")]
		public static string Coloreador_Pubes => DiccionarioDeNombresDeAlteradoresFemeninosPubesMateriales.Coloreador_Pubes;

		[LabelLocalizado("Pubes Toggle", "US")]
		public static string Toggleador_Pubes => DiccionarioDeNombresDeAlteradoresFemeninosPubesForma.Toggleador_Pubes;

		[LabelLocalizado("Uterus Size", "US")]
		public static string Scale_Uterus => DiccionarioDeNombresDeAlteradoresFemeninosVaginaGeneral.Scaler_UterusSize;

		[LabelLocalizado("Uterus Thickness", "US")]
		public static string Morpher_UterusThickness => DiccionarioDeNombresDeAlteradoresFemeninosVaginaGeneral.Morpher_UterusThickness;

		[LabelLocalizado("Birth Canal V Folds a", "US")]
		public static string Morpher_BirthCanalVFolds1 => DiccionarioDeNombresDeAlteradoresFemeninosVaginaGeneral.Morpher_BirthCanalVFolds1;

		[LabelLocalizado("Birth Canal V Folds b", "US")]
		public static string Morpher_BirthCanalVFolds2 => DiccionarioDeNombresDeAlteradoresFemeninosVaginaGeneral.Morpher_BirthCanalVFolds2;

		[LabelLocalizado("Birth Canal H Folds a", "US")]
		public static string Morpher_BirthCanalHFolds1 => DiccionarioDeNombresDeAlteradoresFemeninosVaginaGeneral.Morpher_BirthCanalHFolds1;

		[LabelLocalizado("Birth Canal H Folds b", "US")]
		public static string Morpher_BirthCanalHFolds2 => DiccionarioDeNombresDeAlteradoresFemeninosVaginaGeneral.Morpher_BirthCanalHFolds2;

		[LabelLocalizado("Birth Canal Urethra", "US")]
		public static string Morpher_BirthCanalCama => DiccionarioDeNombresDeAlteradoresFemeninosVaginaGeneral.Morpher_CanalCama;

		[LabelLocalizado("Birth Canal Rugae A", "US")]
		public static string Morpher_BirthCanalRugaeA => DiccionarioDeNombresDeAlteradoresFemeninosVaginaGeneral.Morpher_CanalRugaeA;

		[LabelLocalizado("Birth Canal Rugae B", "US")]
		public static string Morpher_BirthCanalRugaeB => DiccionarioDeNombresDeAlteradoresFemeninosVaginaGeneral.Morpher_CanalRugaeB;

		[LabelLocalizado("Birth Canal A Thickness", "US")]
		public static string Morpher_BirthCanal000Thickness => DiccionarioDeNombresDeAlteradoresFemeninosVaginaGeneral.Morpher_Canal000Ancho;

		[LabelLocalizado("Birth Canal B Thickness", "US")]
		public static string Morpher_BirthCanal001Thickness => DiccionarioDeNombresDeAlteradoresFemeninosVaginaGeneral.Morpher_Canal001Ancho;

		[LabelLocalizado("Birth Canal C Thickness", "US")]
		public static string Morpher_BirthCanal002Thickness => DiccionarioDeNombresDeAlteradoresFemeninosVaginaGeneral.Morpher_Canal002Ancho;

		[LabelLocalizado("Birth Canal D Thickness", "US")]
		public static string Morpher_BirthCanal003Thickness => DiccionarioDeNombresDeAlteradoresFemeninosVaginaGeneral.Morpher_Canal003Ancho;

		[LabelLocalizado("Birth Canal E Thickness", "US")]
		public static string Morpher_BirthCanal004Thickness => DiccionarioDeNombresDeAlteradoresFemeninosVaginaGeneral.Morpher_Canal004Ancho;

		[LabelLocalizado("Birth Canal F Thickness", "US")]
		public static string Morpher_BirthCanal005Thickness => DiccionarioDeNombresDeAlteradoresFemeninosVaginaGeneral.Morpher_Canal005Ancho;

		[LabelLocalizado("Birth Canal A Rotation", "US")]
		public static string Morpher_BirthCanal000Rotation => DiccionarioDeNombresDeAlteradoresFemeninosVaginaGeneral.Morpher_Canal000Rot;

		[LabelLocalizado("Birth Canal B Rotation", "US")]
		public static string Morpher_BirthCanal001Rotation => DiccionarioDeNombresDeAlteradoresFemeninosVaginaGeneral.Morpher_Canal001Rot;

		[LabelLocalizado("Birth Canal C Rotation", "US")]
		public static string Morpher_BirthCanal002Rotation => DiccionarioDeNombresDeAlteradoresFemeninosVaginaGeneral.Morpher_Canal002Rot;

		[LabelLocalizado("Birth Canal D Rotation", "US")]
		public static string Morpher_BirthCanal003Rotation => DiccionarioDeNombresDeAlteradoresFemeninosVaginaGeneral.Morpher_Canal003Rot;

		[LabelLocalizado("Birth Canal E Rotation", "US")]
		public static string Morpher_BirthCanal004Rotation => DiccionarioDeNombresDeAlteradoresFemeninosVaginaGeneral.Morpher_Canal004Rot;

		[LabelLocalizado("Birth Canal F Rotation", "US")]
		public static string Morpher_BirthCanal005Rotation => DiccionarioDeNombresDeAlteradoresFemeninosVaginaGeneral.Morpher_Canal005Rot;

		[LabelLocalizado("Around Cervix Folds a", "US")]
		public static string Morpher_CapsulaPliegue1 => DiccionarioDeNombresDeAlteradoresFemeninosVaginaGeneral.Morpher_CapsulaPliegue1;

		[LabelLocalizado("Around Cervix Folds b", "US")]
		public static string Morpher_CapsulaPliegue2 => DiccionarioDeNombresDeAlteradoresFemeninosVaginaGeneral.Morpher_CapsulaPliegue2;

		[LabelLocalizado("Around Cervix Folds c", "US")]
		public static string Morpher_CapsulaPliegue3 => DiccionarioDeNombresDeAlteradoresFemeninosVaginaGeneral.Morpher_CapsulaPliegue3;

		[LabelLocalizado("Around Cervix Folds d", "US")]
		public static string Morpher_CapsulaPliegue4 => DiccionarioDeNombresDeAlteradoresFemeninosVaginaGeneral.Morpher_CapsulaPliegue4;

		[LabelLocalizado("Around Cervix Folds e", "US")]
		public static string Morpher_CapsulaPliegue5 => DiccionarioDeNombresDeAlteradoresFemeninosVaginaGeneral.Morpher_CapsulaPliegue5;

		[LabelLocalizado("Around Cervix variation a", "US")]
		public static string Morpher_CapsulaVar1 => DiccionarioDeNombresDeAlteradoresFemeninosVaginaGeneral.Morpher_CapsulaVar1;

		[LabelLocalizado("Around Cervix variation b", "US")]
		public static string Morpher_CapsulaVar2 => DiccionarioDeNombresDeAlteradoresFemeninosVaginaGeneral.Morpher_CapsulaVar2;

		[LabelLocalizado("Around Cervix variation c", "US")]
		public static string Morpher_CapsulaVar3 => DiccionarioDeNombresDeAlteradoresFemeninosVaginaGeneral.Morpher_CapsulaVar3;

		[LabelLocalizado("Around Cervix Thickness", "US")]
		public static string Morpher_CapsulaAper => DiccionarioDeNombresDeAlteradoresFemeninosVaginaGeneral.Morpher_CapsulaAper;

		[LabelLocalizado("Cervix Size", "US")]
		public static string Morpher_CervixSize => DiccionarioDeNombresDeAlteradoresFemeninosVaginaGeneral.Morpher_CervixSize;

		[LabelLocalizado("Cervix projection", "US")]
		public static string Morpher_CervixProyeccion => DiccionarioDeNombresDeAlteradoresFemeninosVaginaGeneral.Morpher_CervixProyeccion;

		[LabelLocalizado("Cervix Var a", "US")]
		public static string Morpher_CervixVar1 => DiccionarioDeNombresDeAlteradoresFemeninosVaginaGeneral.Morpher_CervixVar1;

		[LabelLocalizado("Cervix Var b", "US")]
		public static string Morpher_CervixVar2 => DiccionarioDeNombresDeAlteradoresFemeninosVaginaGeneral.Morpher_CervixVar2;

		[LabelLocalizado("Cervix Var c", "US")]
		public static string Morpher_CervixVar3 => DiccionarioDeNombresDeAlteradoresFemeninosVaginaGeneral.Morpher_CervixVar3;

		[LabelLocalizado("Cervix Var d", "US")]
		public static string Morpher_CervixVar4 => DiccionarioDeNombresDeAlteradoresFemeninosVaginaGeneral.Morpher_CervixVar4;

		[LabelLocalizado("Cervix Var e", "US")]
		[LabelLocalizado("Right Upper Leg Position", "US")]
		public static string Desplazador_DePivotDePiernas_R => DiccionarioDeNombresDeAlteradoresFemeninosEntrepiernaGap.Desplazador_DePivotDePiernas_R;

		[LabelLocalizado("Left Upper Leg Position", "US")]
		public static string Desplazador_DePivotDePiernas_L => DiccionarioDeNombresDeAlteradoresFemeninosEntrepiernaGap.Desplazador_DePivotDePiernas_L;

		[LabelLocalizado("Right Upper Leg Size", "US")]
		public static string Scaler_PiernaSuperior_R => DiccionarioDeNombresDeAlteradoresFemeninosLegs.Scaler_PiernaSuperior_R;

		[LabelLocalizado("Right Upper Calf Size", "US")]
		public static string Scaler_CanillaSuperior_R => DiccionarioDeNombresDeAlteradoresFemeninosLegs.Scaler_CanillaSuperior_R;

		[LabelLocalizado("Left Upper Leg Size", "US")]
		public static string Scaler_PiernaSuperior_L => DiccionarioDeNombresDeAlteradoresFemeninosLegs.Scaler_PiernaSuperior_L;

		[LabelLocalizado("Left Upper Calf Size", "US")]
		public static string Scaler_CanillaSuperior_L => DiccionarioDeNombresDeAlteradoresFemeninosLegs.Scaler_CanillaSuperior_L;

		[LabelLocalizado("Right Lower Leg Size", "US")]
		public static string Scaler_PiernaInferior_R => DiccionarioDeNombresDeAlteradoresFemeninosLegs.Scaler_PiernaInferior_R;

		[LabelLocalizado("Right Lower Calf Size", "US")]
		public static string Scaler_CanillaInferior_R => DiccionarioDeNombresDeAlteradoresFemeninosLegs.Scaler_CanillaInferior_R;

		[LabelLocalizado("Left Lower Leg Size", "US")]
		public static string Scaler_PiernaInferior_L => DiccionarioDeNombresDeAlteradoresFemeninosLegs.Scaler_PiernaInferior_L;

		[LabelLocalizado("Left Lower Calf Size", "US")]
		public static string Scaler_CanillaInferior_L => DiccionarioDeNombresDeAlteradoresFemeninosLegs.Scaler_CanillaInferior_L;

		[LabelLocalizado("Right Foot Size", "US")]
		public static string Scaler_Pie_R => DiccionarioDeNombresDeAlteradoresFemeninosLegs.Scaler_Pie_R;

		[LabelLocalizado("Left Foot Size", "US")]
		public static string Scaler_Pie_L => DiccionarioDeNombresDeAlteradoresFemeninosLegs.Scaler_Pie_L;

		[LabelLocalizado("Makeup Style", "US")]
		public static string Textureador_HeadDecals => DiccionarioDeNombresDeAlteradoresFemeninosPielGeneral.Textureador_HeadDecals;

		[LabelLocalizado("Makeup Opacity", "US")]
		public static string Textureador_HeadDecalsAlpha => DiccionarioDeNombresDeAlteradoresFemeninosPielGeneral.Textureador_HeadDecalsAlpha;

		[LabelLocalizado("TODO", "US")]
		public static string Textureador_BodyDecals => DiccionarioDeNombresDeAlteradoresFemeninosPielGeneral.Textureador_BodyDecals;

		[LabelLocalizado("Skin Type", "US")]
		public static string Textureador_MainPiel => DiccionarioDeNombresDeAlteradoresFemeninosPielGeneral.Textureador_MainPiel;

		[LabelLocalizado("Skin Color", "US")]
		public static string Coloreador_MainPiel => DiccionarioDeNombresDeAlteradoresFemeninosPielGeneral.Coloreador_MainPiel;

		[LabelLocalizado("Skin Texture", "US")]
		public static string Coloreador_NormalMainPiel => DiccionarioDeNombresDeAlteradoresFemeninosPielGeneral.Coloreador_NormalMainPiel;

		[LabelLocalizado("Skin Texture Shadow", "US")]
		public static string Coloreador_OclusionMainPiel => DiccionarioDeNombresDeAlteradoresFemeninosPielGeneral.Coloreador_OclusionMainPiel;

		[LabelLocalizado("Skin Gloss", "US")]
		public static string Coloreador_BrilloMainPiel => DiccionarioDeNombresDeAlteradoresFemeninosPielGeneral.Coloreador_BrilloMainPiel;

		[Obsolete]
		public static string Coloreador_BrilloParticulaSizeMainPiel => DiccionarioDeNombresDeAlteradoresFemeninosPielGeneral.Coloreador_BrilloParticulaSizeMainPiel;

		[Obsolete]
		public static string Coloreador_BrilloParticulaIntensidadMainPiel => DiccionarioDeNombresDeAlteradoresFemeninosPielGeneral.Coloreador_BrilloParticulaIntensidadMainPiel;

		[Obsolete]
		public static string Coloreador_BrilloParticulaDensidadMainPiel => DiccionarioDeNombresDeAlteradoresFemeninosPielGeneral.Coloreador_BrilloParticulaDensidadMainPiel;

		[LabelLocalizado("Skin Pores Texture", "US")]
		public static string Coloreador_NormalSecondaryMainPiel => DiccionarioDeNombresDeAlteradoresFemeninosPielGeneral.Coloreador_NormalSecondaryMainPiel;

		[LabelLocalizado("Finger Nails Color", "US")]
		public static string Coloreador_FingerNails => DiccionarioDeNombresDeAlteradoresFemeninosPielGeneral.Coloreador_FingerNails;

		[LabelLocalizado("Toe Nails Color", "US")]
		public static string Coloreador_ToeNails => DiccionarioDeNombresDeAlteradoresFemeninosPielGeneral.Coloreador_ToeNails;

		[LabelLocalizado("Vagina Physics Friction", "US")]
		public static string PhysicsTextureador_VagFriccion => DiccionarioDeNombresDeAlteradoresFemeninosVaginaGeneral.PhysicsTextureador_VagFriccion;

		[LabelLocalizado("Anus Physics Friction", "US")]
		public static string PhysicsTextureador_AnusFriccion => DiccionarioDeNombresDeAlteradoresFemeninosAnusGeneral.PhysicsTextureador_AnusFriccion;

		[LabelLocalizado("Skin Physics Friction", "US")]
		public static string PhysicsTextureador_PielFriccion => DiccionarioDeNombresDeAlteradoresFemeninosPielGeneral.PhysicsTextureador_PielFriccion;

		[LabelLocalizado("Mouth Inhalation Rate", "US")]
		public static string Virtual_FreqToBocaInha => DiccionarioDeNombresDeAlteradoresFemeninosBodyGeneral.Virtual_FreqToBocaInha;

		[LabelLocalizado("Mouth Exhalation Rate", "US")]
		public static string Virtual_FreqToBocaExha => DiccionarioDeNombresDeAlteradoresFemeninosBodyGeneral.Virtual_FreqToBocaExha;

		[LabelLocalizado("Nose Sound Volume", "US")]
		public static string Virtual_VolNasal => DiccionarioDeNombresDeAlteradoresFemeninosNarizSonido.Virtual_VolNasal;

		[LabelLocalizado("Mouth Sound Volume", "US")]
		public static string Virtual_VolBocal => DiccionarioDeNombresDeAlteradoresFemeninosBocaSonido.Virtual_VolBocal;

		[LabelLocalizado("Nose Sound Pitch", "US")]
		public static string Virtual_PitchNasal => DiccionarioDeNombresDeAlteradoresFemeninosNarizSonido.Virtual_PitchNasal;

		[LabelLocalizado("Mouth Sound Pitch", "US")]
		public static string Virtual_PitchVocal => DiccionarioDeNombresDeAlteradoresFemeninosBocaSonido.Virtual_PitchVocal;

		[LabelLocalizado("Voise Type", "US")]
		public static string Virtual_ExpresionesSonidoTipo => DiccionarioDeNombresDeAlteradoresFemeninosBocaSonido.Virtual_ExpresionesSonidoTipo;

		static DiccionarioDeNombresDeAlteradoresFemeninos()
		{
			DiccionarioDeNombresDeAlteradores<DiccionarioDeNombresDeAlteradoresFemeninos>.customParHandler = CustomPares;
		}

		public static bool CustomPares(string alteradorNombre, out string alteradorNombrePar)
		{
			alteradorNombrePar = null;
			return false;
		}
	}
}
