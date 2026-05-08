# Tâche 02 — Créer les partial views et composants UI réutilisables

## Objectif

Créer des morceaux d’interface réutilisables pour éviter de répéter le même code HTML dans plusieurs vues.

## Pourquoi cette tâche est nécessaire

Quand plusieurs pages affichent les mêmes blocs visuels, il vaut mieux les centraliser. Cela facilite la maintenance et garde l’application cohérente.

## Ce qui existait avant

- des vues complètes avec du code HTML répété ;
- aucun composant partagé pour les messages ou les cards ;
- un layout simple sans blocs réutilisables.

## Ce qui a été créé

Fichiers à créer :

- `Views/Shared/_EventCard.cshtml`
- `Views/Shared/_AlertMessages.cshtml`
- `Views/Shared/_DashboardCard.cshtml`

## Ce qui a été modifié

Possiblement :

- `Views/Shared/_Layout.cshtml`
- les vues qui afficheront les cards ou messages
- `wwwroot/css/site.css`

## Relations entre les fichiers

- la view principale appelle le partial ;
- le partial affiche le bloc visuel ;
- le CSS donne le style ;
- le controller prépare les données nécessaires.

## Logique métier

Cette tâche ne change pas les règles métier. Elle sert à simplifier l’interface et à réduire la répétition.

## Étapes réalisées

1. identifier les blocs qui reviennent souvent ;
2. isoler une card événement ;
3. créer un bloc pour les messages d’alerte ;
4. créer un bloc réutilisable pour le dashboard ;
5. préparer les futures pages à les utiliser.

## Commandes exécutées

- `dotnet build`
- `dotnet run`

## Migration

Aucune migration n’est nécessaire.

## Test manuel

1. ouvrir une page qui liste des événements ;
2. vérifier que chaque card est affichée correctement ;
3. afficher une erreur ou un message de succès ;
4. vérifier la lisibilité des blocs du dashboard.

## Résultat attendu

Les pages utilisent moins de code répété et l’apparence devient plus homogène.

## Erreurs possibles

- chemin du partial incorrect ;
- nom de fichier mal orthographié ;
- modèle envoyé au partial incomplet ;
- style cassé si le CSS n’est pas adapté.

## Solution simple pour chaque erreur fréquente

- vérifier le chemin dans `partial` ;
- vérifier le nom du fichier ;
- vérifier le type de modèle ;
- tester le rendu dans la vue qui appelle le partial.

## Commit Git

```bash
git add .
git commit -m "feat: add reusable shared UI partials"
```

## Résumé simple

Les partial views aident à écrire moins de code et à garder la même présentation sur plusieurs pages.
