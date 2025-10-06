Configuration d'Unity pour que Git fonctionne :

* **Edit → Project Settings → Editor**

  * `Asset Serialization` → **Force Text**
  * `Version Control` → **Visible Meta Files**

# 1. Récupérer les changements de l’équipe

Toujours **pull avant de travailler** :

```bash
git checkout dev
git pull origin dev
```

Pour mettre une branche perso à jour avec les derniers changements :

```bash
git checkout feature/nom_feature
git pull --rebase origin dev
```

# 2. Workflow par type de branche

## A. Créer une feature

1. Mettre à jour `dev` :

```bash
git checkout dev
git pull origin dev
```

2. Créer une branche pour la feature :

```bash
git checkout -b feature/nom_feature
```

3. Coder, puis ajouter et committer :

```bash
git add .
git commit -m "Ajout de xxxxx"
```

4. Pousser la branche vers GitLab :

```bash
git push -u origin feature/nom_feature
```

### Dès que vous avez fini et que tous vos tests passent, ouvrir une **Merge Request** vers `dev`.

---

## B. Corriger un bug en cours de dev

1. Partir de `dev` :

```bash
git checkout dev
git pull origin dev
git checkout -b bugfix/nom_bug
```

2. Coder, puis ajouter et committer :

```bash
git add .
git commit -m "Correction xxxxx"
```

3. Pousser la branche vers gitlab :

```bash
git push -u origin bugfix/nom_bug
```

### Dès que vous avez fini et que tous vos tests passent, ouvrir une **Merge Request** vers `dev`.

---

## C. Corriger un bug en prod, hotfix (TRÈS RARE NORMALEMENT)

1. Partir de `main` :

```bash
git checkout main
git pull origin main
git checkout -b hotfix/nom_bug
```

2. Correction puis commit :

```bash
git add .
git commit -m "Hotfix xxxxx"
```

3. Pousser la branche :

```bash
git push -u origin hotfix/nom_bug
```

4. Créer une **Merge Request** vers `main`.

5. Une fois la correction fusionnée, taguer la nouvelle release :

```bash
git tag -a v1.0.1 -m "Hotfix release v1.0.1"
git push origin v1.0.1
```

6. Reporter le fix dans `dev` pour que la correction soit gardée.

```bash
git checkout dev
git pull origin dev
git merge --no-ff hotfix/nom_bug
git push origin dev
```

---

## D. Préparer une release (c'est moi qui gère)

1. Depuis `dev` :

```bash
git checkout dev
git pull origin dev
git checkout -b release/v1.0.0
```

2. Tests, correctifs mineurs, mise à jour du `CHANGELOG`, ...
3. Fusionner dans `main` (et tagger la version) :

```bash
git checkout main
git merge --no-ff release/v1.0.0
git tag -a v1.0.0 -m "Release version 1.0.0"
git push origin main --tags
```

4. Fusionner aussi dans `dev` :

```bash
git checkout dev
git merge --no-ff release/v1.0.0
git push origin dev
```

---


