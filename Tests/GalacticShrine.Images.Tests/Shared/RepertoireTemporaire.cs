/**
 * Copyright © 2017-2026, Galactic-Shrine - All Rights Reserved.
 * Copyright © 2017-2026, Galactic-Shrine - Tous droits réservés.
 * 
 * Mozilla Public License 2.0 / Licence Publique Mozilla 2.0
 **/

namespace GalacticShrine.Images.Tests.Shared;

internal sealed class RepertoireTemporaire : IDisposable {

  public string Chemin { get; }

  public RepertoireTemporaire() {
    Chemin = Path.Combine(Path.GetTempPath(), "GsApparenceTests_" + Guid.NewGuid().ToString("N"));
    Directory.CreateDirectory(Chemin);
  }

  public string Fichier(string NomDuFichier) => Path.Combine(Chemin, NomDuFichier);

  public void Dispose() {
    try {
      if(Directory.Exists(Chemin)) {
        Directory.Delete(Chemin, recursive: true);
      }
    }
    catch(IOException) { }
    catch(UnauthorizedAccessException) { }
  }
}
