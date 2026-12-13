# Boutique en ligne — ASP.NET Core MVC

Application de vente en ligne réalisée dans le cadre des TP N°2, N°3 et N°4
(enseignant : Malek Zribi, ESSAT Gabès).

## Fonctionnalités

- Page d'accueil avec catégories et nouveautés
- Catalogue : liste en cartes, pagination, filtre par catégorie, recherche
- Gestion des produits et des catégories (création, modification, suppression, envoi d'image)
- Inscription, connexion et déconnexion (ASP.NET Identity)
- Rôles **Admin**, **Manager** et **User**, avec autorisations par rôle
- Panier (ajout, quantité +/−, suppression)
- Commande avec adresse et mode de paiement (carte, PayPal, paiement à la livraison)
- Interface responsive, thème rose et violet

## Technologies

ASP.NET Core MVC (.NET 10) · Entity Framework Core (Code First) · SQL Server LocalDB ·
ASP.NET Identity · Bootstrap 5 · jQuery

## Lancer le projet

1. Ouvrir la solution `WebApplicationtp2.slnx` dans Visual Studio.
2. Créer la base de données : dans la *Console du Gestionnaire de package*, lancer `Update-Database`.
3. Lancer l'application (F5) et créer un compte via **Créer un compte**.
4. Pour obtenir les droits d'administration : retirer temporairement
   `[Authorize(Roles = "Admin")]` de `AdminController`, créer le rôle `Admin`
   depuis `/Admin/CreateRole`, s'ajouter à ce rôle depuis `/Admin/ListRoles`,
   puis remettre l'attribut et se reconnecter.

## Structure

- `Models/` : entités, contexte EF Core, repositories
- `ViewModels/` : modèles des formulaires
- `Controllers/` : logique des pages
- `Views/` : pages Razor
- `wwwroot/` : CSS, JavaScript et images
- `Migrations/` : historique de la base de données
