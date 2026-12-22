/**
 * Copyright © 2017-2026, Galactic-Shrine - All Rights Reserved.
 * Copyright © 2017-2026, Galactic-Shrine - Tous droits réservés.
 * 
 * Mozilla Public License 2.0 / Licence Publique Mozilla 2.0
 **/

using GalacticShrine.Structure;

using ImageApparence = global::GalacticShrine.Images.Image;
using FormatPixel = global::GalacticShrine.Enumerations.Images.FormatPixel;

namespace GalacticShrine.Images.Tests.Images;

public sealed class ImageTests {

  [Fact(DisplayName = "Image | Constructeur | Initialise Dimensions Format Et Tampon Rgba32")]
  public void Image_Constructeur_InitialiseDimensionsFormatEtTamponRgba32() {
    ImageApparence image = new(3, 2);

    Assert.Equal(3, image.Largeur);
    Assert.Equal(2, image.Hauteur);
    Assert.Equal(FormatPixel.Rgba32, image.FormatPixel);
    Assert.Equal(4, image.OctetsParPixel);
    Assert.Equal(12, image.LongueurLigne);
    Assert.Equal(24, image.LirePixels().Length);
  }

  [Fact(DisplayName = "Image | Rgb24 | Lit Alpha Opaque")]
  public void Image_Rgb24_LitAlphaOpaque() {
    ImageApparence image = new(1, 1, FormatPixel.Rgb24);

    image.DefinirPixel(0, 0, new Couleur(10, 20, 30, 40));
    Couleur couleur = image.LirePixel(0, 0);

    Assert.Equal(10, couleur.R);
    Assert.Equal(20, couleur.G);
    Assert.Equal(30, couleur.B);
    Assert.Equal(255, couleur.A);
  }

  [Fact(DisplayName = "Image | Definir Et Lire Pixel | Conserve RGBA")]
  public void Image_DefinirEtLirePixel_ConserveRgba() {
    ImageApparence image = new(2, 2);
    Couleur attendue = new(12, 34, 56, 78);

    image.DefinirPixel(1, 1, attendue);
    Couleur actuelle = image.LirePixel(1, 1);

    Assert.Equal(attendue, actuelle);
  }

  [Fact(DisplayName = "Image | Copier Pixels | Retourne Une Copie Independante")]
  public void Image_CopierPixels_RetourneCopieIndependante() {
    ImageApparence image = new(1, 1);
    image.DefinirPixel(0, 0, new Couleur(1, 2, 3, 4));

    byte[] copie = image.CopierPixels();
    copie[0] = 250;

    Assert.Equal(1, image.LirePixels()[0]);
    Assert.Equal(250, copie[0]);
  }

  [Fact(DisplayName = "Image | Remplir | Applique La Couleur A Tous Les Pixels")]
  public void Image_Remplir_AppliqueLaCouleurATousLesPixels() {
    ImageApparence image = new(2, 2);
    Couleur couleur = new(90, 80, 70, 60);

    image.Remplir(couleur);

    Assert.Equal(couleur, image.LirePixel(0, 0));
    Assert.Equal(couleur, image.LirePixel(1, 0));
    Assert.Equal(couleur, image.LirePixel(0, 1));
    Assert.Equal(couleur, image.LirePixel(1, 1));
  }

  [Theory(DisplayName = "Image | Obtenir Octets Par Pixel | Retourne La Taille Attendues")]
  [InlineData(FormatPixel.Rgb24, 3)]
  [InlineData(FormatPixel.Rgba32, 4)]
  public void Image_ObtenirOctetsParPixel_RetourneLaTailleAttendues(FormatPixel formatPixel, int attendu) {
    Assert.Equal(attendu, ImageApparence.ObtenirOctetsParPixel(formatPixel));
  }
}
