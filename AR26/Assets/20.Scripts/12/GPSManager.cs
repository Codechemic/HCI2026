using System.Collections;
using UnityEngine;
using TMPro;
using UnityEngine.Android;

public class GPSManager : MonoBehaviour
{
    public double targetlatitude = 34.9696;
    public double targetlongitude = 127.47551;
    public float minDistance = 10;
    public gameObject carPrefab;
    public TextMeshProUGUI latitusetext;
    public TextMeshProUGUI longitusetext;
    public float maxWaitTime = 10f;

    void Start()
    {
        StartCoroutine(GPS_On());
    }

    public IEnumerator GPS_On()
    {
        if (!Permission.HasUserAuthorizedPermission(Permission.FineLocation))
        {
            Permission.RequestUserPermission(Permission.FineLocation);

            while (!Permission.HasUserAuthorizedPermission(Permission.FineLocation))
            {
                yield return null;
            }
        }

        Input.location.Start();

        float Waittime = 0f;

        while (Input.location.status == LocationServiceStatus.Initializing && Waittime < maxWaitTime)
        {
            yield return new WaitForSeconds(1);
            Waittime += 1;
        }

        if (Input.location.status == LocationServiceStatus.Failed)
        {
            latitusetext.text = "GPS unable";
            longitusetext.text = "GPS unable";
        }
        else if (Waittime >= maxWaitTime)
        {
            latitusetext.text = "waiting time expired";
            longitusetext.text = "waiting time expired";
        }
        else
        {
            float latitude = Input.location.lastData.latitude;
            float longitude = Input.location.lastData.longitude;

            latitusetext.text = "latitude : " + latitude.ToString("F6");
            longitusetext.text = "longitude : " + longitude.ToString("F6");
        }

        yield break;
    }

    void Update()
    {

    }
}