# Tâche 01 — Harmoniser le design des vues existantes

## Objectif

Rendre les pages déjà créées cohérentes, propres et plus professionnelles avant d’ajouter de nouvelles fonctionnalités.

## Pourquoi cette tâche est nécessaire

Le projet contient déjà plusieurs vues générées automatiquement. Elles fonctionnent, mais leur apparence est encore trop basique. Avant d’ajouter des fonctionnalités métier, il est plus simple de définir un style commun.

## Ce qui existait avant

- un layout minimal dans `Views/Shared/_Layout.cshtml` ;
- des pages scaffoldées pour `Evenements` et `Reservations` ;
- un fichier CSS de base dans `wwwroot/css/site.css` ;
- une page d’accueil très simple.

## Ce qui a été créé

Aucun fichier métier n’est créé dans cette tâche. L’objectif est surtout de préparer le design.

## Ce qui a été modifié

Fichiers à modifier :

- `Views/Shared/_Layout.cshtml`
- `Views/Home/Index.cshtml`
- `Views/Evenements/Index.cshtml`
- `Views/Evenements/Create.cshtml`
- `Views/Evenements/Edit.cshtml`
- `Views/Evenements/Details.cshtml`
- `Views/Evenements/Delete.cshtml`
- `Views/Reservations/Index.cshtml`
- `Views/Reservations/Create.cshtml`
- `Views/Reservations/Details.cshtml`
- `Views/Reservations/Delete.cshtml`
- `wwwroot/css/site.css`

## Relations entre les fichiers

- le layout fournit la structure commune ;
- les vues affichent les pages ;
- le CSS définit le style général ;
- Bootstrap aide à garder une base propre et rapide à mettre en place.

## Logique métier

Cette tâche ne change pas la base de données. Elle améliore seulement l’expérience visuelle.

## Étapes réalisées

1. analyser les vues existantes ;
2. repérer les écarts de design ;
3. définir une identité visuelle unique ;
4. harmoniser les boutons, tableaux, formulaires et cards ;
5. préparer un CSS plus clair.

## Commandes exécutées

- `dotnet build`
- `dotnet run`

## Migration

Aucune migration n’est nécessaire.

## Test manuel

1. ouvrir la page d’accueil ;
2. ouvrir la liste des événements ;
3. ouvrir les formulaires de création et modification ;
4. vérifier les pages détails et suppression ;
5. vérifier l’affichage des pages réservations ;
6. contrôler le rendu sur une largeur mobile.

## Résultat attendu

Les pages ont la même logique visuelle, avec une navbar claire, des boutons cohérents et des formulaires plus lisibles.

## Erreurs possibles

- style cassé à cause d’une classe Bootstrap incorrecte ;
- layout mal fermé ;
- mauvais chargement du fichier CSS ;
- mise en page trop serrée sur mobile.

## Solution simple pour chaque erreur fréquente

- vérifier les classes Bootstrap ;
- vérifier la présence de `RenderBody()` ;
- vérifier le chemin de `site.css` ;
- tester le navigateur avec les outils responsive.

## Commit Git

```bash
git add .
git commit -m "style: harmonize existing MVC views design"
```

## Résumé simple

Cette tâche sert à donner une apparence propre au projet avant tout le reste. C’est une bonne base pour les futures pages.
