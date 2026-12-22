#nullable enable

namespace GalacticShrine.Enumerations.Images {

	/**
	 * <summary>
	 *   [FR] Définit le format de stockage des pixels d'une image Apparence.
	 *   [EN] Defines the pixel storage format of an Apparence image.
	 * </summary>
	 **/
	public enum FormatPixel {

		/**
		 * <summary>
		 *   [FR] Format de pixel 24 bits (8 bits par canal, sans canal alpha).
		 *   [EN] 24-bit pixel format (8 bits per channel, no alpha channel).
		 * </summary>
		 **/
		Rgb24,

		/**
		 * <summary>
		 *   [FR] Format de pixel 32 bits (8 bits par canal, avec canal alpha).
		 *   [EN] 32-bit pixel format (8 bits per channel, with alpha channel).
		 * </summary>
		 **/
		Rgba32,

		/**
		 * <summary>
		 *   [FR] Format de pixel 48 bits (16 bits par canal, sans canal alpha).
		 *   [EN] 48-bit pixel format (16 bits per channel, no alpha channel).
		 * </summary>
		 **/
		Rgb48,

		/**
		 * <summary>
		 *   [FR] Format de pixel 64 bits (16 bits par canal, avec canal alpha).
		 *   [EN] 64-bit pixel format (16 bits per channel, with alpha channel).
		 * </summary>
		 **/
		Rgba64,

		/**
		 * <summary>
		 *   [FR] Format de pixel 96 bits (32 bits par canal, sans canal alpha).
		 *   [EN] 96-bit pixel format (32 bits per channel, no alpha channel).
		 * </summary>
		 **/
		Rgb96F,

		/**
		 * <summary>
		 *   [FR] Format de pixel 128 bits (32 bits par canal, avec canal alpha).
		 *   [EN] 128-bit pixel format (32 bits per channel, with alpha channel).
		 * </summary>
		 **/
		Rgba128F
	}
}
