# Tâche 03 — Nettoyer la structure MVC et clarifier la configuration Identity

## Objectif

Corriger la base technique du projet pour que MVC, Entity Framework Core et Identity travaillent ensemble de manière claire.

## Pourquoi cette tâche est nécessaire

Le projet possède déjà une base fonctionnelle, mais la configuration actuelle d’Identity doit être simplifiée et sécurisée avant d’aller plus loin.

## Ce qui existait avant

- `ApplicationDbContext` avec des tables `Events` et `Reservations` ;
- `ApplicationUser` qui hérite de `IdentityUser` ;
- `Program.cs` avec une configuration Identity partiellement redondante ;
- des controllers scaffoldés.

## Ce qui a été créé

Aucun gros nouveau fichier métier. Cette tâche sert surtout à clarifier l’architecture.

## Ce qui a été modifié

Fichiers principaux à modifier :

- `Program.cs`
- `Data/ApplicationDbContext.cs`
- éventuellement `Models/ApplicationUser.cs`
- éventuellement des fichiers de configuration Identity

## Relations entre les fichiers

- `Program.cs` configure les services ;
- `ApplicationDbContext` connecte Identity à la base ;
- `ApplicationUser` représente l’utilisateur du projet ;
- les controllers s’appuient sur ce contexte pour lire et écrire les données.

## Logique métier

L’objectif est d’avoir une base propre avant d’ajouter les règles plus avancées comme les rôles, les réservations et les avis.

## Étapes réalisées

1. vérifier les services enregistrés dans `Program.cs` ;
2. éviter les doublons de configuration Identity ;
3. contrôler l’ordre du pipeline HTTP ;
4. préparer une base simple pour les rôles ;
5. vérifier les relations existantes dans le DbContext.

## Commandes exécutées

- `dotnet build`
- `dotnet ef migrations list`

## Migration

Possiblement non, sauf si le modèle de base est corrigé pendant cette étape.

## Test manuel

1. lancer l’application ;
2. vérifier que la page d’accueil s’ouvre ;
3. vérifier que Identity fonctionne ;
4. vérifier qu’aucune erreur de démarrage ne bloque le projet.

## Résultat attendu

La configuration technique est stable, lisible et prête pour la gestion des rôles.

## Erreurs possibles

- double configuration Identity ;
- ordre incorrect de `UseAuthentication` et `UseAuthorization` ;
- DbContext mal déclaré ;
- erreur au démarrage liée à la chaîne de connexion.

## Solution simple pour chaque erreur fréquente

- conserver une seule configuration Identity cohérente ;
- vérifier l’ordre du pipeline ;
- contrôler les `DbSet` du contexte ;
- vérifier `appsettings.json`.

## Commit Git

```bash
git add .
git commit -m "refactor: clean MVC structure and identity setup"
```

## Résumé simple

Cette tâche prépare la base technique du projet. Elle évite de construire les prochaines fonctionnalités sur une configuration confuse.
