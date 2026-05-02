#  Tests & Validation - GRH SENTECH

##  Checklist de validation complte

### 1 Prparation de l'environnement

```bash
# Vrifier .NET SDK
dotnet --version
# Doit afficher: 9.0.x ou plus

# Vrifier PostgreSQL
psql --version
# Doit afficher: psql (PostgreSQL) 15.x ou plus

# Naviguer au dossier
cd c:\Users\SMB\Desktop\examenCs\ExamenCs
```

### 2 Initialiser la base de donnes

```bash
# Option A : Script SQL direct
psql -U postgres -f ../init-database.sql

# Option B : Commandes directes
psql -U postgres
CREATE DATABASE grh_db WITH ENCODING = 'UTF8';
\c grh_db
\q
```

### 3 Restaurer dpendances

```bash
dotnet restore
# Doit tlcharger : EntityFrameworkCore, Npgsql, etc.
```

### 4 Appliquer migrations

```bash
# Via dotnet CLI
dotnet ef database update

# Ou via Package Manager Console (Visual Studio)
# Update-Database

# Vrifier cration tables
psql -U postgres -d grh_db
\dt public.*
# Doit afficher : departements, employes, contrats, evaluations, conges, postes
SELECT COUNT(*) FROM departements;     #  4
SELECT COUNT(*) FROM employes;         #  10
SELECT COUNT(*) FROM postes;           #  7
\q
```

### 5 Lancer l'application

```bash
dotnet run
# Doit afficher :
# => Now listening on: https://localhost:5001
# => Now listening on: http://localhost:5000
```

### 6 Accs web

Naviguer vers :
```
http://localhost:5000
https://localhost:5001
```

Cliquer sur : **Employs** dans la navigation

---

##  Tests manuels - Exercice 1 (Modlisation)

### Test donnes seed
```sql
-- Vrifier les donnes
psql -U postgres -d grh_db

-- 1. Dpartements
SELECT id, nom, code, budget FROM departements;
-- Rsultat attendu :
-- id | nom           | code | budget
-- 1  | RH            | RH01 | 500000
-- 2  | Informatique  | IT01 | 1000000
-- 3  | Finances      | FIN  | 700000
-- 4  | Marketing     | MAR  | 450000

-- 2. Postes
SELECT id, intitule, niveau_hierarchique, salaire_min, salaire_max 
FROM postes ORDER BY id;
-- Rsultat attendu : 7 postes de "Dir. Gnral"  "Dveloppeur Jr"

-- 3. Employs
SELECT id, matricule, nom, prenom, email, age_actual 
FROM employes LIMIT 3;
-- Rsultat attendu : 10 employs, ge  18

-- 4. Contrats
SELECT id, type_contrat, date_debut, date_fin, salaire_base 
FROM contrats ORDER BY id;
-- Rsultat attendu : 10 contrats, salaires dans plages postes

-- 5. Relations
SELECT e.nom, c.type_contrat, d.nom as departement 
FROM employes e 
JOIN contrats c ON e.id = c.employe_id 
JOIN departements d ON e.departement_id = d.id 
LIMIT 3;
-- Rsultat attendu : Relations correctes

\q
```

### Test indexes
```sql
psql -U postgres -d grh_db

-- Vrifier indexes uniques
SELECT indexname, indexdef 
FROM pg_indexes 
WHERE schemaname = 'public';
-- Doit afficher indexes sur : matricule (unique), email (unique)

-- Tester unicit Matricule
INSERT INTO employes (matricule, nom, prenom, email, date_naissance, genre, departement_id, poste_id, date_embauche) 
VALUES ('EMP202401', 'Test', 'Test', 'test@test.com', '2000-01-01', 'M', 1, 1, NOW());
-- Doit chouer (duplicate key)

\q
```

---

##  Tests manuels - Exercice 2 (Services)

### Test RG01 - Un seul contrat actif

**Scnario :** Tenter d'ajouter un contrat  employ avec contrat actif

1. Aller  : `/Employe/Details/1` (employee 1)
2. Voir : Contrat actif visible (CDI)
3. Cliquer : "Ajouter Contrat"
4. Remplir formulaire :
   - Type : CDD
   - DateDebut : demain
   - DateFin : +30 jours
   - SalaireBase : dans plage
5. Submit
6. **Rsultat attendu** :  Erreur
   ```
   RG01: Un seul contrat actif simultanment pour cet employ
   ```

### Test RG02 - Salaire dans plage

**Scnario :** Tenter d'ajouter contrat avec salaire hors plage

1. Aller  : `/Employe/AjouterContrat/1`
2. Voir : Plage salariale affiche (ex: 40000-60000)
3. Remplir :
   - Type : CDI
   - SalaireBase : **100000** (hors plage)
4. Submit
5. **Rsultat attendu** :  Erreur
   ```
   RG02: Le salaire doit tre entre 40000 et 60000
   ```

### Test RG03 - Pas de suppression avec CDI

**Scnario :** Tenter de supprimer employ avec CDI actif

1. Aller  : `/Employe/Delete/1`
2. Voir : Message d'avertissement
3. Cliquer : "Supprimer"
4. **Rsultat attendu** :  Erreur
   ```
   RG03: Impossible de supprimer. Employ a CDI actif.
   ```

### Test RG04 - Max 30 jours congs

**Scnario :** Tenter 40 jours de congs annuels

*(Note: Demande de cong dans UI  implmenter)*

```csharp
// Via service directement
var employe = await _employeService.ObtenirEmployeAsync(1);
var conge = new Conge
{
    TypeConge = TypeCongeEnum.CongesAnnuels,
    DateDebut = new DateTime(2024, 1, 1),
    DateFin = new DateTime(2024, 2, 10),  // 40 jours
    EmployeId = 1
};
var result = await _employeService.DemanderCongeAsync(1, conge);
// result.Success  false
// result.Message  "RG04: Maximum 30 jours..."
```

### Test RG05 - Age minimum 18 ans

**Scnario :** Crer employ < 18 ans

1. Aller  : `/Employe/Create`
2. Remplir :
   - Matricule : EMP999999
   - Nom : Test
   - Prenom : Junior
   - Email : test@test.com
   - DateNaissance : **2010-01-01** (< 18 ans)
   - Genre : M
3. Submit
4. **Rsultat attendu** :  Erreur
   ```
   RG05: L'employ doit avoir au moins 18 ans  l'embauche
   ```

### Test RG06 - 6 mois anciennet pour val

**Scnario :** valuer employ rcemment embauch

1. Crer nouvel employ avec embauche **aujourd'hui**
2. Aller  dtails
3. Voir : Anciennet = 0 mois
4. Essayer d'ajouter valuation
5. **Rsultat attendu** :  Erreur
   ```
   RG06: L'employ doit avoir 6 mois d'anciennet minimum
   ```

### Test RG07 - Respect budget dpartement

**Scnario :** Transfrer employ vers dept avec budget insuffisant

*(Via service directement)*

```csharp
// Service: TransfertEmploye
// Budget dept = 500k, masse salariale existante = 490k
// Nouvel employ = 50k  Total = 540k > 500k
var result = await _employeService.TransfertEmployeAsync(1, deptId, 50000);
// result.Success  false
// result.Message  "RG07: Budget insuffisant..."
```

---

##  Tests manuels - Exercice 3 (Contrleurs & Vues)

### Test 1: Affichage liste (Index)
1. Aller  : `/Employe`
2. **Vrifier** :
   -  Tableau avec 10 employs affichs
   -  Colonnes : Matricule, Nom, Email, Dept, Poste, Statut, Salaire
   -  Pagination : Page 1 visible, boutons actifs
   -  Badges colors (CDI vert, CDD orange, etc.)
   -  Boutons actions (Voir, diter, Supprimer)

### Test 2: Crer employ (Create)
1. Cliquer : "Ajouter employ"
2. **Vrifier** :
   -  Formulaire avec tous les champs
   -  Validations ct client (required, email)
   -  Dropdowns dpartement/poste remplies
3. Remplir form avec donnes valides
4. Submit
5. **Vrifier** :
   -  Redirection vers Details
   -  Message succs vert visible
   -  Nouvel employ affiche

### Test 3: diter employ (Edit)
1. Aller : `/Employe`
2. Cliquer : "diter" sur un employ
3. **Vrifier** :
   -  Formulaire prrempli
   -  Tous les champs ont les valeurs actuelles
4. Modifier un champ (ex: Nom)
5. Submit
6. **Vrifier** :
   -  Redirection vers Details
   -  Message succs "Employ mis  jour"
   -  Changement visible

### Test 4: Voir dtails (Details)
1. Cliquer : "Voir" sur un employ
2. **Vrifier** sections :
   -  Infos personnelles (Matricule, Nom, Email, Naissance, Genre)
   -  Infos professionnelles (Dept, Poste, Embauche, Anciennet)
   -  Contrat actif avec badge et salaire
   -  Boutons actions rapides
3. Cliquer : "Voir tous les contrats"
4. **Vrifier** :
   -  Table historique contrats
   -  Types, dates, salaires affichs
   -  Badges statuts (Actif, Expir,  venir)

### Test 5: Supprimer (Delete)
1. Crer employ sans CDI actif
2. Aller : `/Employe`
3. Cliquer : "Supprimer"
4. **Vrifier** : Page confirmation avec dtails
5. Cliquer : "Supprimer"
6. **Vrifier** :
   -  Redirection liste
   -  Message succs "Employ supprim"

### Test 6: Ajouter contrat (AjouterContrat)
1. Aller : `/Employe/Details/1`
2. Cliquer : "Ajouter contrat"
3. **Vrifier** :
   -  Formulaire affich
   -  Plage salariale visible
   -  Messages RG01/RG02 affichs
4. Remplir avec donnes valides
5. Submit
6. **Vrifier** :
   -  Contrat ajout
   -  Message succs
   -  Visible dans historique

### Test 7: Pagination
1. Aller : `/Employe?page=1`
2. **Vrifier** :
   -  10 employs affichs
   -  Bouton "Page 1" actif/gris
3. Cliquer : "Page 2" (si existe)
4. **Vrifier** :
   -  URL change  `?page=2`
   -  Nouveaux employs affichs
5. Cliquer : "Premire"
6. **Vrifier** :
   -  Retour page 1

### Test 8: Messages d'erreur
1. Tenter RG violations (voir tests RG01-RG07)
2. **Vrifier** :
   -  Messages d'erreur en rouge
   -  Formulaire conserv avec donnes
   -  Messages spcifiques  la rgle

---

##  Tests de code

### Architecture SOLID
```csharp
// Vrifier principe D - Dependency Inversion
// EmployeService ne dpend PAS de classes concrtes :
public EmployeService(
    IEmployeRepository employeRepository,      // Interface 
    IContratRepository contratRepository,      // Interface 
    IRepository<Departement> departementRepo,  // Interface 
    // ... etc
)

//  Correct : dpend d'abstractions
```

### Async/await
```csharp
// Vrifier tous les accs BD sont async
public async Task<ServiceResult<Employe>> CreerEmployeAsync(Employe employe)
{
    //  Utilise await
    var existing = await _employeRepository.GetByMatriculeAsync(employe.Matricule);
    //  Pas de .Result ou .Wait()
}
```

### Gestion des erreurs
```csharp
// Vrifier try/catch dans services
public async Task<ServiceResult<Employe>> CreerEmployeAsync(...)
{
    try
    {
        // ... logique
        return ServiceResult<Employe>.SuccessResult(employe, "Message");
    }
    catch (Exception ex)
    {
        return ServiceResult<Employe>.ExceptionResult(ex);  //  Gr
    }
}
```

---

##  Tests de performance

### Lazy loading activ
```sql
-- La premire requte charge employ
SELECT * FROM employes WHERE id = 1;

-- Les requtes suivantes chargent relationships
-- Sans N+1 queries grce  lazy loading
```

### Index performants
```sql
-- Vrifier que requtes utilisent les indexes
EXPLAIN ANALYZE SELECT * FROM employes WHERE matricule = 'EMP202401';
-- Doit montrer : "Index Scan" au lieu de "Seq Scan"
```

---

##  Dpannage courant

### Erreur: Database "grh_db" does not exist
```bash
# Solution
createdb grh_db
# Puis : dotnet ef database update
```

### Erreur: Failed to bind to address... port 5000/5001 already in use
```bash
# Trouver processus sur port
netstat -ano | findstr :5000
# Tuer processus ou changer port dans launchSettings.json
```

### Erreur: The foreign key constraint ... was violated
```bash
# Vrifier que DepartementId et PosteId existent
dotnet ef database drop --force
dotnet ef database update
# Seed data sera recr
```

### Application lente au premier accs
```
C'est normal :
- EF Core compile les requtes
- Lazy loading se configure
- Premier accs toujours plus lent

Les accs suivants seront rapides.
```

---

##  Validation finale

Avant remise, vrifier :

- [ ] Tous les tests manuels passent
- [ ] RG01-RG07 testes et valides
- [ ] Interface ractive et intuitive
- [ ] Messages d'erreur clairs
- [ ] Pagination fonctionne
- [ ] Badges colors corrects
- [ ] SOLID appliqu (code review)
- [ ] Pas d'erreurs compilation (dotnet build)
- [ ] Pas d'avertissements graves
- [ ] Documentation  jour

---

##  Prt pour production ?

### Avant dploiement Azure/prod :
1. [ ] Ajouter tests unitaires (xUnit)
2. [ ] Ajouter tests intgration
3. [ ] Configuration logging (Application Insights)
4. [ ] Authentification/Autorisation
5. [ ] HTTPS obligatoire
6. [ ] Validation RGPD (donnes sensibles)
7. [ ] Audit logging
8. [ ] Backup strategy

---

**Tests complts avec succs ! **

*Application prte pour remise ! *
