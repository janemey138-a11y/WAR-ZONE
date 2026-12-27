using System.Collections;
using UnityEngine;

public class DoorInteractable : MonoBehaviour
{
    public Transform hinge;
    public float openAngle = 100f;
    public float animationTime = 0.45f;
    public bool startsOpen;
    bool isOpen;
    Coroutine animationRoutine;

    void Awake()
    {
        if (!hinge) hinge = transform;
        isOpen = startsOpen;
        hinge.localRotation = Quaternion.Euler(0, isOpen ? openAngle : 0, 0);
    }

    public void Toggle() { SetOpen(!isOpen); }
    public void Open() { SetOpen(true); }
    public void Close() { SetOpen(false); }

    void SetOpen(bool value)
    {
        isOpen = value;
        if (animationRoutine != null) StopCoroutine(animationRoutine);
        animationRoutine = StartCoroutine(AnimateDoor(value ? openAngle : 0));
    }

    IEnumerator AnimateDoor(float targetAngle)
    {
        Quaternion start = hinge.localRotation;
        Quaternion end = Quaternion.Euler(0, targetAngle, 0);
        float t = 0;
        while (t < 1)
        {
            t += Time.deltaTime / Mathf.Max(0.05f, animationTime);
            hinge.localRotation = Quaternion.Slerp(start, end, Mathf.SmoothStep(0, 1, t));
            yield return null;
        }
        hinge.localRotation = end;
        animationRoutine = null;
    }
}
