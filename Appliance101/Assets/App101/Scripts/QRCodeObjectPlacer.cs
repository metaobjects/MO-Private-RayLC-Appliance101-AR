using Meta.XR.MRUtilityKit;
using NUnit.Framework;
using System.Linq;
using System.Reflection.Metadata.Ecma335;
using System.Text.RegularExpressions;
using UnityEngine;

public class QRCodeObjectPlacer : MonoBehaviour
{
    public string TestQrCode = "http://test.com/#appliance;name=coffee_maker;pos=0,0,0;rot=0,0,0;spr=0,0,0";

    public bool UseTestQrCode;

    private CharacterController[] CharacterControllers;

    private Regex ParseQr = new Regex(@"#appliance;(.*)");
    private Regex ParseParams = new Regex(@"([a-z]+)=([^;]+)");

    void Start()
    {
        UseTestQrCode = false;
        CharacterControllers = FindObjectsByType<CharacterController>();
    }

#if UNITY_EDITOR

    void Update()
    {
        if (UseTestQrCode)
        {
            UseTestQrCode = false;
            TrackQrCode(this.transform, TestQrCode);
        }
    }

#endif

    public void OnTrackableAdded(MRUKTrackable trackable)
    {
        if (trackable.TrackableType != OVRAnchor.TrackableType.QRCode)
            return;

        //this.transform.SetParent(trackable.transform, false);
        //this.transform.localPosition = Vector3.zero;
        //this.transform.localRotation = Quaternion.identity;

        //var renderer = GetComponent<Renderer>();
        //var payload = trackable.MarkerPayloadString.Split(":").Select(s => float.Parse(s.Trim())).ToArray();
        //renderer.material.color = new Color(payload[0], payload[1], payload[2]);

        TrackQrCode(trackable.transform, trackable.MarkerPayloadString);
    }

    private void TrackQrCode(Transform qrPosition, string qrContent)
    {
        var applianceQr = ParseQr.Match(qrContent);
        if (!applianceQr.Success) return;

        var name = string.Empty;
        var pos = Vector3.zero;
        var rot = Vector3.zero;
        var spr = Vector3.zero;

        var parts = ParseParams.Matches(applianceQr.Value);
        foreach (Match part in parts)
        {
            var paramName = part.Groups[1].Value;
            var paramValue = part.Groups[2].Value;
            switch (paramName)
            {
                case "name":
                    name = paramValue;
                    break;
                case "pos":
                    pos = ParseVector3(paramValue);
                    break;
                case "rot":
                    rot = ParseVector3(paramValue);
                    break;
                case "spr":
                    spr = ParseVector3(paramValue);
                    break;
            }
        }

        if (string.IsNullOrWhiteSpace(name)) return;

        foreach (var character in CharacterControllers)
        {
            if (character.CharacterID == name)
            {
                character.QrCode(qrPosition, pos, rot, spr); 
                break;
            }
        }
    }

    private Vector3 ParseVector3(string input)
    {
        try
        {
            var parts = input.Split(',').Select(x => float.Parse(x)).ToArray();
            return new Vector3(parts[0], parts[1], parts[2]);
        }
        catch
        {
        }
        return Vector3.zero;
    }
}
