namespace Assets.Scripts.MeshCalcules.AbstractLayer.LocalSkining
{
	public enum TipoDePartialPositionSync
	{
		completo = 0,
		proyeccionEnForwardLine = 1,
		proyeccionEnForwardLine_DesdeFirstSynced = 7,
		proyeccionEnUpwardLine = 4,
		proyeccionEnForwardLine_ConservarMag = 2,
		proyeccionEnForwardLineMag_ConservarMagDesdeParent = 3,
		proyeccionEnForwardLineMag_ConservarMagDesdeLastSynced = 5,
		proyeccionEnForwardLineMag_ConservarMagDesdeFirstSynced = 6
	}
}
