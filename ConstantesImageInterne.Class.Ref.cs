#nullable enable

using GalacticShrine;

namespace GalacticShrine.Images {

	/**
	 * <summary>
	 *   [FR] Constantes du format image interne Galactic-Shrine GsI.
	 *   [EN] Constants of the Galactic-Shrine GsI internal image format.
	 * </summary>
	 **/
	public static class ConstantesImageInterne {

		/**
		 * <summary>
		 *   [FR] Extension officielle du format image interne.
		 *   [EN] Official extension of the internal image format.
		 * </summary>
		 **/
		public static string Extension = Fichier.Extension["Gs"][3];

		/**
		 * <summary>
		 *   [FR] Signature binaire du format.
		 *   [EN] Binary format signature.
		 * </summary>
		 **/
		public const string Signature = "GSI";

		/**
		 * <summary>
		 *   [FR] Version actuelle du format.
		 *   [EN] Current format version.
		 * </summary>
		 **/
		public const int VersionFormat = 1;
	}
}
