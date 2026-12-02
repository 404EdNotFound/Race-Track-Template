using UnityEngine;
using TMPro;
using System.Collections.Generic;

public class KeyboardToggle : MonoBehaviour
{
    // Prefabs defined
    [Header("Prefabs!")]

    public GameObject pitPrefab;
    public TextMeshPro textPrefab;

    // Text shown onto here
    [Header("UI Texts")]

    public TextMeshProUGUI Pit_cooldownTimer;
    public TextMeshProUGUI Waypoint_cooldownTimer;

    TextMeshPro temp; // Used for spawning temporary text for the Respawn Point!
    Vector3 tempSet = new Vector3(0, 0.6f, 0); //Offset for the Respawn Point

    public TextMeshProUGUI pit_counter_text;
    public TextMeshProUGUI waypoint_counter_text;

    [Header("Cooldown Timer!")]

    [SerializeField] private float coolDownValue; // Used to set the cooldown value for both the pits and the waypoints (currently static)

    private Vector3 spawnPosition;
    private Quaternion spawnRotation;

    // Cooldown Values defined for the Pitstop and the Waypoint!
    private float PitCoolDown = 0f;
    private float WayPointCoolDown = 0f;

    // Counters to keep track of how many Pit Stops and Waypoints have been assigned!
    private int pitStopCounter = 0;
    private int wayPointCounter = 0;

    // Lists for Waypoints and the text shown (also useful for keeping track of Waypoints and their distance values)
    List<Vector3> waypoints = new List<Vector3>();
    List<TextMeshPro> waypoints_ui = new List<TextMeshPro>();

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // Instantiates a reset point in case the user needs to restart wherever possible
        temp = Instantiate(textPrefab, spawnPosition + tempSet, spawnRotation);
        temp.text = "Spawn Position: " + spawnPosition.ToString();
    }

    // Update is called once per frame
    void Update()
    {
        CoolDown();
        CalculateWaypointDistance();
    }

    // Used to calculate the distance between the Game Object attached to the script and the position of the Spawned Waypoint!
    private void CalculateWaypointDistance()
    {
        if (waypoints == null || waypoints.Count == 0) { return; }

        for (int i = 0; i < waypoints.Count; i++) 
        {
            float distance = Mathf.Round(Vector3.Distance(gameObject.transform.position, waypoints[i]) * 10f) / 10f;
            waypoints_ui[i].text = "Waypoint " + (i + 1).ToString() + ": " + distance.ToString();
        }
    }

    // Used to set a Cooldown Timer for Spawning Pits and Waypoints to prevent infinite spawning of both!
    private void CoolDown()
    {
        //float tempCountDown = coolDownValue;

        //if (PitCoolDown != 0 || WayPointCoolDown != 0) {
        //    tempCountDown = Mathf.MoveTowards(coolDownValue, 0f, Time.deltaTime);
        //    cooldownTimer.text = Mathf.Round(tempCountDown).ToString();
        //}

        if (PitCoolDown != 0) { 
            PitCoolDown = Mathf.MoveTowards(PitCoolDown, 0f, Time.deltaTime);
            Pit_cooldownTimer.text = "Pit Cooldown: " + "" + Mathf.Round(PitCoolDown).ToString();
        }

        if (WayPointCoolDown != 0)
        {
            WayPointCoolDown = Mathf.MoveTowards(WayPointCoolDown, 0f, Time.deltaTime);
            Waypoint_cooldownTimer.text = "Waypoint Cooldown: " + "" + Mathf.Round(WayPointCoolDown).ToString();
        }

        if (Pit_cooldownTimer.text == 0.ToString()) { Pit_cooldownTimer.text = ""; }
        if (Waypoint_cooldownTimer.text == 0.ToString()) { Waypoint_cooldownTimer.text = ""; }

            return;
    }

    // Used to spawn a pitstop relative to the transformation of the car
    public void spawnPitStop(Vector3 position, Quaternion rotation)
    {
        if (PitCoolDown == 0)
        {
            Quaternion offset = Quaternion.Euler(0f, 90f, 0f);
            Quaternion finalRotation = rotation * offset;
            GameObject temp = Instantiate(pitPrefab, position, finalRotation);
            PitCoolDown = coolDownValue;
            pitStopCounter++;

            pit_counter_text.text = "Pits: " + pitStopCounter.ToString();
        }

        else return;
    }

    // Used to set a marker point for the user the respawn
    public void assignResetPoint(GameObject gameObject) {
        spawnPosition = gameObject.transform.position;
        spawnRotation = gameObject.transform.rotation;

        temp.transform.SetPositionAndRotation(spawnPosition + tempSet, spawnRotation);
        temp.text = "Spawn Position: " + spawnPosition.ToString();
    }

    // Used to assign a waypoint
    public void assignWayPoint(GameObject gameObject)
    {
        if (WayPointCoolDown == 0)
        {
            spawnPosition = gameObject.transform.position;
            spawnRotation = gameObject.transform.rotation;

            TextMeshPro wayPointTemp = Instantiate(textPrefab, spawnPosition + tempSet, spawnRotation);

            waypoints.Add(wayPointTemp.transform.position - tempSet);
            waypoints_ui.Add(wayPointTemp);

            WayPointCoolDown = coolDownValue;
            wayPointCounter++;

            waypoint_counter_text.text = "Waypoints: " + wayPointCounter.ToString();
        }

        else return;

    }

    // Respawns the car at the assigned position and rotation
    public void respawnPoint() 
    {
        gameObject.transform.SetPositionAndRotation(temp.transform.position - tempSet, temp.transform.rotation);
    }
}