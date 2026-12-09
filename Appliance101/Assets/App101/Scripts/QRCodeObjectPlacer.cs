using Meta.XR.MRUtilityKit;
using System.Linq;
using UnityEngine;

public class QRCodeObjectPlacer : MonoBehaviour
{
    public void OnTrackableAdded(MRUKTrackable trackable)
    {
        if (trackable.TrackableType != OVRAnchor.TrackableType.QRCode)
            return;

        this.transform.SetParent(trackable.transform, false);
        this.transform.localPosition = Vector3.zero;
        this.transform.localRotation = Quaternion.identity;

        var renderer = GetComponent<Renderer>();
        var payload = trackable.MarkerPayloadString.Split(":").Select(s => float.Parse(s.Trim())).ToArray();
        renderer.material.color = new Color(payload[0], payload[1], payload[2]);


        //GameObject spawned = Instantiate(objectPrefab);
        //spawned.transform.SetParent(trackable.transform, false);
        //spawned.transform.localPosition = Vector3.zero;
        //spawned.transform.localRotation = Quaternion.identity;
    }
}
