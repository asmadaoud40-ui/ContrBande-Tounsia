using UnityEngine;
using UnityEngine.InputSystem;

public class CarController : MonoBehaviour
{
    public float vitesse = 1500f;
    public float virage = 30f;

    WheelCollider avantG, avantD, arriereG, arriereD;

    // Met le script tout seul sur PlayCar
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Demarrer()
    {
        GameObject voiture = GameObject.Find("PlayCar");
        if (voiture != null && voiture.GetComponent<CarController>() == null)
            voiture.AddComponent<CarController>();
    }

    void Start()
    {
        // Trouve les roues toutes seules
        foreach (WheelCollider roue in GetComponentsInChildren<WheelCollider>())
        {
            if (roue.name == "WC_FL") avantG = roue;
            if (roue.name == "WC_FR") avantD = roue;
            if (roue.name == "WC_RL") arriereG = roue;
            if (roue.name == "WC_RR") arriereD = roue;
        }

        // Remet les 4 roues bien droites et à la même hauteur
        Placer(avantG,   -0.7f, 2.028f);
        Placer(avantD,    0.7f, 2.028f);
        Placer(arriereG, -0.7f, -1.119f);
        Placer(arriereD,  0.7f, -1.119f);
    }

    void Placer(WheelCollider roue, float x, float z)
    {
        roue.transform.localPosition = new Vector3(x, 0.355f, z);
        roue.transform.localRotation = Quaternion.identity;
    }

    void FixedUpdate()
    {
        var k = Keyboard.current;

        float avance = 0f;
        if (k.upArrowKey.isPressed) avance = 1f;
        if (k.downArrowKey.isPressed) avance = -1f;

        float tourne = 0f;
        if (k.rightArrowKey.isPressed) tourne = 1f;
        if (k.leftArrowKey.isPressed) tourne = -1f;

        // Frein : Espace = frein fort, aucune flèche = ralentit tout seul
        float frein = 0f;
        if (k.spaceKey.isPressed) frein = 5000f;
        else if (avance == 0f) frein = 300f;

        arriereG.motorTorque = avance * vitesse;
        arriereD.motorTorque = avance * vitesse;
        avantG.steerAngle = tourne * virage;
        avantD.steerAngle = tourne * virage;

        avantG.brakeTorque = frein;
        avantD.brakeTorque = frein;
        arriereG.brakeTorque = frein;
        arriereD.brakeTorque = frein;
    }
}