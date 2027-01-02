**Prénommer – README**

![Prenommer](https://raw.githubusercontent.com/Prenommer/ProjetTest/main/prenommer.png)

**Remarque**

Le référentiel est en construction. Une documentation complète sera disponible ultérieurement.

## Table des matières
https://github.com/prenommer/ProjetTest/blob/main/README.md
1. [Caractéristiques](#caractéristiques)
2. [Prérequis](#prérequis)
3. [Installation](#installation)
4. [Exécution en tant qu’administrateur](#exécution-en-tant-quadministrateur)
5. [Historique des versions](#historique-des-versions)
6. [Configuration du projet](#configuration-du-projet)
7. [Liens utiles](#liens-utiles)
8. [Contributions](#contributions)
9. [Support](#support)
10. [Auteur](#auteur)
11. [Licences et crédits](#licences-et-crédits)

# Caractéristiques

- Logiciel informatique **gratuit et sans publicité**, développé et maintenu en **France**.
- Fonctionne sous **Windows**.
- Licence **CC BY-SA 4.0** : permet le **partage, la copie, la reproduction, la distribution, la réutilisation et l'adaptation** du logiciel sous tous formats.
- Libre redistribution, **accès au code source** et possibilité de **création de travaux dérivés**.

# Prérequis

- **Système d’exploitation** : Windows 10 ou supérieur.
- **Espace disque requis** : Espace disque requis : quelques Mo pour les fichiers fournis (ex. fichiers .xml ; les fichiers temporaires comme A.tmp pèsent environ 516 Ko et sont supprimés à la fermeture).
- Disk space required: a few MB for the provided files (e.g., .xml files; temporary files such as A.tmp are around 516 KB and are automatically deleted on exit).
- **Dépendances** : Microsoft .NET Framework (version requise).

# Installation

1. Téléchargez prenommer\_setup\_3.7.0.0.7z.
1. Extrayez l’archive avec **7-Zip** ou un logiciel compatible.
1. Ouvrez le dossier extrait et **exécutez l’installation en tant qu’administrateur**.

# Historique des versions

## Version 3.8.0.0 (21/04/2026)

### Changements importants
- **Installeur :** passage de l'archive `.7z` à un exécutable autonome `.exe` (84,2 Mo).
- **Mise à jour :** refonte du téléchargement avec une copie locale de test avant déploiement Web.
- **Fermeture :** ajout d'un indicateur de mise à jour (`isUpdating`) pour éviter les alertes intrusives pendant l'installation.

### Procédure de mise à jour (3.8.0.0)
1. Vérifier la présence de `prenommer_setup_3.8.0.0.exe` dans le dossier source.
2. Lancer **Consulter les mises à jour** depuis l'application.
3. Laisser l'application se fermer pour que l'installeur mette à jour `C:\Program Files\Prenommer\`.

### Notes techniques
- Le script PowerShell `mise_a_jour.ps1` a été remplacé par une gestion directe en VB.NET.
- Un dossier de transit `C:\Prenommer\tmp\` était mentionné dans cette version.

# Exécution en tant qu'administrateur

- Pour exécuter temporairement un programme en tant qu’administrateur :
  - **Clic droit** sur l’icône de l’application sur le bureau ou sur le fichier exécutable.
  - Sélectionnez **"Exécuter en tant qu’administrateur"**.

# Configuration du Projet

- Le projet doit être configuré en utilisant **Microsoft Visual Studio Community 2022**.
- Une documentation détaillée sera ajoutée ultérieurement.

# Liens utiles

- 📌 **Projet complet disponible sur** : Prénommer
- 📧 **Me contacter** : <claude.blet11@Outlook.fr>

# Contributions

Toutes les contributions sont **bienvenues et grandement appréciées**. Prénommer est un projet **libre et gratuit**, et tout soutien de la part des utilisateurs est **encouragé**.

Si vous souhaitez contribuer :

- **Faites un fork du projet** et soumettez vos améliorations via **pull request**.
- **Signalez des bugs ou proposez des idées** via les issues GitHub.

# Support

- Vous aimez ce projet ? **Laissez un commentaire** sur le site de l’application !
- Pour toute question, contactez-moi : <claude.blet11@outlook.fr>

# Auteur

- 👤 **Claude BLET**
- 🛠 **GitHub** : @urban-succotash

## Contact
Pour toute question, contactez-moi : claude.blet11@outlook.fr

## Formulaire de contact / retour
- Formulaire actualisé : [Accéder au projet sur GitHub](https://github.com/prenommer/ProjetTest)
- Signaler un bug ou proposer une amélioration : [Ouvrir une issue GitHub](https://github.com/prenommer/ProjetTest/issues)
- Contact direct : claude.blet11@outlook.fr

## Licences et crédits
- Développé avec Microsoft Visual Studio Community 2022.
- Assistance technique et support par Microsoft Copilot.
- Prénommer © 2023 - Licence Creative Commons BY-SA 4.0.
- Copyright © 2023 Claude BLET.
- Ce logiciel utilise l’IA développée par Microsoft Copilot.
