# Mini noyau RTOS bare-metal Round-Robin — STM32F407

Noyau temps réel minimal écrit **from scratch** en C et en assembleur ARM pour la carte **STM32F407 Discovery** (ARM Cortex-M4). Aucun OS ni bibliothèque temps réel (FreeRTOS, etc.) n'est utilisé : le projet a un but pédagogique et permet de comprendre les mécanismes internes d'un RTOS.

Projet réalisé lors d'un stage technicien (ENSIT, 2ème année Génie Électrique).

## Fonctionnalités

- 3 tâches indépendantes (`Task0`, `Task1`, `Task2`), chacune avec sa propre pile statique.
- Ordonnancement **Round-Robin** avec un quantum de **10 ms** (timer SysTick).
- **Changement de contexte** écrit en assembleur ARM dans `SysTick_Handler` (attribut `naked`).
- Synchronisation inter-tâches par **sémaphores** (attente active).
- Pilotes bas niveau par accès direct aux registres (GPIO, UART), sans HAL.
- Sortie de `printf()` redirigée vers l'UART pour observer le fonctionnement.

## Principe de fonctionnement

1. Les tâches sont ajoutées au noyau : leurs piles initiales sont préparées et leurs TCB sont reliés en **liste circulaire**.
2. `osKernelLaunch(10)` configure SysTick pour un quantum de 10 ms.
3. `osSchedulerLaunch()` démarre la première tâche à partir du contexte préparé dans sa pile.
4. Toutes les 10 ms, SysTick déclenche le changement de contexte : sauvegarde de R4-R11, sauvegarde de SP dans `stackPt`, passage au TCB suivant (`currentPt = currentPt->nextPt`), restauration du contexte de la nouvelle tâche.

```
Task0 -> Task1 -> Task2 -> Task0 -> ...   (10 ms chacune, cycle de 30 ms)
```

## Paramètres du noyau

| Paramètre | Valeur |
|-----------|--------|
| Nombre de tâches (`NUM_OF_THREADS`) | 3 |
| Taille de pile par tâche (`STACKSIZE`) | 100 mots de 32 bits (400 octets) |
| Fréquence du processeur (`BUS_FREQ`) | 16 000 000 Hz |
| Quantum | 10 ms (`osKernelLaunch(10)`) |
| Valeur chargée dans SysTick | 159 999 |
| Priorité de SysTick | 15 |
| Algorithme d'ordonnancement | Round-Robin |

## Scénario de démonstration

Deux sémaphores synchronisent `Task1` et `Task2` :

- `semaphore1` initialisé à 1, `semaphore2` initialisé à 0.
- `Task1` : `Wait(semaphore1)` -> `motor_run()` -> `Set(semaphore2)`
- `Task2` : `Wait(semaphore2)` -> `valve_open()` -> `Set(semaphore1)`
- `Task0` : incrémente un compteur de profiling, sans sémaphore.

Sortie attendue sur le terminal série :

```
motor is on ...
valve is on ...
motor is on ...
valve is on ...
```

## Fonctions du noyau

| Fonction | Rôle |
|----------|------|
| `osKernelInit()` | Calcule le nombre de cycles par milliseconde |
| `osKernelAddThreads()` | Relie les TCB, initialise les piles, associe les fonctions de tâche |
| `osKernelStackInit(i)` | Prépare le contexte initial de la pile de la tâche `i` |
| `osKernelLaunch(quanta)` | Configure et active SysTick |
| `osSchedulerLaunch()` | Lance la première tâche |
| `SysTick_Handler()` | Changement de contexte (assembleur) + Round-Robin |
| `osSemaphoreInit()` | Initialise un sémaphore |
| `osSemaphoreSet()` | Incrémente le sémaphore (interruptions désactivées) |
| `osSemaphoreWait()` | Attente active puis décrémentation |

## Matériel

- Carte **STM32F407 Discovery** (STM32F407VG, Cortex-M4)
- Liaison UART vers le PC (convertisseur USB-UART) pour le terminal série
- Programmation et debug via ST-Link intégré

## Outils

- STM32CubeIDE avec le compilateur GCC ARM
- Terminal série (PuTTY, Tera Term, etc.)

## Structure du dépôt

```
.
├── Src/            Code source (main.c, noyau, pilotes)
├── Inc/            En-têtes (.h)
├── docs/           Rapport, schémas, captures
├── .gitignore
├── LICENSE
└── README.md
```

(Adapter selon les fichiers réellement présents.)

## Compilation et exécution

1. Cloner le dépôt :
   ```bash
   git clone https://github.com/TON_PSEUDO/stm32f407-rtos-round-robin.git
   ```
2. Ouvrir STM32CubeIDE, puis **File -> Import -> Existing Projects into Workspace** (ou créer un projet STM32F407 et y copier `Src/` et `Inc/`).
3. Compiler : **Project -> Build Project**.
4. Flasher la carte : **Run -> Debug**.
5. Ouvrir un terminal série sur le port de l'UART pour voir les messages.

## Validation

Tests réalisés sur carte physique, de façon qualitative :

| Test | Élément vérifié | Moyen d'observation |
|------|-----------------|---------------------|
| Round-Robin | Passage entre les trois tâches | Debugger / compteurs `TaskProfiler` |
| Changement de contexte | Sauvegarde et reprise des tâches | Debugger |
| Sémaphores | Alternance `Task1` / `Task2` | Terminal UART |

## Limites

- Nombre de tâches fixé à la compilation (3), piles statiques, pas d'allocation dynamique.
- Pas de priorités : toutes les tâches ont le même quantum.
- Sémaphores à attente active (pas d'états READY / BLOCKED).
- Pas de mutex, files d'attente ni event flags.
- Registres de l'unité flottante (FPU) non sauvegardés.
- Aucune mesure chiffrée (charge CPU, temps de changement de contexte).

## Pistes d'amélioration

- Priorités entre les tâches
- États READY / BLOCKED et listes d'attente pour supprimer l'attente active
- Suspension temporisée d'une tâche (delay / sleep)
- Mutex, files d'attente, event flags
- Mesure du temps de changement de contexte et de la charge CPU avec un timer matériel
- Détection de débordement de pile (motif `0xAAAAAAAA`)
- Changement de contexte dans une exception dédiée (PendSV)

## Références

- STMicroelectronics, RM0090 : Reference manual STM32F407
- STMicroelectronics, PM0214 : STM32 Cortex-M4 programming manual
- Arm, Cortex-M4 Devices Generic User Guide (DUI 0553)
- Joseph Yiu, *The Definitive Guide to ARM Cortex-M3 and Cortex-M4 Processors*

## Auteur

Lina Aounallah, ENSIT, Génie Électrique (2ème année)

## Licence

Ce projet est distribué sous licence MIT. Voir le fichier `LICENSE`.
