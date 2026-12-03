using System;
using Unity.Behavior;
using UnityEngine;
using Unity.Properties;

#if UNITY_EDITOR
[CreateAssetMenu(menuName = "Behavior/Event Channels/AttackCdEvent")]
#endif
[Serializable, GeneratePropertyBag]
[EventChannelDescription(name: "AttackCdEvent", message: "Start [AttackCD] timer", category: "Events", id: "14177fe5e7878a66f0c5f85d42fd4cd8")]
public sealed partial class EC_AttackCdEvent : EventChannel<float> { }

