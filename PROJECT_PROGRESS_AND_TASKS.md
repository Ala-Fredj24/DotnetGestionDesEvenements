# PROJECT_PROGRESS_AND_TASKS.md

## 1. Résumé du projet

Ce projet est une application web ASP.NET Core MVC destinée à gérer des événements culturels ou sportifs.

L’objectif est de permettre à deux types d’utilisateurs de travailler dans la même application :

- **Utilisateur** : consulte les événements, réserve une place, ajoute des favoris, laisse un avis, reçoit des recommandations et suit son score.
- **Organisateur** : crée ses événements, les modifie, les supprime, consulte ses statistiques et suit les participants.

Technologies utilisées :

- ASP.NET Core MVC
- C#
- Entity Framework Core
- ASP.NET Core Identity
- SQL Server ou LocalDB
- Bootstrap

Le projet est encore au début. Plusieurs écrans existent déjà, mais l’interface, la sécurité et la logique métier doivent encore être harmonisées et complétées.

## 2. Règle anti-répétition des tâches

Chaque fonctionnalité doit apparaître **une seule fois** dans le plan.

Règle simple :

- une tâche = un objectif principal clair ;
- plusieurs sous-tâches sont autorisées si elles appartiennent à la même logique métier ;
- si deux tâches se ressemblent, elles doivent être fusionnées.

Exemples :

- Favoris = une seule tâche complète.
- Avis = une seule tâche complète.
- Réservations et gestion des places = une seule tâche complète.
- Authentification et rôles = une seule tâche complète.
- Dashboard organisateur et top 5 = une tâche principale avec sous-parties.

## 3. Priorité 1 — Harmonisation du design existant

Cette étape doit être faite en premier, avant toute nouvelle fonctionnalité.

Pourquoi :

- le projet contient déjà plusieurs vues générées par scaffold ;
- le style actuel est encore très brut ;
- il faut une base visuelle cohérente avant d’ajouter de nouvelles pages ;
- cela évite de refaire le design plus tard sur des écrans déjà terminés.

Vues concernées en priorité :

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

Fichiers de base à harmoniser :

- layout général
- navbar
- boutons
- formulaires
- tableaux
- cards
- badges
- messages d’erreur et de succès
- espacements
- pied de page

Composants réutilisables possibles :

- `Views/Shared/_EventCard.cshtml`
- `Views/Shared/_AlertMessages.cshtml`
- `Views/Shared/_DashboardCard.cshtml`

Comment tester :

- lancer l’application ;
- ouvrir les pages déjà existantes ;
- vérifier la cohérence visuelle ;
- tester le rendu mobile et desktop ;
- vérifier que les boutons et formulaires ont la même logique visuelle.

Commit conseillé :

- `style: harmonize existing MVC views design`

## 4. État actuel du projet

| Fonctionnalité | Statut | Fichiers existants | Commentaire |
|---|---|---|---|
| Design des vues | [ ] | `_Layout.cshtml`, `site.css`, vues scaffoldées | Design très basique, à harmoniser en premier. |
| Authentification | [~] | `Program.cs`, `ApplicationUser.cs` | Identity est présent, mais la configuration doit être clarifiée. |
| Rôles Utilisateur / Organisateur | [ ] | `ApplicationUser.cs`, `Program.cs` | Les rôles ne sont pas encore gérés proprement. |
| CRUD événements | [~] | `EvenementsController.cs`, `Evenement.cs`, vues Evenements | Base présente, mais sécurité et validations incomplètes. |
| Recherche / filtres | [ ] | Aucun écran dédié | Fonctionnalité non commencée. |
| Réservations | [~] | `ReservationsController.cs`, `Reservation.cs`, vues Reservations | Scaffold existant, mais logique métier incomplète et bug de création. |
| Pages personnelles | [ ] | Aucun écran dédié | À créer plus tard. |
| Favoris | [ ] | Aucun modèle | Non commencé. |
| Avis / commentaires | [ ] | Aucun modèle | Non commencé. |
| Scoring fidélité | [ ] | Aucun modèle | Non commencé. |
| Dashboard organisateur | [ ] | Aucun écran dédié | Non commencé. |
| Recommandations | [ ] | Aucun écran dédié | Non commencé. |
| Sécurité et autorisations | [~] | `Program.cs`, controllers | Partiel, à renforcer. |
| Tests finaux | [ ] | Aucun | À prévoir en fin de projet. |

## 5. Fonctionnalités obligatoires et statut

### 5.1 Design des vues existantes
- **Statut actuel** : [ ] non commencé correctement
- **Ce qui existe déjà** : layout minimal, Bootstrap présent, pages scaffoldées
- **Ce qui manque** : cohérence visuelle, composants réutilisables, messages harmonisés
- **Fichiers à créer** : partials UI réutilisables
- **Fichiers à modifier** : `Views/Shared/_Layout.cshtml`, `Views/Home/Index.cshtml`, `Views/Evenements/*.cshtml`, `Views/Reservations/*.cshtml`, `wwwroot/css/site.css`
- **Explication simple** : rendre l’application plus propre et plus professionnelle
- **Test à faire** : comparer toutes les pages de base dans le navigateur

### 5.2 Authentification et rôles
- **Statut actuel** : [~] partiel
- **Ce qui existe déjà** : ASP.NET Core Identity et `ApplicationUser`
- **Ce qui manque** : configuration propre, création des rôles, affectation au moment de l’inscription
- **Fichiers à créer** : vues ou services d’administration des rôles si nécessaire
- **Fichiers à modifier** : `Program.cs`, éventuellement pages d’identité, `ApplicationUser.cs`
- **Explication simple** : s’assurer que chaque utilisateur a un rôle clair
- **Test à faire** : inscrire un utilisateur et un organisateur, puis vérifier l’accès autorisé

### 5.3 CRUD événements
- **Statut actuel** : [~] partiel
- **Ce qui existe déjà** : controller, modèle, vues scaffoldées
- **Ce qui manque** : propriété organisateur, statut disponible/complet, sécurisation par rôle, validation métier
- **Fichiers à créer** : éventuellement ViewModels
- **Fichiers à modifier** : `Evenement.cs`, `EvenementsController.cs`, `ApplicationDbContext.cs`, vues Evenements
- **Explication simple** : permettre à l’organisateur de gérer ses événements sans casser les règles métier
- **Test à faire** : créer, modifier, afficher et supprimer un événement avec un compte organisateur

### 5.4 Recherche, filtres et événements à venir
- **Statut actuel** : [ ] non commencé
- **Ce qui existe déjà** : liste simple des événements
- **Ce qui manque** : recherche texte, filtre catégorie, filtre date future
- **Fichiers à créer** : éventuellement `EvenementIndexViewModel.cs`
- **Fichiers à modifier** : `EvenementsController.cs`, `Views/Evenements/Index.cshtml`
- **Explication simple** : aider l’utilisateur à trouver rapidement un événement
- **Test à faire** : rechercher un titre et filtrer une catégorie

### 5.5 Réservations et gestion des places
- **Statut actuel** : [~] partiel
- **Ce qui existe déjà** : modèle reservation, controller scaffoldé
- **Ce qui manque** : décrémentation des places, prévention des doublons, contrôle des conflits, réservation d’un seul utilisateur connecté
- **Fichiers à créer** : éventuellement `ReservationViewModel.cs`
- **Fichiers à modifier** : `Reservation.cs`, `ReservationsController.cs`, `Evenement.cs`, `ApplicationDbContext.cs`
- **Explication simple** : éviter de vendre plus de places qu’il n’y en a
- **Test à faire** : réserver une place puis vérifier la baisse du stock

### 5.6 Pages personnelles
- **Statut actuel** : [ ] non commencé
- **Ce qui existe déjà** : aucune page dédiée
- **Ce qui manque** : `Mes réservations`, `Mes événements`, `Mes favoris`
- **Fichiers à créer** : nouveaux controllers et vues dédiés
- **Fichiers à modifier** : navigation du layout
- **Explication simple** : donner à chaque utilisateur une zone personnelle
- **Test à faire** : accéder aux pages avec le bon compte

### 5.7 Favoris
- **Statut actuel** : [ ] non commencé
- **Ce qui existe déjà** : rien
- **Ce qui manque** : modèle `Favori`, controller, vues, ajout et suppression
- **Fichiers à créer** : `Favori.cs`, `FavorisController.cs`, vues Favoris
- **Fichiers à modifier** : `ApplicationDbContext.cs`
- **Explication simple** : permettre à l’utilisateur de garder les événements qu’il aime
- **Test à faire** : ajouter puis retirer un favori

### 5.8 Avis et commentaires
- **Statut actuel** : [ ] non commencé
- **Ce qui existe déjà** : rien
- **Ce qui manque** : modèle `Avis`, notes, commentaire, anti-doublon
- **Fichiers à créer** : `Avis.cs`, `AvisController.cs`, vues Avis
- **Fichiers à modifier** : `ApplicationDbContext.cs`
- **Explication simple** : laisser une note et un retour sur l’événement
- **Test à faire** : publier un avis puis essayer d’en publier un second sur le même événement

### 5.9 Scoring fidélité
- **Statut actuel** : [ ] non commencé
- **Ce qui existe déjà** : rien
- **Ce qui manque** : champ score, calcul des points, affichage dans le profil
- **Fichiers à créer** : propriété dans `ApplicationUser`, éventuellement service de score
- **Fichiers à modifier** : `ApplicationUser.cs`, `Program.cs` ou services métier
- **Explication simple** : récompenser les utilisateurs actifs
- **Test à faire** : vérifier que le score augmente après réservation, avis et favori

### 5.10 Dashboard organisateur
- **Statut actuel** : [ ] non commencé
- **Ce qui existe déjà** : rien
- **Ce qui manque** : statistiques, places restantes, top 5 participants
- **Fichiers à créer** : `DashboardController.cs`, `DashboardOrganisateurViewModel.cs`, vues Dashboard
- **Fichiers à modifier** : `ApplicationDbContext.cs`
- **Explication simple** : aider l’organisateur à suivre ses événements
- **Test à faire** : ouvrir le dashboard avec un compte organisateur

### 5.11 Recommandations personnalisées
- **Statut actuel** : [ ] non commencé
- **Ce qui existe déjà** : rien
- **Ce qui manque** : logique simple basée sur réservations et favoris
- **Fichiers à créer** : `RecommandationsController.cs`, `RecommandationViewModel.cs`
- **Fichiers à modifier** : éventuellement services de lecture des données
- **Explication simple** : afficher des événements pertinents pour l’utilisateur
- **Test à faire** : comparer les recommandations avec l’historique

### 5.12 Validation et messages d’erreur
- **Statut actuel** : [~] partiel
- **Ce qui existe déjà** : validation de base par `ModelState`
- **Ce qui manque** : messages clairs dans les vues, règles métier plus précises
- **Fichiers à créer** : partial messages si nécessaire
- **Fichiers à modifier** : controllers, modèles, vues
- **Explication simple** : guider l’utilisateur quand il se trompe
- **Test à faire** : provoquer une erreur volontairement et lire le message

### 5.13 Sécurité et autorisations
- **Statut actuel** : [~] partiel
- **Ce qui existe déjà** : Identity, quelques contrôleurs existants
- **Ce qui manque** : `Authorize` cohérent, filtrage par propriétaire, blocage des URL directes
- **Fichiers à créer** : si besoin services d’autorisation
- **Fichiers à modifier** : contrôleurs, `Program.cs`, vues
- **Explication simple** : empêcher qu’un utilisateur modifie ce qui ne lui appartient pas
- **Test à faire** : essayer d’accéder à une URL interdite

### 5.14 Tests et finalisation
- **Statut actuel** : [ ] non commencé
- **Ce qui existe déjà** : aucun plan de test global
- **Ce qui manque** : checklist, corrections finales, préparation démo
- **Fichiers à créer** : fichier de tests/notes si utile
- **Fichiers à modifier** : éventuellement docs et navigation
- **Explication simple** : valider que tout fonctionne avant la présentation
- **Test à faire** : tester tous les scénarios principaux un par un

## 6. Architecture MVC recommandée

Structure simple recommandée :

```text
Controllers/
├── EvenementsController.cs
├── ReservationsController.cs
├── FavorisController.cs
├── AvisController.cs
├── DashboardController.cs
├── RecommandationsController.cs
└── HomeController.cs

Models/
├── ApplicationUser.cs
├── Evenement.cs
├── Reservation.cs
├── Favori.cs
├── Avis.cs
└── ViewModels/

Models/ViewModels/
├── EvenementIndexViewModel.cs
├── DashboardOrganisateurViewModel.cs
├── ReservationViewModel.cs
├── RecommandationViewModel.cs
└── AvisViewModel.cs

Views/
├── Evenements/
├── Reservations/
├── Favoris/
├── Avis/
├── Dashboard/
├── Recommandations/
├── Home/
└── Shared/

docs/
└── tasks/
```

Rôle de chaque dossier :

- **Controllers** : gèrent les actions HTTP.
- **Models** : représentent les données métier.
- **ViewModels** : regroupent les données spéciales pour une page.
- **Views** : affichent les pages Razor.
- **Shared** : contient les éléments réutilisables.
- **docs/tasks** : contient le plan détaillé des tâches.

## 7. Modèle de base de données recommandé

Entités recommandées :

- `ApplicationUser`
- `Evenement`
- `Reservation`
- `Favori`
- `Avis`

Relations principales :

- un organisateur possède plusieurs événements ;
- un événement appartient à un organisateur ;
- un utilisateur possède plusieurs réservations ;
- un événement possède plusieurs réservations ;
- un utilisateur possède plusieurs favoris ;
- un événement peut apparaître dans plusieurs favoris ;
- un utilisateur peut laisser plusieurs avis ;
- un événement possède plusieurs avis.

Exemple simple :

- `Evenement.UserId` pointe vers l’organisateur.
- `Reservation.UserId` pointe vers l’utilisateur connecté.
- `Reservation.EvenementId` pointe vers l’événement réservé.
- `Favori.UserId` et `Favori.EvenementId` relient l’utilisateur et l’événement.
- `Avis.UserId` et `Avis.EvenementId` relient l’auteur et l’événement.

## 8. Configuration EF Core et migrations

À ajouter dans `ApplicationDbContext` :

- les `DbSet` manquants ;
- les relations entre utilisateurs, événements, réservations, favoris et avis ;
- les règles de suppression ;
- éventuellement des index uniques pour éviter les doublons.

Quand créer une migration :

- après l’ajout d’un nouveau modèle ;
- après une modification de propriété ;
- après une nouvelle relation.

Quand faire `Update-Database` :

- après la migration ;
- quand le modèle C# doit être synchronisé avec SQL Server.

Commandes :

- `dotnet ef migrations add NomMigration`
- `dotnet ef database update`
- ou avec Visual Studio : `Add-Migration NomMigration` puis `Update-Database`

## 9. Authentification et rôles

À faire :

- configurer Identity proprement avec `ApplicationUser` ;
- créer les rôles `Utilisateur` et `Organisateur` ;
- affecter le rôle à l’inscription ;
- sécuriser les controllers avec `[Authorize]` ;
- sécuriser certaines actions avec `[Authorize(Roles = "Organisateur")]` ;
- vérifier que les pages privées refusent l’accès aux mauvais comptes.

Test simple :

- créer un compte utilisateur ;
- créer un compte organisateur ;
- vérifier que les menus et pages changent selon le rôle.

## 10. Sécurité et autorisations

Règles recommandées :

- un utilisateur ne voit que ses propres réservations et favoris ;
- un organisateur ne modifie que ses propres événements ;
- un accès direct par URL ne doit pas contourner les règles ;
- en cas d’erreur, afficher un message clair dans la view.

## 11. Liste unique et détaillée des tâches restantes

1. **Harmoniser le design des vues existantes** — [ ]  
   Fichier docs : `docs/tasks/01-design-views-existantes.md`
2. **Créer les partial views et composants UI réutilisables** — [ ]  
   Fichier docs : `docs/tasks/02-partials-ui-reutilisables.md`
3. **Nettoyer la structure MVC et clarifier la configuration Identity** — [~]  
   Fichier docs : `docs/tasks/03-structure-mvc-auth-roles.md`
4. **Finaliser l’authentification et les rôles** — [ ]  
   Fichier docs : `docs/tasks/04-authentification-roles.md`
5. **Finaliser le modèle Evenement et son CRUD sécurisé** — [~]  
   Fichier docs : `docs/tasks/05-gestion-evenements-crud.md`
6. **Ajouter la recherche, les filtres et l’affichage des événements à venir** — [ ]  
   Fichier docs : `docs/tasks/06-recherche-filtrage-evenements.md`
7. **Finaliser les réservations avec gestion des places et conflits** — [~]  
   Fichier docs : `docs/tasks/07-reservations-places-conflits.md`
8. **Ajouter la page Mes réservations** — [ ]  
   Fichier docs : `docs/tasks/08-mes-reservations.md`
9. **Ajouter la page Mes événements organisateur** — [ ]  
   Fichier docs : `docs/tasks/09-mes-evenements-organisateur.md`
10. **Ajouter le système de favoris** — [ ]  
    Fichier docs : `docs/tasks/10-favoris.md`
11. **Ajouter les avis et commentaires** — [ ]  
    Fichier docs : `docs/tasks/11-avis-commentaires.md`
12. **Ajouter le système de scoring fidélité** — [ ]  
    Fichier docs : `docs/tasks/12-scoring-fidelite.md`
13. **Ajouter le dashboard organisateur** — [ ]  
    Fichier docs : `docs/tasks/13-dashboard-organisateur.md`
14. **Ajouter le top 5 des participants** — [ ]  
    Fichier docs : `docs/tasks/14-top-5-participants.md`
15. **Ajouter les recommandations personnalisées** — [ ]  
    Fichier docs : `docs/tasks/15-recommandations.md`
16. **Améliorer les validations et les messages d’erreur** — [ ]  
    Fichier docs : `docs/tasks/16-validations-messages.md`
17. **Sécuriser les accès et tester les rôles** — [ ]  
    Fichier docs : `docs/tasks/17-securite-roles.md`
18. **Améliorer l’interface finale et le responsive** — [ ]  
    Fichier docs : `docs/tasks/18-interface-finale.md`
19. **Tester tous les scénarios principaux** — [ ]  
    Fichier docs : `docs/tasks/19-tests-complets.md`
20. **Préparer la démonstration finale et la livraison** — [ ]  
    Fichier docs : `docs/tasks/20-demonstration-livraison.md`

## 12. Plan de commits Git

Le projet doit viser **au minimum 20 commits**, chacun lié à une tâche unique.

### Commit 01 — Harmoniser le design des vues existantes
- Tâche liée : 1
- Fichier documentation : `docs/tasks/01-design-views-existantes.md`
- Objectif : rendre les pages actuelles cohérentes avant d’ajouter le reste.
- Fichiers touchés : `Views/Shared/_Layout.cshtml`, `wwwroot/css/site.css`, vues Evenements et Reservations.
- Test : ouvrir toutes les vues existantes dans le navigateur.
- Commande Git : `git add . && git commit -m "style: harmonize existing MVC views design"`
- Critère de validation : les pages ont le même style et restent fonctionnelles.

### Commit 02 — Créer les partial views et composants UI réutilisables
- Tâche liée : 2
- Fichier documentation : `docs/tasks/02-partials-ui-reutilisables.md`
- Objectif : centraliser les morceaux d’interface réutilisables.
- Fichiers touchés : `Views/Shared/_EventCard.cshtml`, `Views/Shared/_AlertMessages.cshtml`, `Views/Shared/_DashboardCard.cshtml`.
- Test : vérifier l’affichage dans plusieurs pages.
- Commande Git : `git add . && git commit -m "feat: add reusable shared UI partials"`
- Critère de validation : les partials peuvent être appelés sans erreur.

### Commit 03 — Nettoyer la structure MVC et clarifier Identity
- Tâche liée : 3
- Fichier documentation : `docs/tasks/03-structure-mvc-auth-roles.md`
- Objectif : corriger la base technique avant les fonctionnalités métier.
- Fichiers touchés : `Program.cs`, `ApplicationDbContext.cs`, modèles si besoin.
- Test : `dotnet build`.
- Commande Git : `git add . && git commit -m "refactor: clean MVC structure and identity setup"`
- Critère de validation : l’application démarre avec une configuration cohérente.

### Commit 04 — Finaliser l’authentification et les rôles
- Tâche liée : 4
- Fichier documentation : `docs/tasks/04-authentification-roles.md`
- Objectif : gérer `Utilisateur` et `Organisateur` proprement.
- Fichiers touchés : pages Identity, `Program.cs`, `ApplicationUser.cs`.
- Test : inscription et connexion avec deux rôles.
- Commande Git : `git add . && git commit -m "feat: finalize identity roles"`
- Critère de validation : chaque compte reçoit le bon rôle.

### Commit 05 — Finaliser le CRUD sécurisé des événements
- Tâche liée : 5
- Fichier documentation : `docs/tasks/05-gestion-evenements-crud.md`
- Objectif : sécuriser création, édition et suppression des événements.
- Fichiers touchés : `Evenement.cs`, `EvenementsController.cs`, vues Evenements, `ApplicationDbContext.cs`.
- Test : créer et modifier un événement avec un compte organisateur.
- Commande Git : `git add . && git commit -m "feat: secure event CRUD for organizers"`
- Critère de validation : un organisateur gère uniquement ses événements.

### Commit 06 — Ajouter la recherche, les filtres et les événements à venir
- Tâche liée : 6
- Fichier documentation : `docs/tasks/06-recherche-filtrage-evenements.md`
- Objectif : simplifier la découverte des événements.
- Fichiers touchés : controller et vue Index des événements.
- Test : chercher un titre et filtrer une catégorie.
- Commande Git : `git add . && git commit -m "feat: add event search and filtering"`
- Critère de validation : les filtres donnent les bons résultats.

### Commit 07 — Finaliser les réservations avec gestion des places et conflits
- Tâche liée : 7
- Fichier documentation : `docs/tasks/07-reservations-places-conflits.md`
- Objectif : empêcher les sur-réservations et gérer les conflits.
- Fichiers touchés : `Reservation.cs`, `ReservationsController.cs`, `Evenement.cs`, vues Reservations.
- Test : réserver une place restante et vérifier le refus quand l’événement est complet.
- Commande Git : `git add . && git commit -m "feat: manage reservations and event capacity"`
- Critère de validation : le stock de places est cohérent.

### Commit 08 — Ajouter la page Mes réservations
- Tâche liée : 8
- Fichier documentation : `docs/tasks/08-mes-reservations.md`
- Objectif : afficher les réservations de l’utilisateur connecté.
- Fichiers touchés : nouveau controller ou action dédiée, vue dédiée, navigation.
- Test : ouvrir la page avec un compte utilisateur.
- Commande Git : `git add . && git commit -m "feat: add my reservations page"`
- Critère de validation : l’utilisateur voit uniquement ses réservations.

### Commit 09 — Ajouter la page Mes événements organisateur
- Tâche liée : 9
- Fichier documentation : `docs/tasks/09-mes-evenements-organisateur.md`
- Objectif : afficher les événements créés par l’organisateur.
- Fichiers touchés : controller dédié ou action dédiée, vue dédiée.
- Test : ouvrir la page avec un compte organisateur.
- Commande Git : `git add . && git commit -m "feat: add organizer events page"`
- Critère de validation : seuls les événements du propriétaire apparaissent.

### Commit 10 — Ajouter le système de favoris
- Tâche liée : 10
- Fichier documentation : `docs/tasks/10-favoris.md`
- Objectif : permettre l’ajout et la suppression des favoris.
- Fichiers touchés : modèle `Favori`, `FavorisController.cs`, vues Favoris, `ApplicationDbContext.cs`.
- Test : ajouter un favori puis le retirer.
- Commande Git : `git add . && git commit -m "feat: add favorites system"`
- Critère de validation : l’utilisateur gère sa liste personnelle.

### Commit 11 — Ajouter les avis et commentaires
- Tâche liée : 11
- Fichier documentation : `docs/tasks/11-avis-commentaires.md`
- Objectif : permettre les retours utilisateurs sur les événements.
- Fichiers touchés : modèle `Avis`, controller et vues associées.
- Test : publier un avis puis vérifier l’interdiction du doublon.
- Commande Git : `git add . && git commit -m "feat: add event reviews"`
- Critère de validation : un seul avis par utilisateur et par événement.

### Commit 12 — Ajouter le scoring fidélité
- Tâche liée : 12
- Fichier documentation : `docs/tasks/12-scoring-fidelite.md`
- Objectif : calculer les points utilisateur.
- Fichiers touchés : `ApplicationUser.cs`, logique métier, vues profil si besoin.
- Test : vérifier l’augmentation après réservation, avis et favori.
- Commande Git : `git add . && git commit -m "feat: add user loyalty scoring"`
- Critère de validation : le score évolue correctement.

### Commit 13 — Ajouter le dashboard organisateur
- Tâche liée : 13
- Fichier documentation : `docs/tasks/13-dashboard-organisateur.md`
- Objectif : afficher les statistiques principales.
- Fichiers touchés : `DashboardController.cs`, ViewModel, vues Dashboard.
- Test : consulter le tableau de bord avec un organisateur.
- Commande Git : `git add . && git commit -m "feat: add organizer dashboard"`
- Critère de validation : les statistiques sont lisibles et cohérentes.

### Commit 14 — Ajouter le top 5 des participants
- Tâche liée : 14
- Fichier documentation : `docs/tasks/14-top-5-participants.md`
- Objectif : classer les meilleurs participants.
- Fichiers touchés : dashboard, requêtes EF Core, vues statistiques.
- Test : vérifier le classement sur plusieurs réservations.
- Commande Git : `git add . && git commit -m "feat: add top participants ranking"`
- Critère de validation : le classement est basé sur les données réelles.

### Commit 15 — Ajouter les recommandations personnalisées
- Tâche liée : 15
- Fichier documentation : `docs/tasks/15-recommandations.md`
- Objectif : proposer des événements pertinents.
- Fichiers touchés : controller dédié, ViewModel, vue dédiée.
- Test : comparer les suggestions avec l’historique utilisateur.
- Commande Git : `git add . && git commit -m "feat: add personalized recommendations"`
- Critère de validation : les recommandations utilisent réservations et favoris.

### Commit 16 — Améliorer les validations et messages d’erreur
- Tâche liée : 16
- Fichier documentation : `docs/tasks/16-validations-messages.md`
- Objectif : rendre les erreurs compréhensibles.
- Fichiers touchés : modèles, controllers, vues, partial alert messages.
- Test : provoquer des erreurs de validation.
- Commande Git : `git add . && git commit -m "fix: improve validation messages"`
- Critère de validation : les messages sont clairs pour un débutant.

### Commit 17 — Sécuriser les accès et tester les rôles
- Tâche liée : 17
- Fichier documentation : `docs/tasks/17-securite-roles.md`
- Objectif : empêcher les accès non autorisés.
- Fichiers touchés : controllers, filtres d’autorisation, navigation.
- Test : tenter l’accès direct par URL.
- Commande Git : `git add . && git commit -m "security: enforce role-based access"`
- Critère de validation : l’accès interdit est correctement bloqué.

### Commit 18 — Améliorer l’interface finale et le responsive
- Tâche liée : 18
- Fichier documentation : `docs/tasks/18-interface-finale.md`
- Objectif : polir les derniers écrans.
- Fichiers touchés : vues restantes, CSS, layout.
- Test : vérifier le rendu mobile et desktop.
- Commande Git : `git add . && git commit -m "style: polish final responsive UI"`
- Critère de validation : l’interface est homogène partout.

### Commit 19 — Tester tous les scénarios principaux
- Tâche liée : 19
- Fichier documentation : `docs/tasks/19-tests-complets.md`
- Objectif : valider tous les parcours importants.
- Fichiers touchés : notes de test si besoin.
- Test : lancer toute la checklist manuelle.
- Commande Git : `git add . && git commit -m "test: document full scenario checks"`
- Critère de validation : les scénarios principaux passent sans blocage.

### Commit 20 — Préparer la démonstration finale et la livraison
- Tâche liée : 20
- Fichier documentation : `docs/tasks/20-demonstration-livraison.md`
- Objectif : finaliser le projet pour la présentation.
- Fichiers touchés : documentation, éventuelles corrections finales.
- Test : revue finale du projet complet.
- Commande Git : `git add . && git commit -m "chore: prepare final delivery"`
- Critère de validation : le projet est prêt à être montré.

## 13. Fichiers Markdown à générer pour expliquer chaque étape

Fichiers de tâche à créer dans `docs/tasks/` :

- `01-design-views-existantes.md`
- `02-partials-ui-reutilisables.md`
- `03-structure-mvc-auth-roles.md`
- `04-authentification-roles.md`
- `05-gestion-evenements-crud.md`
- `06-recherche-filtrage-evenements.md`
- `07-reservations-places-conflits.md`
- `08-mes-reservations.md`
- `09-mes-evenements-organisateur.md`
- `10-favoris.md`
- `11-avis-commentaires.md`
- `12-scoring-fidelite.md`
- `13-dashboard-organisateur.md`
- `14-top-5-participants.md`
- `15-recommandations.md`
- `16-validations-messages.md`
- `17-securite-roles.md`
- `18-interface-finale.md`
- `19-tests-complets.md`
- `20-demonstration-livraison.md`

## 14. Tests manuels globaux

Checklist globale :

- inscription utilisateur ;
- inscription organisateur ;
- connexion ;
- déconnexion ;
- accès par rôle ;
- création événement ;
- modification événement ;
- suppression événement ;
- recherche événement ;
- filtre catégorie ;
- réservation ;
- gestion des places restantes ;
- événement complet ;
- mes réservations ;
- mes événements ;
- favoris ;
- avis ;
- scoring ;
- dashboard ;
- top 5 participants ;
- recommandations ;
- accès interdit direct par URL.

## 15. Configuration manuelle à faire

À vérifier manuellement :

- les packages NuGet ;
- la chaîne de connexion ;
- SQL Server ou LocalDB ;
- `ApplicationDbContext` ;
- les migrations ;
- Identity ;
- les rôles ;
- Bootstrap ;
- `site.css` ;
- les liens de navigation.

## 16. Design professionnel mais étudiant

Direction UI recommandée :

- couleurs sobres et modernes ;
- navbar claire et lisible ;
- boutons Bootstrap cohérents ;
- cards pour les événements ;
- formulaires simples ;
- tableaux propres pour les listes ;
- dashboard sous forme de blocs ou cards ;
- badges pour les statuts ;
- messages d’erreur et de succès visibles ;
- pages vides avec message utile ;
- footer discret.

## 17. Conclusion

État actuel :

- la base MVC existe déjà ;
- Identity est présent ;
- les modèles `Evenement` et `Reservation` existent ;
- les vues scaffoldées existent ;
- le design et plusieurs règles métier restent à finaliser.

Ordre recommandé :

1. harmoniser le design ;
2. corriger la structure et la sécurité ;
3. finaliser les événements ;
4. terminer les réservations ;
5. ajouter favoris, avis, scoring et dashboard ;
6. finir par les tests et la livraison.

Premier commit à faire :

- `style: harmonize existing MVC views design`

Premier fichier `docs/tasks/` à générer :

- `docs/tasks/01-design-views-existantes.md`
