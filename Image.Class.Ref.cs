#nullable enable
using System;

using GalacticShrine.Exceptions;
using GalacticShrine.Enumerations.Images;
using GalacticShrine.Structure;

namespace GalacticShrine.Images {

	/**
	 * <summary>
	 *   [FR] Représente une image brute indépendante de toute bibliothèque graphique.
	 *   [EN] Represents a raw image independent from any graphical library.
	 * </summary>
	 **/
	public sealed class Image {

		/**
		 * <summary>
		 *   [FR] Tampon de pixels de l'image.
		 *   [EN] Pixel buffer of the image.
		 * </summary>
		 **/
		private readonly byte[] _Pixels;

		/**
		 * <summary>
		 *   [FR] Largeur de l'image en pixels.
		 *   [EN] Width of the image in pixels.
		 * </summary>
		 **/
		public int Largeur { get; }
		
		/**
		 * <summary>
		 *   [FR] Hauteur de l'image en pixels.
		 *   [EN] Height of the image in pixels.
		 * </summary>
		 **/
		public int Hauteur { get; }

		/**
		 * <summary>
		 *   [FR] Format des pixels de l'image.
		 *   [EN] Pixel format of the image.
		 * </summary>
		 **/
		public FormatPixel FormatPixel { get; }

		/**
		 * <summary>
		 *   [FR] Nombre d'octets par pixel de l'image.
		 *   [EN] Number of bytes per pixel of the image.
		 * </summary>
		 **/
		public int OctetsParPixel { get; }

		/**
		 * <summary>
		 *   [FR] Longueur d'une ligne de pixels en octets.
		 *   [EN] Length of a line of pixels in bytes.
		 * </summary>
		 **/
		public int LongueurLigne => Largeur * OctetsParPixel;

		/**
		 * <summary>
		 *   [FR] Taille de l'image en octets.
		 *   [EN] Size of the image in bytes.
		 * </summary>
		 **/
		public Image(int Largeur, int Hauteur) : this(Largeur, Hauteur, FormatPixel.Rgba32) { }

		/**
		 * <summary>
		 *   [FR] Crée une nouvelle image avec la largeur, la hauteur et le format de pixel spécifiés.
		 *   [EN] Creates a new image with the specified width, height and pixel format.
		 * </summary>
		 **/
		public Image(int Largeur, int Hauteur, FormatPixel FormatPixel) {

			if(Largeur <= 0) {

				throw new GsArgumentHorsLimitesException(nameof(Largeur), "La largeur doit être supérieure à zéro.");
			}

			if(Hauteur <= 0) {

				throw new GsArgumentHorsLimitesException(nameof(Hauteur), "La hauteur doit être supérieure à zéro.");
			}

			this.Largeur = Largeur;
			this.Hauteur = Hauteur;
			this.FormatPixel = FormatPixel;
			OctetsParPixel = ObtenirOctetsParPixel(FormatPixel);
			_Pixels = new byte[checked(Largeur * Hauteur * OctetsParPixel)];
		}

		/**
		 * <summary>
		 *   [FR] Crée une nouvelle image avec la largeur, la hauteur, le format de pixel et le tampon de pixels spécifiés.
		 *   [EN] Creates a new image with the specified width, height, pixel format and pixel buffer.
		 * </summary>
		 **/
		public Image(int Largeur, int Hauteur, FormatPixel FormatPixel, byte[] Pixels) : this(Largeur, Hauteur, FormatPixel) {

			if(Pixels is null) {

				throw new GsArgumentNulException(nameof(Pixels));
			}

			if(Pixels.Length != _Pixels.Length) {

				throw new GsArgumentException("La taille du tampon de pixels ne correspond pas à l'image.", nameof(Pixels));
			}

			Buffer.BlockCopy(Pixels, 0, _Pixels, 0, Pixels.Length);
		}

		/**
		 * <summary>
		 *   [FR] Obtient un span sur le tampon de pixels de l'image.
		 *   [EN] Gets a span over the pixel buffer of the image.
		 * </summary>
		 **/
		public Span<byte> ObtenirPixels() => _Pixels;

		/**
		 * <summary>
		 *   [FR] Lit un span en lecture seule sur le tampon de pixels de l'image.
		 *   [EN] Reads a read-only span over the pixel buffer of the image.
		 * </summary>
		 **/
		public ReadOnlySpan<byte> LirePixels() => _Pixels;

		/**
		 * <summary>
		 *   [FR] Copie le tampon de pixels de l'image dans un nouveau tableau.
		 *   [EN] Copies the pixel buffer of the image into a new array.
		 * </summary>
		 **/
		public byte[] CopierPixels() {

			byte[] Copie = new byte[_Pixels.Length];
			Buffer.BlockCopy(_Pixels, 0, Copie, 0, _Pixels.Length);
			return Copie;
		}

		/**
		 * <summary>
		 *   [FR] Lit la couleur du pixel à la position spécifiée.
		 *   [EN] Reads the color of the pixel at the specified position.
		 * </summary>
		 **/
		public Couleur LirePixel(int X, int Y) {

			VerifierCoordonnees(X, Y);
			int Index = ObtenirIndex(X, Y);

			if(FormatPixel == FormatPixel.Rgba32) {

				return new Couleur(_Pixels[Index + 0], _Pixels[Index + 1], _Pixels[Index + 2], _Pixels[Index + 3]);
			}

			return new Couleur(_Pixels[Index + 0], _Pixels[Index + 1], _Pixels[Index + 2], 255);
		}

		/**
		 * <summary>
		 *   [FR] Définit la couleur du pixel à la position spécifiée.
		 *   [EN] Sets the color of the pixel at the specified position.
		 * </summary>
		 **/
		public void DefinirPixel(int X, int Y, Couleur Couleur) {

			VerifierCoordonnees(X, Y);
			DefinirPixelSansVerification(X, Y, Couleur);
		}

		/**
		 * <summary>
		 *   [FR] Fusionne la couleur du pixel à la position spécifiée avec la couleur existante.
		 *   [EN] Merges the color of the pixel at the specified position with the existing color.
		 * </summary>
		 **/
		public void DefinirPixelSansVerification(int X, int Y, Couleur Couleur) {

			int Index = ObtenirIndex(X, Y);
			_Pixels[Index + 0] = Couleur.R;
			_Pixels[Index + 1] = Couleur.G;
			_Pixels[Index + 2] = Couleur.B;

			if(FormatPixel == FormatPixel.Rgba32) {
				_Pixels[Index + 3] = Couleur.A;
			}
		}

		/**
		 * <summary>
		 *   [FR] Fusionne la couleur du pixel à la position spécifiée avec la couleur existante.
		 *   [EN] Merges the color of the pixel at the specified position with the existing color.
		 * </summary>
		 **/
		public void FusionnerPixelSansVerification(int X, int Y, Couleur Couleur) {

			if(Couleur.A == 0) {

				return;
			}

			if(Couleur.A == 255 || FormatPixel == FormatPixel.Rgb24) {

				DefinirPixelSansVerification(X, Y, Couleur);
				return;
			}

			int Index = ObtenirIndex(X, Y);
			int Alpha = Couleur.A;
			int Inverse = 255 - Alpha;

			_Pixels[Index + 0] = (byte)((Couleur.R * Alpha + _Pixels[Index + 0] * Inverse + 127) / 255);
			_Pixels[Index + 1] = (byte)((Couleur.G * Alpha + _Pixels[Index + 1] * Inverse + 127) / 255);
			_Pixels[Index + 2] = (byte)((Couleur.B * Alpha + _Pixels[Index + 2] * Inverse + 127) / 255);
			_Pixels[Index + 3] = (byte)Math.Min(255, Alpha + ((_Pixels[Index + 3] * Inverse + 127) / 255));
		}

		/**
		 * <summary>
		 *   [FR] Remplit l'image avec la couleur spécifiée.
		 *   [EN] Fills the image with the specified color.
		 * </summary>
		 **/
		public void Remplir(Couleur Couleur) {

			for(int Y = 0; Y < Hauteur; Y++) {

				for(int X = 0; X < Largeur; X++) {

					DefinirPixelSansVerification(X, Y, Couleur);
				}
			}
		}

		/**
		 * <summary>
		 *   [FR] Obtient l'index du pixel à la position spécifiée dans le tampon de pixels.
		 *   [EN] Gets the index of the pixel at the specified position in the pixel buffer.
		 * </summary>
		 **/
		private int ObtenirIndex(int X, int Y) => ((Y * Largeur) + X) * OctetsParPixel;

		/**
		 * <summary>
		 *   [FR] Vérifie si les coordonnées spécifiées sont valides pour l'image.
		 *   [EN] Checks if the specified coordinates are valid for the image.
		 * </summary>
		 **/
		private void VerifierCoordonnees(int X, int Y) {

			if(X < 0 || X >= Largeur) {

				throw new GsArgumentHorsLimitesException(nameof(X));
			}

			if(Y < 0 || Y >= Hauteur) {

				throw new GsArgumentHorsLimitesException(nameof(Y));
			}
		}

		/**
		 * <summary>
		 *   [FR] Obtient le nombre d'octets par pixel pour le format de pixel spécifié.
		 *   [EN] Gets the number of bytes per pixel for the specified pixel format.
		 * </summary>
		 **/
		public static int ObtenirOctetsParPixel(FormatPixel FormatPixel) {

			return FormatPixel switch {

				FormatPixel.Rgb24 => 3,
				FormatPixel.Rgba32 => 4,
				_ => throw new GsNonSupportesException($"Format pixel non supporté : {FormatPixel}")
			};
		}
	}
}
