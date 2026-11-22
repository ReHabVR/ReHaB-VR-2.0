using System.Collections;
using System.Collections.Generic;
using Fusion;
using UnityEngine;

public interface IPoseBridge
{
    public bool IsReady();
    public PoseData GetLocalPose();
    public PlayerRef GetInputAuthority();
}