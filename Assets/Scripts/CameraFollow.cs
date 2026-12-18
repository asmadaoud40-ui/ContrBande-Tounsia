// -----------------------------------------------------------------------------
// CameraFollow.cs  -  Camera qui suit la voiture par derriere
//
// Base sur "SmoothFollow.cs" de healeycodes (Andrew Healey)
// Source  : https://github.com/healeycodes/unity-smooth-camera-follow
// Licence : MIT (https://mit-license.org/) - Copyright (c) healeycodes
//
// Modifie par Lina Aounallah et Asma Daoud pour ContrBande Tounsia :
//  - classe renommee FollowPlayer -> CameraFollow
//  - la camera reste derriere la voiture meme quand elle tourne (player.forward)
//  - la hauteur est relative a la voiture (et plus une hauteur fixe)
//  - la camera regarde DEVANT la voiture
//  - LateUpdate au lieu de FixedUpdate (camera plus fluide)
//  - trouve "PlayCar" tout seul si la case Player est vide
//  - commentaires en francais
// -----------------------------------------------------------------------------
using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform player;                 // la voiture a suivre
    public float moveSmoothTime = 0.2f;      // temps pour rattraper la voiture (petit = rapide)
    public float heightSmoothTime = 0.2f;    // temps pour rattraper la hauteur
    public float rotationSmoothTime = 0.1f;  // vitesse de rotation de la camera (0 a 1)
    public float followBehindDst = 7f;       // distance derriere la voiture
    public float lookThisFarInFront = 3f;    // la camera regarde ce point devant la voiture
    public float height = 3f;                // hauteur au-dessus de la voiture

    Vector3 lastPlayerPos;          // derniere position connue de la voiture
    Vector3 moveCurrentVelocity;    // utilise par SmoothDamp (ne pas toucher)
    float heightCurrentVelocity;    // utilise par SmoothDamp (ne pas toucher)

    // Start : une seule fois au lancement
    void Start()
    {
        // Si on n'a pas glisse la voiture dans la case, on la cherche par son nom
        if (player == null)
            player = GameObject.Find("PlayCar").transform;

        lastPlayerPos = player.position;
    }

    // LateUpdate : a chaque image, APRES le mouvement de la voiture
    void LateUpdate()
    {
        if (player != null)
            lastPlayerPos = player.position;

        /* ### Mouvement ### */

        // Position voulue : derriere la voiture (dans son sens a elle)
        Vector3 behind = lastPlayerPos - player.forward * followBehindDst;

        // On glisse doucement vers cette position (axes X et Z)
        Vector3 moveSmoothed = Vector3.SmoothDamp(transform.position, behind, ref moveCurrentVelocity, moveSmoothTime);

        // On glisse doucement vers la bonne hauteur (axe Y)
        float heightSmoothed = Mathf.SmoothDamp(transform.position.y, lastPlayerPos.y + height, ref heightCurrentVelocity, heightSmoothTime);

        // On applique la nouvelle position
        transform.position = new Vector3(moveSmoothed.x, heightSmoothed, moveSmoothed.z);

        /* ### Rotation ### */

        // Le point a regarder : un peu devant la voiture
        Vector3 toTarget = (lastPlayerPos + player.forward * lookThisFarInFront) - transform.position;
        Quaternion targetRotation = Quaternion.LookRotation(toTarget);

        // On tourne doucement vers ce point
        transform.rotation = Quaternion.Lerp(transform.rotation, targetRotation, rotationSmoothTime);
    }
}