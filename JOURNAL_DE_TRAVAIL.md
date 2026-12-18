# Journal de travail — ContrBande Tounsia 🇹🇳

Ce fichier explique qui a fait quoi, comment ça marche, et quel code ou quelle ressource externe a été utilisé.

---

## 17/12/2026 — Asma Daoud : création du projet

- Création du projet **Unity 6 (6000.6.10f1)** avec le rendu **URP**.
- README du projet (description du jeu, équipe, crédits).
- Scène de test **`Assets/Scenes/Level_Prototype.unity`** :
  - `sol` (le terrain), `obstacle1`, `obstacle2`
  - `PlayCar` : la voiture, avec un **Rigidbody** (1800 kg) et 4 **WheelColliders** (`WC_FL`, `WC_FR`, `WC_RL`, `WC_RR`)
  - le modèle 3D **Toyota Land Cruiser** (`Assets/Models`, stocké avec Git LFS)
- Premier script **`CarController.cs`** : il lit les flèches du clavier.
- Dossiers préparés : Audio, Materials, Prefabs, Textures, UI.

---

## 18/12/2026 — Lina Aounallah

### 1. La voiture roule — `Assets/Scripts/CarController.cs`

**Problèmes trouvés :**
- Le script lisait le clavier, mais n'envoyait **aucune force aux roues**.
- Le script n'était **attaché à aucun objet** de la scène, donc Unity ne l'exécutait pas.

**Ce que fait le script maintenant :**
| Partie | Rôle |
|---|---|
| `Start()` | Trouve les 4 roues grâce à leur nom (`WC_FL`, `WC_FR`, `WC_RL`, `WC_RR`). |
| `FixedUpdate()` | Lit les flèches, puis applique les forces aux roues (50 fois par seconde, au rythme de la physique). |
| `motorTorque` | Force du moteur sur les **roues arrière** (propulsion, comme un vrai pickup). |
| `steerAngle` | Angle des **roues avant** pour tourner. |
| `brakeTorque` | Frein : **Espace** = frein fort ; aucune flèche = la voiture ralentit toute seule. |

**Commandes :** ⬆️ avancer · ⬇️ reculer · ⬅️➡️ tourner · Espace = freiner

### 2. Correction de l'inclinaison de la voiture

**Problème :** les 4 WheelColliders n'étaient pas à la même hauteur (`WC_FL` était presque 1 m trop bas), donc la voiture penchait vers l'avant.

**Correction :** les 4 roues sont maintenant symétriques :

| Roue | X | Y | Z |
|---|---|---|---|
| WC_FL (avant gauche) | -0.7 | 0.355 | 2.028 |
| WC_FR (avant droite) | 0.7 | 0.355 | 2.028 |
| WC_RL (arrière gauche) | -0.7 | 0.355 | -1.119 |
| WC_RR (arrière droite) | 0.7 | 0.355 | -1.119 |

### 3. Les écritures en arabe sur la voiture

- **Sur le côté :** « شيل عيونك عنّي تركني أعرف أغنّي » (chil 3younak 3anni trekni a3raf aghanni), police **Aref Ruqaa**.
- **À l'arrière :** « الرّخ لا » (errakh lé), police **Amiri**.
- Unity n'affiche pas bien l'arabe en texte : les lettres sont séparées et à l'envers. Les phrases ont donc été faites en **images PNG transparentes** (`Assets/Textures/Texte_Voiture_Arabe.png`, `Texte_Errakh_La.png`).
- Chaque phrase est posée sur un **Quad** (rectangle plat), enfant de `PlayCar`, donc elle bouge avec la voiture.
- Matériaux en `Universal Render Pipeline/Unlit`, Surface Type `Transparent`. Le Mesh Collider des Quads a été supprimé (pour ne pas gêner la physique).

### 4. La caméra suit la voiture — `Assets/Scripts/CameraFollow.cs`

- Basé sur un **code open source** (voir « Code externe » plus bas).
- La caméra se place **derrière et au-dessus** de la voiture et la suit en douceur.
- `Vector3.SmoothDamp` : déplacement fluide.
- `Quaternion.LookRotation` + `Quaternion.Lerp` : la caméra tourne doucement pour regarder devant la voiture.
- `LateUpdate()` : la caméra bouge **après** la voiture, donc sans tremblement.

### 5. Le sable gicle des roues — `Assets/Scripts/SandEffect.cs`

- Basé sur un **code open source** (voir « Code externe »).
- Un **Particle System** `Sable` est placé sur les roues arrière `WC_RL` et `WC_RR`.
- `WheelCollider.GetGroundHit` donne le **glissement** de la roue (de côté et vers l'avant).
- Plus la roue glisse (virage trop rapide, forte accélération), plus il y a de sable : `quantité = quantité de départ × (glissement − seuil)`.
- Le sable part du point de contact entre la roue et le sol.

### 6. Le désert et les montagnes — `Assets/Scripts/TerrainDesert.cs`

- Basé sur un **code open source** (voir « Code externe »).
- Script placé sur le **Terrain**. Il se lance dans l'éditeur : ⋮ → **Generer le desert**.
- **Dunes :** bruit de Perlin fractal (plusieurs couches de bruit de plus en plus fines).
- **Montagnes :** de plus en plus hautes vers les bords de la carte.
- **Zones plates :** au centre (le futur quartier) et une route vers l'avant (vers la future frontière).
- **Textures :** sable sur le plat, roche sur les pentes (calculé avec `GetSteepness`), avec les Terrain Layers `TL_Sable` et `TL_Roche`.
- **Palmiers (optionnel) :** placés seulement sur les zones plates, pas sur la route.

### 7. Le drapeau tunisien 🇹🇳

- Image `Drapeau_Tunisie.png` (proportions 3:2), dessinée pour le projet.
- Prévu : sur un mât à l'arrière de la voiture et sur le toit d'une maison du quartier (Quad avec le matériau `Mat_Drapeau`, Render Face `Both`).

### 8. Préparé, pas encore fini

- **Caisses de contrebande** : cubes `Caisse1`..`Caisse4` avec Rigidbody, et le script **`CargoCounter.cs`** (zone `ZoneBenne` en Is Trigger, `OnTriggerEnter` +1 / `OnTriggerExit` −1, affichage avec `OnGUI`).
- **Quartier populaire** avec des maisons blanches et bleues (style tunisien), des palmiers, des voitures garées, des tonneaux.
- **Carte plus grande** (2 km × 2 km), textures et ciel réalistes, post-processing.

---

## Code et ressources externes utilisés

### Code
| Fichier | Source | Licence | Modifications |
|---|---|---|---|
| `CameraFollow.cs` | `SmoothFollow.cs` de **healeycodes** — https://github.com/healeycodes/unity-smooth-camera-follow | MIT | Classe renommée `FollowPlayer` → `CameraFollow` ; suit la **direction de la voiture** (`player.forward` au lieu de `Vector3.back`) ; hauteur relative à la voiture ; regarde devant la voiture ; `LateUpdate` au lieu de `FixedUpdate` ; trouve `PlayCar` toute seule ; valeurs réglées pour une voiture ; commentaires en français. |
| `SandEffect.cs` | `TireMarkCreate.cs` de **Randomation Vehicle Physics** (JustInvoke, Justin Couch) — https://github.com/JustInvoke/Randomation-Vehicle-Physics | MIT | On a gardé seulement la partie particules (`debrisParticles` + la formule glissement − seuil) ; traces de pneus, étincelles et types de sol enlevés ; la roue `Wheel` de RVP est remplacée par le `WheelCollider` d'Unity (`GetGroundHit`) ; le sable part du point de contact ; commentaires en français. |
| `TerrainDesert.cs` | `TerrainGenerator.cs` de **Simple Procedural Terrain** (Scrawk / Justin) — https://github.com/Scrawk/Simple-Procedural-Terrain | MIT | On a gardé les idées de `FillHeights` (bruit fractal), `FillAlphaMap` (texture selon la pente) et `FillTreeInstances` (arbres sur le plat) ; travaille sur le Terrain de la scène, lancé dans l'éditeur ; bruit avec `Mathf.PerlinNoise` ; `SplatPrototype` (supprimé dans Unity 6) remplacé par `TerrainLayer` ; **ajout** des montagnes sur les bords, de la zone plate du quartier et de la route ; seulement des palmiers ; commentaires en français. |
| `CargoCounter.cs` | Exemple `OnTriggerEnter` / `OnTriggerExit` de la **documentation Unity** — https://docs.unity3d.com/ScriptReference/MonoBehaviour.OnTriggerExit.html | Exemple de documentation | Compteur de caisses, filtre sur les objets nommés « Caisse », affichage avec `OnGUI`. |
| `CarController.cs` | Écrit par l'équipe avec l'aide d'une IA (Claude), en suivant la méthode standard des WheelColliders d'Unity | — | — |

### Polices (utilisées seulement pour créer les images PNG des phrases)
| Police | Source | Licence |
|---|---|---|
| **Aref Ruqaa** (Bold) — phrase sur le côté | The Aref Ruqaa Project Authors — https://github.com/alif-type/aref-ruqaa | SIL Open Font License 1.1 |
| **Amiri** (Bold) — « الرّخ لا » | The Amiri Project Authors (Khaled Hosny) — https://github.com/aliftype/amiri | SIL Open Font License 1.1 |

### Images, textures et modèles 3D
| Ressource | Source | Licence |
|---|---|---|
| Toyota Land Cruiser | Sketchfab (voir README) | CC Attribution |
| Textures de sable et de roche (`sand`, `gravier-rouge`) | ⚠️ *À compléter : site d'où viennent ces images* (prévu : « Arid ground textures » de pansapiens — https://opengameart.org/node/33424) | CC0 |
| Drapeau tunisien | Dessiné pour le projet (drapeau national) | — |
| *Prévu* : maisons, palmiers, tonneaux, voitures | Kenney — Retro Urban Kit, Nature Kit, Survival Kit, Car Kit — https://kenney.nl | CC0 |
| *Prévu* : textures, ciel (HDRI) et rochers réalistes | Poly Haven — https://polyhaven.com | CC0 |

---

## Prochaines étapes

- [ ] Terminer les caisses de contrebande et le compteur
- [ ] Drapeau sur la voiture et sur une maison
- [ ] Quartier populaire (Kenney), style tunisien blanc et bleu
- [ ] Carte 2 km × 2 km, textures et ciel réalistes (Poly Haven), post-processing
- [ ] Point d'arrivée (la « frontière ») + écran Gagné / Perdu
- [ ] Faire tourner les roues visibles de la Toyota avec les WheelColliders
- [ ] Sons : moteur, klaxon, sable, caisses, ambiance du quartier, vent, musique tunisienne
