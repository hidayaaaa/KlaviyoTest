

## Présentation

Bonjour,

Vous trouverez dans ce dépôt la réalisation du test technique demandé.

J'ai souhaité utiliser ce README non seulement comme une documentation permettant de lancer le projet , mais également comme un compte rendu de ma démarche de réalisation. L'objectif est de vous expliquer comment j'ai abordé le sujet, les choix que j'ai faits et la manière dont j'ai structuré mon travail.


## Ma démarche de réalisation 

Mon premier objectif était d'identifier le rôle de chaque composant plutôt que de coder immédiatement. J'ai rapidement compris que le projet reposait sur une séparation claire des responsabilités :

- le 'Model'  représente le payload JSON envoyé à Klaviyo .
- le ''Mapper'  est chargé de lire les données SQL Server et de construire ce payload .
- le 'Service' orchestre la synchronisation en appelant le mapper puis l'API Klaviyo .

Une fois cette architecture comprise, j'ai décidé d'implémenter les composants dans cet ordre.



## Les étapes que j'ai suivies

### 1. Compréhension de l'architecture

J'ai commencé par analyser la documentation fournie afin de comprendre le fonctionnement global du projet et les interactions entre les différentes classes.

Cette étape m'a permis de visualiser le parcours complet d'un membre :

SQL Server ->   Mapper -> Payload Klaviyo ->  Service -> API Klaviyo 
 


### 2. Création du modèle

J'ai ensuite créé le modèle `KlaviyoMember`.

L'objectif était de représenter fidèlement le JSON attendu par l'API Klaviyo tout en conservant une structure claire grâce aux classes imbriquées ( " Location " et " Properties ").



### 3. Implémentation du Mapper

Une fois le modèle terminé, j'ai développé le mapper.

Le mapper récupère les informations depuis SQL Server via ADO.NET puis construit un objet "KlaviyoMember" .

J'ai également pris en compte les champs pouvant être 'NULL' afin d'éviter les exceptions lors de la lecture des données.


### 4. Implémentation du Service

Le service reste volontairement simple.

Son rôle est uniquement de :

- Récupérer le membre via le mapper 
- Envoyer le payload à Klaviyo
- Vérifier la réponse de l'API 

Je n'ai volontairement pas ajouté de logique métier supplémentaire afin que chaque classe conserve une responsabilité unique.


### 5. Configuration

Enfin, j'ai enregistré les différents services dans l'injection de dépendances ("Program.cs") afin que chaque composant puisse être injecté automatiquement.


## Comment j'ai travaillé


Après chaque modification importante, j'ai compilé le projet (`dotnet build`) afin de vérifier immédiatement que tout fonctionnait avant de poursuivre.

Cette méthode me permet généralement de détecter rapidement une erreur au moment où elle apparaît plutôt qu'à la fin du développement.


## Difficultés rencontrées

La principale difficulté n'a pas été technique mais liée à la compréhension de l'architecture.

Avant de commencer à coder, je voulais être certaine d'avoir bien identifié le rôle de chaque classe afin de ne pas mélanger les responsabilités entre le mapper et le service.

Une fois cette organisation acquise , le développement est devenu beaucoup plus fluide.


## Utilisation de l'IA

 Honnêtement , j'ai utilisé l'IA comme un outil d'accompagnement pour approfondir certaines notions .NET que je connaissais moins et pour confirmer ma compréhension de l'architecture proposée.

En revanche, je me suis assurée de comprendre chaque partie  avant de commencer le  projet. L'objectif n'était pas uniquement d'obtenir une solution fonctionnelle, mais également de comprendre les choix réalisés.

# Lancer le projet

```bash
dotnet restore
dotnet build
dotnet run
```



# Exemple de configuration

   json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=YOUR_SERVER;Database=YOUR_DATABASE;Trusted_Connection=True;"
  }
}




# Si je devais tester le mapper

Ne disposant pas d'une base SQL Server correspondant exactement au sujet, j'aurais créé une base locale à partir du script "schema.sql", ajouté quelques données de test puis vérifié :

- la lecture des données via ADO.NET .
- la gestion des valeurs "NULL" .
- le payload JSON généré avant son envoi à Klaviyo.



## Ce que je retiens

Ce test m'a permis de mieux comprendre l'organisation d'une architecture .NET basée sur la séparation des responsabilités, ainsi que la construction d'un payload destiné à une API REST à partir de données SQL Server.

Au-delà de l'implémentation, il m'a surtout rappelé l'importance de prendre le temps de comprendre un projet avant de commencer à développer. 

 