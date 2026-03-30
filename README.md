# Sifc.DemandeSvc

## Build

Lancer `dotnet build -tl` pour build la solution.

## Run

Pour run l'api:

```bash
cd .\src\Sifc.DemandeSvc.Api\
dotnet watch run
```

## Code Styles & Formatting

The **.editorconfig** file defines the coding styles applicable to this solution.

## Design

### Command

Le gestionnaire de commande doit :
	
	- Exécutez la transaction d’un seul agrégat.
	- (Facultatif) Déclenchez des événements de domaine pour les effets secondaires (par exemple, OrderStartedDomainEvent).

### Domain Events
Un événement de domaine est quelque chose qui s’est produit dans le domaine et dont vous voulez que les autres parties du même domaine (in-process) soient informées.

Le gestionnaire d'evenement de domaine doit :

	- Vérifiez ou créez l’acheteur et la méthode de paiement.
	- Créez et envoyez un événement d’intégration associé au bus d’événements pour propager les états sur les microservices ou déclencher des actions externes, comme l’envoi d’un e-mail à l’acheteur.
	- Gérez les autres effets secondaires.