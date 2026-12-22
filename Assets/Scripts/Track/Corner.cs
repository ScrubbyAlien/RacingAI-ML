using UnityEngine;

[CreateAssetMenu(fileName = "Corner", menuName = "Track/Corner")]
public class TrackCorner : Track
{
    public float startOffset; 
    public Vector3 endPosition;
    public Vector3 endDirection;
    public Vector3 lenght;
}
