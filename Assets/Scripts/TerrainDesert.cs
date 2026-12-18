// -----------------------------------------------------------------------------
// TerrainDesert.cs  -  Genere le desert, les dunes, les montagnes et les palmiers
//
// Base sur "TerrainGenerator.cs" de Simple Procedural Terrain (Scrawk / Justin)
// Source  : https://github.com/Scrawk/Simple-Procedural-Terrain
//           (Assets/SimpleProceduralTerrain/TerrainGenerator.cs)
// Licence : MIT - Copyright (c) 2017 Justin
//
// Repris de l'original :
//  - FillHeights      -> hauteurs calculees avec du bruit fractal (Perlin)
//  - FillAlphaMap     -> texture choisie selon la pente (GetSteepness)
//  - FillTreeInstances-> arbres places sur les zones peu pentues
//
// Modifie par Lina Aounallah et Asma Daoud pour ContrBande Tounsia :
//  - travaille sur le Terrain deja dans la scene (au lieu d'en creer plusieurs)
//  - se lance dans l'editeur (clic droit -> "Generer le desert"), pas au Play
//  - bruit fractal ecrit avec Mathf.PerlinNoise (la librairie de bruit de
//    l'original n'est pas necessaire)
//  - AJOUT : montagnes sur les bords de la carte
//  - AJOUT : zone plate au centre (le quartier) et route plate vers l'avant
//  - SplatPrototype (supprime dans Unity 6) remplace par TerrainLayer
//  - un seul type d'arbre (palmier), pas d'herbe
//  - commentaires en francais
// -----------------------------------------------------------------------------
using UnityEngine;

[RequireComponent(typeof(Terrain))]
public class TerrainDesert : MonoBehaviour
{
    [Header("Textures")]
    public TerrainLayer sable;               // sur le sol plat
    public TerrainLayer roche;               // sur les pentes (montagnes)

    [Header("Dunes")]
    public int seed = 0;                     // change ce nombre pour un autre desert
    public float frequenceDunes = 0.01f;     // petit = dunes larges
    public float hauteurDunes = 0.03f;       // 0.03 x 100 m = dunes de 3 m

    [Header("Montagnes")]
    public float frequenceMontagnes = 0.02f;
    public float hauteurMontagnes = 0.8f;    // 0.8 x 100 m = montagnes de 80 m
    public float debutMontagnes = 0.3f;      // 0 = centre, 0.5 = bord de la carte

    [Header("Zones plates")]
    public float rayonQuartier = 40f;        // zone plate autour du depart (en metres)
    public float largeurRoute = 12f;         // route plate vers l'avant (en metres)

    [Header("Palmiers (optionnel)")]
    public GameObject palmier;               // modele de palmier (Kenney Nature Kit)
    public int espacementPalmiers = 30;      // distance entre deux palmiers (en metres)

    // Clic droit sur le composant -> "Generer le desert"
    [ContextMenu("Generer le desert")]
    public void Generer()
    {
        Terrain terrain = GetComponent<Terrain>();
        TerrainData data = terrain.terrainData;

        RemplirHauteurs(data);
        PeindreTextures(data);
        PlanterPalmiers(terrain);

        Debug.Log("Desert genere !");
    }

    // ---------- 1. Les hauteurs (repris de FillHeights) ----------
    void RemplirHauteurs(TerrainData data)
    {
        int res = data.heightmapResolution;
        float[,] htmap = new float[res, res];

        for (int x = 0; x < res; x++)
        {
            for (int z = 0; z < res; z++)
            {
                // Position de ce point : entre 0 et 1, puis en metres dans le monde
                float nx = (float)x / (res - 1);
                float nz = (float)z / (res - 1);
                float mondeX = transform.position.x + nx * data.size.x;
                float mondeZ = transform.position.z + nz * data.size.z;

                // Dunes : bruit fractal partout
                float h = BruitFractal(mondeX, mondeZ, frequenceDunes) * hauteurDunes;

                // Montagnes : de plus en plus hautes vers les bords
                float distanceBord = Mathf.Max(Mathf.Abs(nx - 0.5f), Mathf.Abs(nz - 0.5f));
                float m = Mathf.InverseLerp(debutMontagnes, 0.5f, distanceBord);
                h += m * m * hauteurMontagnes * BruitFractal(mondeX + 1000f, mondeZ + 1000f, frequenceMontagnes);

                // Zones plates : 0 = plat, 1 = normal
                float plat = Mathf.InverseLerp(rayonQuartier, rayonQuartier + 20f, new Vector2(mondeX, mondeZ).magnitude);
                if (mondeZ > 0f)   // la route part vers l'avant (+Z)
                    plat = Mathf.Min(plat, Mathf.InverseLerp(largeurRoute * 0.5f, largeurRoute * 0.5f + 10f, Mathf.Abs(mondeX)));

                htmap[z, x] = h * plat;   // attention : Unity range les hauteurs en [z, x]
            }
        }

        data.SetHeights(0, 0, htmap);
    }

    // Bruit fractal : plusieurs couches de Perlin, de plus en plus fines
    float BruitFractal(float x, float z, float frequence)
    {
        float total = 0f, amplitude = 1f, maxi = 0f;
        for (int i = 0; i < 4; i++)
        {
            total += Mathf.PerlinNoise(x * frequence + seed * 100f, z * frequence + seed * 100f) * amplitude;
            maxi += amplitude;
            amplitude *= 0.5f;    // chaque couche compte 2 fois moins
            frequence *= 2f;      // et est 2 fois plus fine
        }
        return total / maxi;      // resultat entre 0 et 1
    }

    // ---------- 2. Les textures (repris de FillAlphaMap) ----------
    void PeindreTextures(TerrainData data)
    {
        if (sable == null || roche == null) return;   // pas de textures : on ne peint pas

        data.terrainLayers = new TerrainLayer[] { sable, roche };
        int res = data.alphamapResolution;
        float[,,] map = new float[res, res, 2];

        for (int x = 0; x < res; x++)
        {
            for (int z = 0; z < res; z++)
            {
                // Pente en degres (0 = plat, 90 = vertical)
                float angle = data.GetSteepness((float)x / (res - 1), (float)z / (res - 1));

                // Plus c'est pentu, plus il y a de roche
                float r = Mathf.Clamp01((angle - 10f) / 20f);
                map[z, x, 0] = 1f - r;   // sable
                map[z, x, 1] = r;        // roche
            }
        }

        data.SetAlphamaps(0, 0, map);
    }

    // ---------- 3. Les palmiers (repris de FillTreeInstances) ----------
    void PlanterPalmiers(Terrain terrain)
    {
        if (palmier == null) return;   // pas de palmier choisi : on passe

        TerrainData data = terrain.terrainData;
        TreePrototype proto = new TreePrototype();
        proto.prefab = palmier;
        data.treePrototypes = new TreePrototype[] { proto };
        data.treeInstances = new TreeInstance[0];   // on enleve les anciens palmiers

        Random.InitState(seed);

        for (float x = 0; x < data.size.x; x += espacementPalmiers)
        {
            for (float z = 0; z < data.size.z; z += espacementPalmiers)
            {
                // Position un peu au hasard, entre 0 et 1
                float nx = (x + Random.value * espacementPalmiers) / data.size.x;
                float nz = (z + Random.value * espacementPalmiers) / data.size.z;
                if (nx > 1f || nz > 1f) continue;

                float mondeX = transform.position.x + nx * data.size.x;
                float mondeZ = transform.position.z + nz * data.size.z;

                // Pas sur la route
                if (mondeZ > 0f && Mathf.Abs(mondeX) < largeurRoute) continue;

                // Pas sur les pentes, et pas dans les montagnes (comme l'original)
                if (data.GetSteepness(nx, nz) > 15f) continue;
                if (data.GetInterpolatedHeight(nx, nz) > data.size.y * 0.1f) continue;

                // Un palmier sur deux environ, selon le bruit
                if (Mathf.PerlinNoise(mondeX * 0.02f, mondeZ * 0.02f) < 0.5f) continue;

                TreeInstance arbre = new TreeInstance();
                arbre.position = new Vector3(nx, data.GetInterpolatedHeight(nx, nz) / data.size.y, nz);
                arbre.prototypeIndex = 0;
                arbre.widthScale = arbre.heightScale = Random.Range(0.8f, 1.3f);
                arbre.rotation = Random.Range(0f, Mathf.PI * 2f);
                arbre.color = Color.white;
                arbre.lightmapColor = Color.white;
                terrain.AddTreeInstance(arbre);
            }
        }
    }
}