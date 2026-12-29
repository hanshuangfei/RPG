using UnityEngine;

// Assign model bones or empty socket transforms here. No name lookup at runtime.
public sealed class CombatRig : MonoBehaviour
{
    public bool monster;
    public Transform torso,mainArm,leftHip,rightHip;
    public Transform helmet,shieldArm,elbow,grip,cape,leftKnee,rightKnee,leftBoot,rightBoot;
    public Transform secondClaw,warningRing;
    public TrailRenderer swordTrail;
    public bool Complete(bool boss)=>monster==boss && torso && mainArm && leftHip && rightHip &&
        (boss ? secondClaw && warningRing : helmet && shieldArm && elbow && grip && cape &&
         leftKnee && rightKnee && leftBoot && rightBoot && swordTrail);
}
