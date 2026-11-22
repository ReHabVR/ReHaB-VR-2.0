using System;
using System.Collections.Generic;
using Fusion;
using UnityEngine;
using UnityEngine.XR;

public class ExperimentPoseBridge : NetworkBehaviour, IPoseBridge
{

    [SerializeField]
    private Transform XRHead;

    [SerializeField] 
    private Transform bridgeHead;

    private PoseData _localPose = new();

    [Networked, HideInInspector]
    public PoseData NetworkPose { get; set; }

    private bool _isReady = false;
    public bool IsReady() => _isReady;

    public override void Spawned()
    {
        if (Object.InputAuthority == Runner.LocalPlayer)
        {
            FusionSessionManager.Instance.SetLocalBridge(this);
            if (HasInputAuthority)
            {
                _localPose = GetPose();
            }
        }

        _isReady = true;
    }

    private void Update()
    {
        if (HasInputAuthority)
        {
            _localPose = GetPose();
        }
    }

    public override void FixedUpdateNetwork()
    {
        if (Object == null || !Object.IsValid || !Runner.IsRunning)
        {
            return;
        }
        
        if (HasStateAuthority)
        {
            if (GetInput(out PoseInput input))
            {
                NetworkPose = input.pose;
            }
        }
    }

    public override void Render()
    {
        if (!_isReady || Object == null || !Object.IsValid)
        {
            return;
        }

        if (HasInputAuthority) // Local player
        {
            ApplyPose(_localPose);
        }
        else // Remote peer
        {
            PoseData renderedPose = NetworkPose;
            ApplyPose(renderedPose);
        }
    }

    private void ApplyPose(PoseData finalPose)
    {
        bridgeHead.SetPositionAndRotation(finalPose.headPos, finalPose.headRot);
    }

    public PoseData GetLocalPose() => _localPose;
    public void SetLocalPose(PoseData pose) { _localPose = pose; }

    private PoseData GetPose() => new() 
    {
        headPos = XRHead.position,
        headRot = XRHead.rotation
    };

    public PlayerRef GetInputAuthority() => Object.InputAuthority;
}
