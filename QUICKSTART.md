#  Guide de dmarrage rapide - GRH SENTECH

##  5 minutes pour dmarrer

### 1 Prrequis
```bash
# Vrifier les installations
dotnet --version              # >= 9.0
psql --version               # >= 15
```

### 2 PostgreSQL - Initialisation BD
```bash
# Option A : Utiliser le script SQL
psql -U postgres -f init-database.sql

# Option B : Commandes manuelles
psql -U postgres
CREATE DATABASE grh_db WITH ENCODING = 'UTF8';
\c grh_db
\q
```

### 3 Restaurer dpendances
```bash
cd ExamenCs
dotnet restore
```

### 4 Appliquer les migrations EF Core
```bash
# Option A : CLI dotnet
dotnet ef database update

# Option B : Package Manager Console (Visual Studio)
Update-Database
```

### 5 Lancer l'application
```bash
dotnet run

# Ou dans Visual Studio
F5  # ou Ctrl+F5

# URL d'accs
https://localhost:5001
http://localhost:5000
```

---

##  Vrifications aprs dmarrage

### Base de donnes
```bash
# Connexion PostgreSQL
psql -U postgres -d grh_db

# Lister les tables
\dt public.*

# Vrifier les donnes de seed
SELECT COUNT(*) FROM departements;     -- Doit afficher 4
SELECT COUNT(*) FROM employes;         -- Doit afficher 10
SELECT COUNT(*) FROM contrats;         -- Doit afficher 10
SELECT COUNT(*) FROM postes;           -- Doit afficher 7
\q
```

### Application web
1. Acceder  http://localhost:5000
2. Cliquer sur "Employs" dans la navigation
3. Voir la liste de 10 employs
4. Tester les actions : Voir, diter, Supprimer
5. Crer un nouvel employ

---

##  Configuration

### Connexion PostgreSQL
**Fichier:** `appsettings.json`
```json
{
  "ConnectionStrings": {
    "PostgreSQL": "Host=localhost;Database=grh_db;Username=postgres;Password=postgres;Port=5432"
  }
}
```

**Modifier si ncessaire:**
```json
{
  "ConnectionStrings": {
    "PostgreSQL": "Host=<SERVEUR>;Database=<DB>;Username=<USER>;Password=<PWD>;Port=5432"
  }
}
```

### Logging dveloppement
**Fichier:** `appsettings.Development.json`
```json
{
  "Logging": {
    "LogLevel": {
      "Default": "Debug",
      "Microsoft.EntityFrameworkCore": "Debug"
    }
  }
}
```

---

##  Donnes de seed

L'application cre automatiquement :
-  4 **Dpartements** (RH, IT, Finance, Marketing)
-  7 **Postes** avec salaires
-  10 **Employs** avec info complte
-  10 **Contrats** (CDI, CDD, etc.)
-  4 **valuations** de performance
-  3 **Demandes de cong**

### Utilisateurs de test
| Matricule | Nom | Email | Dept | Poste |
|-----------|-----|-------|------|-------|
| EMP202401 | Dupont Jean | jean.dupont@sentech.com | RH | Dir. Gnral |
| EMP202402 | Martin Sophie | sophie.martin@sentech.com | RH | Resp. RH |
| EMP202404 | Lefevre Caroline | caroline.lefevre@sentech.com | IT | Ingnieur Sr |

---

##  Dpannage

### Erreur : Database "grh_db" does not exist
```bash
# Solution : Crer la base
createdb grh_db  # Ou utiliser le script init-database.sql

# Vrifier
psql -l | grep grh_db
```

### Erreur : Connection refused - Port 5432
```bash
# Vrifier PostgreSQL running
# Windows
Get-Service | Where-Object {$_.Name -like "*postgre*"}

# Linux/Mac
brew services list  # ou sudo service postgresql status

# Redmarrer PostgreSQL
# Windows
Restart-Service PostgreSQL-x64-15

# Linux/Mac
sudo service postgresql restart
```

### Erreur : Migrations not applied
```bash
# Rappliquer les migrations
dotnet ef database drop --force
dotnet ef database update

# Ou en Package Manager Console
Drop-Database -Force
Update-Database
```

### Application lente au premier dmarrage
C'est normal ! EF Core compiling des queries + Lazy Loading setup.
Les accs suivants seront plus rapides.

---

##  Fonctionnalits cls

### Liste des employs (`/Employe`)
-  Tableau de 10 employs par page
-  Pagination avec 1re/dernire page
-  Statut du contrat avec badge color
-  Salaire actuel affich

### Crer un employ (`/Employe/Create`)
-  Matricule et email uniques
-  Validation : ge  18 ans
-  Slection dpartement/poste
-  Messages d'erreur clairs

### Ajouter un contrat (`/Employe/AjouterContrat/1`)
-  Vrification : un seul contrat actif
-  Salaire dans la plage autorise
-  Types : CDI, CDD, Stage, Apprentissage
-  Dates de fin obligatoires (sauf CDI)

### Transfrer un employ
 (Bonus avanc non dans UI, accessible via service)

---

##  Sauvegardes

### Exporter la base
```bash
pg_dump -U postgres grh_db > grh_db_backup.sql
```

### Importer une sauvegarde
```bash
psql -U postgres -d grh_db -f grh_db_backup.sql
```

---

##  Documentation supplmentaire

- **README.md** : Prsentation gnrale
- **PRINCIPES_SOLID.md** : Explications architecture SOLID
- **CHECKLIST.md** : Validation des exercices

---

##  Architecture

```

      Vues (Bootstrap 4)         
   Index, Create, Edit, ...      

                 

    EmployeController            
   (Orchestration & Routage)     

                 

    EmployeService              
  (Mtier: RG01-RG07)           

                 

  Repositories                   
  (EmployeRepository, etc.)      

                 

   ApplicationDbContext          
   (Entity Framework Core)       

                 

      PostgreSQL Database        
        (grh_db)                 

```

---

##  Tests manuels recommands

1. **Crer un employ**
   - ge < 18  Erreur 
   - Email dupliqu  Erreur 
   - Donnes valides  Succs 

2. **Ajouter un contrat**
   - Salaire < Minimum  Erreur 
   - Deux contrats actifs  Erreur 
   - Contrat valide  Succs 

3. **Paginer la liste**
   - Premire page  Bouton Premire dsactiv 
   - Dernire page  Bouton Dernire dsactiv 
   - Navigation fonctionne 

4. **Supprimer un employ**
   - Avec CDI actif  Erreur 
   - Avec congs en attente  Erreur 
   - Libre  Succs 

---

##  Prochaines tapes

- [ ] Ajouter tests unitaires (xUnit)
- [ ] Ajouter tests d'intgration
- [ ] Dployer sur Azure App Service
- [ ] Ajouter authentification/autorisation
- [ ] Ajouter audit logging
- [ ] Implmenter recherche avance
- [ ] Ajouter export PDF/Excel

---

**Bon dveloppement ! **

*Pour questions : consulter README.md et PRINCIPES_SOLID.md*
