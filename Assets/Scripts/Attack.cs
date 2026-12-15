using UnityEngine;
using System;

/// <summary>
/// Payload, bucket, or container for attack information, dataObject
/// </summary>
public class Attack
{
    public Unit Attacker;
    public DamageType DamageType;
    public DateTime Timestamp;
    public float DamageValue;
    public float PushbackDistance;


}
