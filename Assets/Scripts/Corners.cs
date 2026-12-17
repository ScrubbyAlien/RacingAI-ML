using System;
using System.Linq;
using UnityEngine;

public class Corners : MonoBehaviour
{
    public Vector3[] cornerPoints;
    public float cornerCheckRadius;

    public bool PositionInCornerRadius(Vector3 position, int cornerIndex) {
        if (cornerIndex >= cornerPoints.Length) return false;
        return Vector3.SqrMagnitude(position - cornerPoints[cornerIndex]) <= cornerCheckRadius * cornerCheckRadius;
    }

    public void OnDrawGizmosSelected() {
        if (cornerPoints.Length > 1) {
            Gizmos.DrawLineStrip(cornerPoints, true);
        }

        foreach (Vector3 cornerPoint in cornerPoints) {
            Gizmos.DrawWireSphere(cornerPoint, cornerCheckRadius);
        }
    }

    public int GetOffsetIndex(int index, int offset) {
        int newIndex = index + offset;
        return newIndex < 0 ? cornerPoints.Length + newIndex : newIndex % cornerPoints.Length;
    }

}
