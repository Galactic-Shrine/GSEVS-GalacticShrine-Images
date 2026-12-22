#nullable enable
using System;
using System.IO;
using System.Text;

using GalacticShrine.Exceptions;
using GalacticShrine.Enumerations.Images;

namespace GalacticShrine.Images {

	/**
	 * <summary>
	 *   [FR] Lecteur et écrivain du format image interne .GsI.
	 *   [EN] Reader and writer for the .GsI internal image format.
	 * </summary>
	 **/
	public static class ImageInterne {

		private static readonly byte[] SignatureBinaire = new byte[] { (byte)'G', (byte)'S', (byte)'I', 0 };

		/**
		 * <summary>
		 *   [FR] Sauvegarde une image dans un fichier .GsI.
		 *   [EN] Saves an image to a .GsI file.
		 * </summary>
		 **/
		public static void Sauvegarder(string Chemin, Image Image) {

			if(string.IsNullOrWhiteSpace(Chemin)) {

				throw new GsArgumentException("Le chemin ne peut pas être vide.", nameof(Chemin));
			}

			if(Image is null) {

				throw new GsArgumentNulException(nameof(Image));
			}

			string? Dossier = Path.GetDirectoryName(Chemin);

			if(!string.IsNullOrWhiteSpace(Dossier)) {

				Directory.CreateDirectory(Dossier);
			}

			using FileStream Flux = File.Create(Chemin);
			Ecrire(Flux, Image);
		}

		/**
		 * <summary>
		 *   [FR] Charge une image depuis un fichier .GsI.
		 *   [EN] Loads an image from a .GsI file.
		 * </summary>
		 **/
		public static Image Charger(string Chemin) {

			if(string.IsNullOrWhiteSpace(Chemin)) {

				throw new GsArgumentException("Le chemin ne peut pas être vide.", nameof(Chemin));
			}

			if(!File.Exists(Chemin)) {

				throw new GsFichierIntrouvableException("Image interne introuvable.", Chemin);
			}

			using FileStream Flux = File.OpenRead(Chemin);
			return Lire(Flux);
		}

		/**
		 * <summary>
		 *   [FR] Sérialise une image dans un tableau d'octets .GsI.
		 *   [EN] Serializes an image to a .GsI byte array.
		 * </summary>
		 **/
		public static byte[] VersOctets(Image Image) {

			if(Image is null) {

				throw new GsArgumentNulException(nameof(Image));
			}

			using MemoryStream Flux = new();
			Ecrire(Flux, Image);
			return Flux.ToArray();
		}

		/**
		 * <summary>
		 *   [FR] Désérialise une image depuis un tableau d'octets .GsI.
		 *   [EN] Deserializes an image from a .GsI byte array.
		 * </summary>
		 **/
		public static Image DepuisOctets(byte[] Octets) {

			if(Octets is null) {

				throw new GsArgumentNulException(nameof(Octets));
			}

			using MemoryStream Flux = new(Octets);
			return Lire(Flux);
		}

		/**
		 * <summary>
		 *   [FR] Écrit une image .GsI dans un flux.
		 *   [EN] Writes a .GsI image to a stream.
		 * </summary>
		 **/
		public static void Ecrire(Stream Flux, Image Image) {

			if(Flux is null) {

				throw new GsArgumentNulException(nameof(Flux));
			}

			if(Image is null) {

				throw new GsArgumentNulException(nameof(Image));
			}

			using BinaryWriter Ecrivain = new(Flux, Encoding.UTF8, leaveOpen: true);
			Ecrivain.Write(SignatureBinaire);
			Ecrivain.Write(ConstantesImageInterne.VersionFormat);
			Ecrivain.Write(Image.Largeur);
			Ecrivain.Write(Image.Hauteur);
			Ecrivain.Write((int)Image.FormatPixel);

			byte[] Pixels = Image.CopierPixels();
			Ecrivain.Write(Pixels.Length);
			Ecrivain.Write(Pixels);
		}

		/**
		 * <summary>
		 *   [FR] Lit une image .GsI depuis un flux.
		 *   [EN] Reads a .GsI image from a stream.
		 * </summary>
		 **/
		public static Image Lire(Stream Flux) {

			if(Flux is null) {

				throw new GsArgumentNulException(nameof(Flux));
			}

			using BinaryReader Lecteur = new(Flux, Encoding.UTF8, leaveOpen: true);
			VerifierSignature(Lecteur.ReadBytes(SignatureBinaire.Length));

			int Version = Lecteur.ReadInt32();

			if(Version != ConstantesImageInterne.VersionFormat) {

				throw new GsFormatException($"Version .GsI non supportée : {Version}");
			}

			int Largeur = Lecteur.ReadInt32();
			int Hauteur = Lecteur.ReadInt32();
			int ValeurFormatPixel = Lecteur.ReadInt32();

			if(!Enum.IsDefined(typeof(FormatPixel), ValeurFormatPixel)) {

				throw new GsFormatException($"Format pixel .GsI non supporté : {ValeurFormatPixel}");
			}

			FormatPixel FormatPixel = (FormatPixel)ValeurFormatPixel;
			int LongueurPixels = Lecteur.ReadInt32();
			int LongueurAttendue = checked(Largeur * Hauteur * Image.ObtenirOctetsParPixel(FormatPixel));

			if(LongueurPixels != LongueurAttendue) {

				throw new GsFormatException($"Longueur de pixels .GsI invalide : {LongueurPixels}, attendue : {LongueurAttendue}");
			}

			byte[] Pixels = Lecteur.ReadBytes(LongueurPixels);

			if(Pixels.Length != LongueurAttendue) {

				throw new GsFormatException("Le flux .GsI est incomplet.");
			}

			return new Image(Largeur, Hauteur, FormatPixel, Pixels);
		}

		private static void VerifierSignature(byte[] Signature) {

			if(Signature.Length != SignatureBinaire.Length) {

				throw new GsFormatException("Signature .GsI incomplète.");
			}

			for(int Index = 0; Index < SignatureBinaire.Length; Index++) {

				if(Signature[Index] != SignatureBinaire[Index]) {

					throw new GsFormatException("Signature .GsI invalide.");
				}
			}
		}
	}
}
