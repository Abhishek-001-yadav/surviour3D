using UnityEngine;

/// <summary>
/// Caches references to the active Player and core components so spawned
/// enemies and pickups do not call GameObject.FindGameObjectWithTag repeatedly.
/// </summary>
public class PlayerRegistry : MonoBehaviour
{
    public static Transform PlayerTransform { get; private set; }
    public static ExperienceCollector ExperienceCollector { get; private set; }
    public static Health PlayerHealth { get; private set; }
    public static PlayerStats PlayerStats { get; private set; }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStaticState()
    {
        PlayerTransform = null;
        ExperienceCollector = null;
        PlayerHealth = null;
        PlayerStats = null;
    }

    private void Awake()
    {
        Register(gameObject);
    }

    private void OnDestroy()
    {
        if (PlayerTransform == transform)
        {
            ResetStaticState();
        }
    }

    public static Transform GetPlayerTransform()
    {
        EnsureRegistered();
        return PlayerTransform;
    }

    public static ExperienceCollector GetExperienceCollector()
    {
        EnsureRegistered();
        return ExperienceCollector;
    }

    private static void EnsureRegistered()
    {
        if (PlayerTransform != null)
            return;

        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null)
        {
            Register(playerObj);
        }
    }

    private static void Register(GameObject playerObj)
    {
        if (playerObj == null)
            return;

        PlayerTransform = playerObj.transform;
        ExperienceCollector = playerObj.GetComponent<ExperienceCollector>();
        PlayerHealth = playerObj.GetComponent<Health>();
        PlayerStats = playerObj.GetComponent<PlayerStats>();
    }
}
