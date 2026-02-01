# ARCHITECTURE
## Vue d’ensemble

BookHub est une plateforme de gestion de bibliothèque numérique basée sur une architecture microservices avec une interface Blazor WebAssembly.

L’architecture repose sur les principes suivants :

Séparation claire des responsabilités

Scalabilité des services

Indépendance du front-end et du back-end

Respect de l’architecture hexagonale (Ports & Adapters)

## Architecture globale

```
[ Blazor WebAssembly ]
        |
        v
[ API Gateway implicite via HTTP ]
        |
        v

| CatalogService | UserService | LoanService   |

        |
        v
     [ PostgreSQL ]
```

Chaque microservice possède sa propre base de données logique (ou schéma dédié).

## Architecture Hexagonale

Chaque service est structuré selon le modèle Hexagonal (Ports & Adapters) :

```
Service
├── Domain
│   ├── Entities
│   └── Ports
├── Application
│   └── Services
├── Infrastructure
│   ├── Persistence
│   ├── HttpClients
│   └── Security
└── Api
    └── Controllers
```

### Responsabilités

Domain : règles métier pures (aucune dépendance)

Application : orchestration des cas d’usage

Infrastructure : implémentations techniques

Api : exposition REST

## Patterns utilisés

Architecture Hexagonale

Repository Pattern

DTO Pattern

Dependency Injection

HTTP Client inter-services

State Container côté Blazor

## Communication inter-services

LoanService → CatalogService : disponibilité des livres

LoanService → UserService : validation utilisateur

Communication via HttpClient typé.

## Sécurité

Authentification JWT

Stockage du token côté client (LocalStorage)

Gestion des rôles (Admin, Librarian, User)

Protection des pages sensibles côté Blazor