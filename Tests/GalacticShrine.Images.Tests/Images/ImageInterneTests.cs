/**
 * Copyright © 2017-2026, Galactic-Shrine - All Rights Reserved.
 * Copyright © 2017-2026, Galactic-Shrine - Tous droits réservés.
 * 
 * Mozilla Public License 2.0 / Licence Publique Mozilla 2.0
 **/

using GalacticShrine.Images.Tests.Shared;
using GalacticShrine.Exceptions;
using GalacticShrine.Structure;
using ImageApparence = GalacticShrine.Images.Image;
using GalacticShrine.Images;

namespace GalacticShrine.Images.Tests.Images;

public sealed class ImageInterneTests {

  [Fact(DisplayName = "Image Interne | Vers Octets Et Depuis Octets | Conserve Les Pixels")]
  public void ImageInterne_VersOctetsEtDepuisOctets_ConserveLesPixels() {
    ImageApparence image = new(2, 1);
    Couleur gauche = new(1, 2, 3, 4);
    Couleur droite = new(5, 6, 7, 8);
    image.DefinirPixel(0, 0, gauche);
    image.DefinirPixel(1, 0, droite);

    byte[] octets = ImageInterne.VersOctets(image);
    ImageApparence copie = ImageInterne.DepuisOctets(octets);

    Assert.Equal(image.Largeur, copie.Largeur);
    Assert.Equal(image.Hauteur, copie.Hauteur);
    Assert.Equal(gauche, copie.LirePixel(0, 0));
    Assert.Equal(droite, copie.LirePixel(1, 0));
  }

  [Fact(DisplayName = "Image Interne | Sauvegarder Et Charger | Cree Un Fichier GsI")]
  public void ImageInterne_SauvegarderEtCharger_CreeUnFichierGsI() {
    using RepertoireTemporaire repertoire = new();
    string chemin = repertoire.Fichier("Image" + ConstantesImageInterne.Extension);
    ImageApparence image = new(1, 1);
    Couleur couleur = new(10, 20, 30, 40);
    image.DefinirPixel(0, 0, couleur);

    ImageInterne.Sauvegarder(chemin, image);
    ImageApparence chargee = ImageInterne.Charger(chemin);

    Assert.True(File.Exists(chemin));
    Assert.Equal(couleur, chargee.LirePixel(0, 0));
  }

  [Fact(DisplayName = "Image Interne | Signature Invalide | Leve Format Exception")]
  public void ImageInterne_SignatureInvalide_LeveFormatException() {
    byte[] octetsInvalides = new byte[] { 1, 2, 3, 4, 5, 6 };

    Assert.Throws<GsFormatException>(() => ImageInterne.DepuisOctets(octetsInvalides));
  }
}
