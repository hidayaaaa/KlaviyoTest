# Synchronisation SQL Server → Klaviyo (.NET)

> Service .NET qui lit des membres dans SQL Server et les envoie à l'API REST de Klaviyo, avec une architecture en couches : Model · Mapper · Service.

## Architecture
```
SQL Server ──(ADO.NET)──► Mapper ──► KlaviyoMember (payload JSON) ──► Service ──► API REST Klaviyo
```

| Composant | Rôle |
|---|---|
| **Model** `KlaviyoMember` | Représente le JSON attendu par Klaviyo (classes imbriquées `Location`, `Properties`) |
| **Mapper** | Lit les données SQL Server via ADO.NET et construit le payload, en gérant les valeurs `NULL` |
| **Service** | Orchestre la synchronisation : appel du mapper, envoi à l'API, contrôle de la réponse |
| **Program.cs** | Enregistre les composants dans l'injection de dépendances |

## Stack
`C#` · `.NET` · `ADO.NET` · `SQL Server` · `API REST` · `JSON` · injection de dépendances

## Lancer le projet
```bash
dotnet restore
dotnet build
dotnet run
```

Configuration (`appsettings.json`) :
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=YOUR_SERVER;Database=YOUR_DATABASE;Trusted_Connection=True;"
  }
}
```

## Ma démarche
1. **Comprendre l'architecture avant de coder** : identifier le rôle de chaque classe pour ne pas mélanger les responsabilités.
2. **Modèle** : reproduire fidèlement le JSON attendu par l'API.
3. **Mapper** : lecture ADO.NET et gestion des champs `NULL`.
4. **Service** : volontairement simple, une seule responsabilité.
5. **Configuration** : injection de dépendances dans `Program.cs`.

J'ai compilé après chaque étape (`dotnet build`) pour détecter les erreurs dès leur apparition.

## Pour tester
Créer une base locale à partir de `schema.sql`, ajouter des données de test, puis vérifier la lecture ADO.NET, la gestion des `NULL` et le JSON généré avant l'envoi.

## Utilisation de l'IA
J'ai utilisé l'IA pour approfondir certaines notions .NET et valider ma compréhension de l'architecture. J'ai veillé à comprendre chaque partie avant de l'écrire.

## Ce que j'en retiens
L'importance de la séparation des responsabilités, et la construction d'un payload d'API REST à partir de données relationnelles.
