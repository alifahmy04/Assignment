using System;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

namespace ElementalAnomaly.Prototype
{
    // Plays the authored camera shots for the evidence or destruction ending.
    public sealed class PrototypeEndingSequence : MonoBehaviour
    {
        internal const string ScenePath = "Assets/Scenes/FacilityEndingShots.unity";

        [Serializable]
        private sealed class Motion
        {
            // Movement starts at this offset and scale relative to the target's authored final pose.
            public Transform target;
            public Vector3 fromOffset;
            public float fromScale = 1f;
            public float delay;
            public float duration = 1f;
        }

        [Serializable]
        private sealed class Shot
        {
            public GameObject set;
            public Transform startCamera;
            public Transform endCamera;
            public float duration = 4f;
            public float fieldOfView = 55f;
            public Motion[] motion;
        }

        [SerializeField] private Camera shotCamera;
        [SerializeField] private Shot[] destruction;
        [SerializeField] private Shot[] evidence;

        internal IEnumerator Play(bool destroy)
        {
            Shot[] shots = destroy ? destruction : evidence;
            for (int shotIndex = 0; shotIndex < shots.Length; shotIndex++)
            {
                Shot shot = shots[shotIndex];
                shot.set.SetActive(true);
                var endPositions = new Vector3[shot.motion.Length];
                var endScales = new Vector3[shot.motion.Length];
                for (int i = 0; i < shot.motion.Length; i++)
                {
                    endPositions[i] = shot.motion[i].target.localPosition;
                    endScales[i] = shot.motion[i].target.localScale;
                }

                shotCamera.fieldOfView = shot.fieldOfView;
                // Drive framing and effects by unscaled time so the montage can advance independently of gameplay.
                for (float elapsed = 0f; elapsed < shot.duration; elapsed += Time.unscaledDeltaTime)
                {
                    float framing = Mathf.SmoothStep(0f, 1f, elapsed / shot.duration);
                    shotCamera.transform.SetPositionAndRotation(
                        Vector3.Lerp(shot.startCamera.position, shot.endCamera.position, framing),
                        Quaternion.Slerp(shot.startCamera.rotation, shot.endCamera.rotation, framing));
                    for (int i = 0; i < shot.motion.Length; i++)
                    {
                        var movement = shot.motion[i];
                        float progress = Mathf.SmoothStep(0f, 1f, (elapsed - movement.delay) / movement.duration);
                        movement.target.localPosition = endPositions[i] + movement.fromOffset * (1f - progress);
                        movement.target.localScale = endScales[i] * Mathf.Lerp(movement.fromScale, 1f, progress);
                    }
                    shotCamera.enabled = true;
                    yield return null;
                    if (Keyboard.current?.spaceKey.wasPressedThisFrame == true) yield break;
                }

                // Leave the final frame visible behind the completion screen's fade.
                if (shotIndex < shots.Length - 1)
                    shot.set.SetActive(false);
            }
        }
    }
}
