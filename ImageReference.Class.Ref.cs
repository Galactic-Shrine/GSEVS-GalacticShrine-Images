#nullable enable
using System;

using GalacticShrine.Exceptions;

namespace GalacticShrine.Images {

	/**
	 * <summary>
	 *   [FR] Représente une référence logique vers une image de template.
	 *   [EN] Represents a logical reference to a template image.
	 * </summary>
	 **/
	public sealed class ImageReference {

		/**
		 * <summary>
		 *   [FR] Nom logique de la référence.
		 *   [EN] Logical name of the reference.
		 * </summary>
		 **/
		public string Nom { get; }

		/**
		 * <summary>
		 *   [FR] Chemin physique de l'image référencée.
		 *   [EN] Physical path of the referenced image.
		 * </summary>
		 **/
		public string Chemin { get; }

		/**
		 * <summary>
		 *   [FR] Crée une nouvelle référence d'image avec le nom et le chemin spécifiés.
		 *   [EN] Creates a new image reference with the specified name and path.
		 * </summary>
		 **/
		public ImageReference(string Nom, string Chemin) {

			if(string.IsNullOrWhiteSpace(Nom)) {

				throw new GsArgumentException("Le nom de la référence ne peut pas être vide.", nameof(Nom));
			}

			if(string.IsNullOrWhiteSpace(Chemin)) {

				throw new GsArgumentException("Le chemin de la référence ne peut pas être vide.", nameof(Chemin));
			}

			this.Nom = Nom.Trim();
			this.Chemin = Chemin.Trim();
		}

		/**
		 * <summary>
		 *   [FR] Retourne une représentation textuelle de la référence d'image.
		 *   [EN] Returns a textual representation of the image reference.
		 * </summary>
		 **/
		public override string ToString() => $"{Nom} -> {Chemin}";
	}
}
