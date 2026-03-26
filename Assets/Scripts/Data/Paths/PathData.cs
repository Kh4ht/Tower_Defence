using System;
using System.Collections.Generic;
using KH;
using UnityEngine;

[Serializable]
public class PathData
{
    #region FIELDS █████████████████████████████████████████████████████████████████████████████████████████████
    private List<Vector2> _middleSide = new(), _rightSide = new(), _leftSide = new();
    private readonly List<Vector2> _originalMiddleSide = new();
    private readonly List<Vector2> _originalRightSide = new();
    private readonly List<Vector2> _originalLeftSide = new();

    public float OffsetDistance =>_offsetDistance;
    public int Length => _middleSide.Count;
    public bool IsEmpty => Length == 0;
    public List<Vector2> MiddleSide => _middleSide;
    public List<Vector2> RightSide => _rightSide;
    public List<Vector2> LeftSide => _leftSide;
    public List<GameStructs.NewTransformData> SourcePath => _sourcePath;

    #region SERIALIZABLE FIELDS █ █ █
    [HideInInspector] public string pathName = "Path ###";

    [HideInInspector] public GameObject pathLabel;

    [SerializeField] private bool _showPathGizmos = true;

    [Range(0.2f, 0.5f), Tooltip("Distance Between Each Side"), SerializeField]
    private float _offsetDistance = 0.2f;

    [Range(0.1f, 10f), Tooltip("Distance Between Each Point"), SerializeField]
    private float distanceBetweenIntermediatePoints = 1f; // Max allowed distance between points before adding intermediate points
    [Space, Space, SerializeField] private List<GameStructs.NewTransformData> _sourcePath = new();

    #endregion
    #endregion
    #region PRIVATE METHODS ████████████████████████████████████████████████████████████████████████████████████



    #endregion
    #region PUBLIC METHODS █████████████████████████████████████████████████████████████████████████████████████

    public void SetPathName(string name)
    {
        pathName = name;
    }

    public void ShowPathGizmos(bool show)
    {
        _showPathGizmos = show;
    }

    public void DrawPathGizmos(List<Vector2> side, Color color, float sphereSize = 0.03f)
    {
        if (side == null || side.Count == 0 || _showPathGizmos == false)
            return;

        Gizmos.color = color;

        for (int i = 0; i < side.Count; i++)
        {
            if (side[i] != null)
            {
                Gizmos.DrawSphere(side[i], sphereSize);
                if (i < side.Count - 1 && side[i + 1] != null)
                    Gizmos.DrawLine(side[i], side[i + 1]);
            }
        }
    }

    public void InsertIntermediatePoints()
    {
        _middleSide = _originalMiddleSide.KHInsertIntermediatePointsForPath(distanceBetweenIntermediatePoints);
        _rightSide = _originalRightSide.KHInsertIntermediatePointsForPath(distanceBetweenIntermediatePoints);
        _leftSide = _originalLeftSide.KHInsertIntermediatePointsForPath(distanceBetweenIntermediatePoints);
    }

    public void GenerateSidePaths()
    {
        // Clear old data
        _originalMiddleSide.Clear();
        _originalLeftSide.Clear();
        _originalRightSide.Clear();

        MiddleSide.Clear();
        LeftSide.Clear();
        RightSide.Clear();

        foreach (GameStructs.NewTransformData point in SourcePath)
        {
            // Get the rotation in degrees (0–360)
            float zAngle = point.rotation.eulerAngles.z;

            // Find the nearest multiple of 90° (up, down, left, right)
            float nearest90 = Mathf.Round(zAngle / 90f) * 90f;

            // Get the smallest angle difference to that multiple of 90
            float diff = Mathf.Abs(Mathf.DeltaAngle(zAngle, nearest90));

            // Map difference (0° → 0%, 45° → 25%)
            float angleOffset = Mathf.Lerp(0f, OffsetDistance * 0.25f, diff / 45f);

            // Forward vector based on rotation
            Vector3 forward = point.rotation * Vector3.right;

            // Left = +90 degrees from forward
            Vector3 leftDir = Quaternion.Euler(0f, 0f, 90f) * forward;
            // Right = -90 degrees from forward
            Vector3 rightDir = Quaternion.Euler(0f, 0f, -90f) * forward;

            // Positions offset from the middle position
            Vector3 leftPoint = point.position + leftDir * (OffsetDistance + angleOffset);
            Vector3 rightPoint = point.position + rightDir * (OffsetDistance + angleOffset);

            // Keep same rotation as middle
            LeftSide.Add(leftPoint);
            RightSide.Add(rightPoint);
            MiddleSide.Add(point.position);

            _originalLeftSide.Add(leftPoint);
            _originalRightSide.Add(rightPoint);
            _originalMiddleSide.Add(point.position);
        }
    }

    public List<Vector2> GetPathBySide(GameEnums.PathSides side)
    {
        return side switch
        {
            GameEnums.PathSides.Middle => MiddleSide,
            GameEnums.PathSides.Right  => RightSide,
            GameEnums.PathSides.Left   => LeftSide,
            _ => null
        };
    }

    #endregion
}
