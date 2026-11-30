# Escalier Hélicoïdal

Application Windows Forms (.NET 6) pour calculer rapidement les dimensions principales d’un escalier hélicoïdal.

## ✨ Fonctionnalités

- Saisie des paramètres de base :
  - Hauteur totale
  - Ø du fût
  - Nombre de marches
  - Angle de rotation total
  - Passage
  - Bord de sécurité
  - Épaisseur de marche
- Calcul automatique des indicateurs suivants :
  - Ø intérieur
  - Ø ligne de foulée
  - Angle entre marches
  - Hauteur de marche
  - Giron sur ligne de foulée
  - Blondel (confort)
  - Giron max sur Ø intérieur
  - Échappée
- Indicateurs visuels (vert/rouge) selon des plages de valeurs.
- Sauvegarde/chargement des données via fichiers `.EH`.
- Capture + impression des résultats.

## 🧱 Stack technique

- **.NET 6** (`net6.0-windows`)
- **Windows Forms**
- Langage : **C#**

## ▶️ Lancer le projet

### Prérequis

- Windows
- SDK .NET 6
- Visual Studio 2026 (ou version compatible WinForms)

### Exécution depuis Visual Studio

1. Ouvrir la solution `NGC.sln`
2. Définir `Escalier_Helicoidal.csproj` comme projet de démarrage
3. Lancer en **Debug** (`F5`) ou sans débogage (`Ctrl+F5`)

### Build en ligne de commande

```powershell
dotnet restore
dotnet build .\NGC.sln -c Release
```

## 📁 Format de données

L’application lit/écrit des fichiers `*.EH` contenant les valeurs de saisie (une valeur par ligne).

## 📝 Notes

- L’interface de l’application est en français.
- Le titre affiché dans l’application est : **"Escalier Hélicoïdal, calculs v1.7"**.

## 👤 Crédit

D’après l’interface : *"par Romu pour STECO Ind. en septembre 2023"*.
