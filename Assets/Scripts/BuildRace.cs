using UnityEngine;
using System.Collections.Generic;
using System.Linq;


#if UNITY_EDITOR
using UnityEditor;
#endif
public class BuildRace : MonoBehaviour
{
    [SerializeField] private List<Track> trackPieces;
    [SerializeField] private bool turnLeft;
    public Vector3 currentPos;
    [SerializeField] private Corners corners;
    public Vector3 curentRot;

    [ContextMenu("Spawn Track Peice")]
    public void GenerateTrackPiece()
    {
        if (trackPieces[0].trackPrefab == null)
        {
            Debug.LogWarning("Assign a prefab before spawning!", this);
            return;
        }

#if UNITY_EDITOR
        Quaternion currentQuat = Quaternion.Euler(curentRot);
        Vector3 rawCenter = Vector3.zero;
        Vector3 rawEnd = Vector3.zero;
        float rotDeltaY = 0f;
        float spawnRotOffsetY = 0f;

        Track piece = trackPieces[0];

        if (piece is TrackStraight straight)
        {
            rawCenter = new Vector3(straight.lenght / 2f, 0f, straight.startOffset);
            rawEnd = straight.endPosition != Vector3.zero
               ? new Vector3(straight.endPosition.x, 0f, straight.endPosition.z)
               : new Vector3(straight.lenght, 0f, 0f);
        }
        else if(piece is TrackCorner corner)
        {
            corners.cornerPoints = corners.cornerPoints.Append(currentPos).ToArray();

            float sideSign = turnLeft ? -1f : 1f;
            spawnRotOffsetY = turnLeft ? -270f : 0f;

            rawCenter = new Vector3(corner.lenght.x / 2f, 0f, (corner.lenght.z / 2f + corner.startOffset) * sideSign);

            rawEnd = new Vector3(corner.endPosition.x, 0f, corner.endPosition.z * sideSign);

            rotDeltaY = turnLeft ? -90f : 90f;
        }

        Vector3 spawnPos = currentPos + (currentQuat * rawCenter);

        if (!Application.isPlaying)
        {
            GameObject spawnedObject = (GameObject)PrefabUtility.InstantiatePrefab(piece.trackPrefab, this.transform);

            Quaternion spawnQuat = currentQuat * Quaternion.Euler(0f, spawnRotOffsetY, 0f);
            spawnedObject.transform.SetPositionAndRotation(spawnPos, spawnQuat);

            Undo.RegisterCreatedObjectUndo(spawnedObject, "Spawn Track Piece");
            Selection.activeGameObject = spawnedObject;

            currentPos += currentQuat * rawEnd;
            curentRot.y = Mathf.Repeat(curentRot.y + rotDeltaY, 360f);
        }

#endif
    }
}
