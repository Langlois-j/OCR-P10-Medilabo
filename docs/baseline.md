# Mesures de référence (baseline)

Relevé à chaque `release/sN` pour comparer l'effet des optimisations Green Code (voir la section Green Code du README). Les valeurs ne sont comparables qu'à environnement identique : toute mesure précise son contexte.

## Sprint 1 : page liste et page fiche patient (2026-12-02)

Contexte : Windows, `dotnet run` en profil `http`, environnement Development (build Debug), aucune compression activée, SQL Server en conteneur Docker, un seul utilisateur. Taille du HTML en caractères (≈ octets, les accents comptant pour un seul caractère). Temps : moyenne de 10 requêtes successives sur le Front (page déjà chaude, jeton valide).

### Poids des pages

| Page | HTML | `site.css` | `favicon.ico` | Total 1ʳᵉ visite | Requêtes | JavaScript | Temps moyen |
|---|---|---|---|---|---|---|---|
| Liste `/Patients` (10 patients) | 20 560 | 26 901 | 5 430 | 52 891 | 3 | 1 script inline | 48 ms |
| Fiche `/Patients/Details/1` | 6 343 | 26 901 | 5 430 | 38 674 | 3 | aucun | 21 ms |

Aucune bibliothèque externe (pas de CDN, pas de framework JavaScript). Aucune compression : transferts égaux aux tailles ci-dessus. Visites suivantes : `site.css` et `favicon.ico` peuvent venir du cache du navigateur.

### Appels inter-services par affichage

| Page | Appels | Chemin |
|---|---|---|
| Liste | 1 | Front → Gateway → PatientService |
| Fiche | 1 | Front → Gateway → PatientService |

La page fiche n'appelle ni les notes ni le risque : les zones sont des emplacements (sprints 2 et 3).

### Mémoire au repos (processus .NET, Debug)

| Service | Mémoire (Mo) |
|---|---|
| PatientService | 114 |
| Front | 82 |
| Gateway | 76 |
| AuthService | 60 |

À compléter aux prochaines releases : taille des images Docker et mesures `docker stats` par conteneur (séance 11), appels inter-services de la fiche avec notes et risque (sprints 2 et 3), temps de réponse des endpoints principaux.
