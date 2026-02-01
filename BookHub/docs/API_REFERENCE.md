# API REFERENCE

## LoanService
### Créer un emprunt

POST /api/loans

```
Body :

{
  "userId": "guid",
  "bookId": "guid"
}
```

Réponses :

201 Created

400 BadRequest (règle métier violée)


### Récupérer un emprunt

GET /api/loans/{id}

### Emprunts d’un utilisateur

GET /api/loans/user/{userId}

### Retourner un livre

PUT /api/loans/{id}/return

### Emprunts en retard

GET /api/loans/overdue

## Règles métier LoanService

Maximum 5 emprunts actifs par utilisateur

Durée maximale : 21 jours

Livre indisponible = emprunt refusé

Pénalité : 0,50 € / jour de retard


## Codes HTTP utilisés

200 OK

201 Created

400 Bad Request

401 Unauthorized

403 Forbidden

404 Not Found