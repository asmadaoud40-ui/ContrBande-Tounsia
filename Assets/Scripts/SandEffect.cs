// -----------------------------------------------------------------------------
// SandEffect.cs  -  Le sable gicle sur les cotes des roues quand elles glissent
//
// Base sur "TireMarkCreate.cs" de Randomation Vehicle Physics (JustInvoke)
// Source  : https://github.com/JustInvoke/Randomation-Vehicle-Physics
//           (Assets/Scripts/Effects/TireMarkCreate.cs)
// Licence : MIT - Copyright (c) 2021 Justin Couch
//
// Modifie par Lina Aounallah et Asma Daoud pour ContrBande Tounsia :
//  - on garde SEULEMENT la partie "particules" (debrisParticles) de l'original
//  - les traces de pneus, les etincelles et les types de sol sont enleves
//  - la roue "Wheel" de RVP est remplacee par le WheelCollider d'Unity
//    (le glissement vient de WheelCollider.GetGroundHit)
//  - le sable part du point de contact entre la roue et le sol
//  - commentaires en francais
//
// A placer sur chaque roue (WC_RL, WC_RR...) qui a un Particle System enfant.
// -----------------------------------------------------------------------------
using UnityEngine;

public class SandEffect : MonoBehaviour
{
    [Tooltip("De combien la roue doit glisser avant que le sable gicle")]
    public float slipThreshold = 0.3f;

    WheelCollider wheel;          // la roue physique
    ParticleSystem sand;          // l'effet de sable (enfant de la roue)
    float initialEmissionRate;    // quantite de sable reglee dans le Particle System

    // Start : une seule fois au lancement
    void Start()
    {
        wheel = GetComponent<WheelCollider>();
        sand = GetComponentInChildren<ParticleSystem>();

        // Comme dans l'original : on retient la quantite de particules de depart
        initialEmissionRate = sand.emission.rateOverTime.constantMax;
    }

    // Update : a chaque image
    void Update()
    {
        ParticleSystem.EmissionModule em = sand.emission;
        WheelHit hit;

        // La roue touche-t-elle le sol ?
        if (wheel.GetGroundHit(out hit))
        {
            // Le sable part du point ou la roue touche le sol
            sand.transform.position = hit.point;

            // Glissement = le plus grand entre glissement de cote et glissement avant
            float slip = Mathf.Max(Mathf.Abs(hit.sidewaysSlip), Mathf.Abs(hit.forwardSlip));

            // Formule de l'original : plus la roue glisse, plus il y a de sable
            em.rateOverTime = initialEmissionRate * Mathf.Clamp01(slip - slipThreshold);
        }
        else
        {
            // Roue en l'air : pas de sable
            em.rateOverTime = 0f;
        }
    }
}