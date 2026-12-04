# TP – On teste l'API Moment Jeux

L'API marche (enfin, normalement). Il y a déjà quelques tests dans `HesiasTest.Tests`, mais une bonne partie du code n'est couverte par aucun. Ton job : en écrire.

## Les commandes

Lancer la base (+ phpMyAdmin) et l'API :

```bash
docker compose up -d --build
```

| URL | |
|---|---|
| http://localhost:5080/scalar | Pour jouer avec l'API |
| http://localhost:8080 | phpMyAdmin |

Lancer l'API depuis Rider / le terminal plutôt que dans Docker :

```bash
docker compose up -d mariadb
dotnet run --project HesiasTest
```

Il y a aussi des requêtes toutes prêtes dans `HesiasTest/HesiasTest.http`.

Lancer les tests (pas besoin de Docker, ils tournent sur SQLite en mémoire) :

```bash
dotnet test
dotnet test --coverage
```

Remettre la base à zéro :

```bash
docker compose down
rm -rf .docker/mariadb
docker compose up -d
```

## Ce qu'il y a dans le projet

```
HesiasTest/
  Controllers/   les endpoints
  Services/      la logique métier
  Entities/      les tables
  Dtos/          ce qui entre et sort en JSON
HesiasTest.Tests/
  Unit/          tests unitaires
  Functional/    tests HTTP
  Support/       base de test et données de test
```

Si tu vois 28 tests au vert avec `dotnet test`, c'est bon. Jette un œil aux tests existants : tout ce dont tu as besoin s'y trouve.

## Les règles métier

- 400 = requête invalide / règle métier, 404 = introuvable, 409 = conflit.
- Une note d'avis va de 0 à 20, un joueur ne laisse qu'un avis par jeu, un avis n'est modéré qu'une fois.
- Les slugs sont générés à partir du nom et doivent être uniques.
- On ne supprime pas un genre/plateforme/… utilisé par un jeu, ni un jeu qui a des avis.
- Un jeu doit avoir au moins une plateforme, et toutes ses références doivent exister.
- À l'inscription : email et pseudo uniques, 13 ans minimum.
- La moyenne d'un jeu ne compte que les avis modérés.

## 1. Échauffement

Teste les fonctions pures :

- `SlugHelper.Slugify`
- `AgeCalculator.AgeAt`
- `Pagination.Validate`

Essaie de trouver un cas qui casse. S'il y en a un, corrige-le.

## 2. Les services

Teste les règles métier directement sur les services, avec la base SQLite en mémoire :

- `NamedEntityService<Genre>` : création, renommage, suppression
- `GameService` : création, modification, suppression
- `GamerService` : inscription, recherche paginée

Pour l'inscription, on ne veut pas de vrai bcrypt dans les tests : à toi de te débrouiller.

## 3. L'API

Mêmes sujets, mais cette fois en passant par HTTP. Vérifie surtout les codes de retour et ce que contient la réponse.

Minimum syndical :

- tout le CRUD d'un référentiel (genre ou plateforme, au choix)
- créer un jeu, puis le retrouver dans `GET /api/games`
- inscrire un joueur, puis tenter de le réinscrire
- `GET /api/reviews/pending`

## 4. Bonus

- Il y a probablement des bugs dans l'appli. Si un test en trouve un, garde-le et corrige le code.
- Combien de lignes de `Services/` tes tests couvrent ?
- Écris un test qui échoue, puis le code qui le fait passer : ajoute un endpoint `GET /api/games/{id}/platforms`.
