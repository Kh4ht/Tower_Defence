using System.Collections.Generic;
using KH;
using NaughtyAttributes;
using UnityEngine;

#if UNITY_EDITOR
using UnityEditor;
#endif

[DisallowMultipleComponent]
public class PathManager : MonoBehaviour
{
    #region FIELDS █████████████████████████████████████████████████████████████████████████████████████████████

    public static PathManager Ins { get; private set; }

#if UNITY_EDITOR
    private static PathManager _editorIns;
    public static PathManager EditorIns
    {
        get
        {
            if (_editorIns == null)
                _editorIns = FindFirstObjectByType<PathManager>();

            return _editorIns;
        }
    }
#endif


    [HideInInspector] private PolygonCollider2D _pathColl;

    public PolygonCollider2D PathColl => Ins._pathColl;

    #region SERIALIZABLE FIELDS █ █ █

    [SerializeField] private Transform _pathLabelsParent;

#if UNITY_EDITOR
    [SerializeField, HorizontalLine] private bool _showSidePathsGizmos = true;
    [SerializeField, ShowIf(nameof(ShowSourcePathOnly))] private bool _showSourcePathOnly = false;
    private bool ShowSourcePathOnly => !_showSidePathsGizmos;

#endif
    public List<PathData> paths = new();

    #endregion
    #endregion
    #region UNITY EVENT FUNCTIONS ██████████████████████████████████████████████████████████████████████████████

#if UNITY_EDITOR
    void Reset()
    {
        EditorIns._pathColl = GetComponent<PolygonCollider2D>();
        EditorIns._pathColl.isTrigger = true;
    }
#endif

    void Awake()
    {
        if (Ins == null) Ins = this;
        else Destroy(gameObject);

        Ins._pathColl = GetComponent<PolygonCollider2D>();
        Ins._pathColl.isTrigger = true;
        Ins._pathColl.enabled = false;
    }

#if UNITY_EDITOR
    private void OnValidate()
    {
        paths.KHForEachElement((p, i) =>
        {
            p.GenerateSidePaths();
            p.InsertIntermediatePoints();
            p.SetPathName($"Path {i + 1}");
        });

        if (!EditorIns || !EditorIns._pathLabelsParent)
            return;

        EditorApplication.delayCall += RebuildLabels;
    }

#endif
#if UNITY_EDITOR
    private void OnDrawGizmosSelected()
    {
        EditorIns.paths.KHForEachElement((path, i) =>
        {
            if (EditorIns._showSidePathsGizmos)
            {
                path.DrawPathGizmos(path.MiddleSide, GameUtil.RANDOM_GIZMOS_COLOR[i]);
                path.DrawPathGizmos(path.RightSide, GameUtil.RANDOM_GIZMOS_COLOR[i]);
                path.DrawPathGizmos(path.LeftSide, GameUtil.RANDOM_GIZMOS_COLOR[i]);
            }
            else
            {
                if (EditorIns._showSourcePathOnly)
                {
                    path.DrawPathGizmos(path.SourcePath.ToVector2List(), GameUtil.RANDOM_GIZMOS_COLOR[i], 0.05f);
                }
                else
                {
                    path.DrawPathGizmos(path.MiddleSide, GameUtil.RANDOM_GIZMOS_COLOR[i], 0.05f);
                }
            }
        });
    }
#endif

    #endregion
    #region PRIVATE METHODS ████████████████████████████████████████████████████████████████████████████████████

    [Button("<b><color=green>SHOW</color> All Paths Gizmos</b>", EButtonEnableMode.Editor)]
    private void ShowAllPathsGizmos()
    {
        paths.KHForEachElement((path) => path.ShowPathGizmos(true));
    }

    [Button("<b><color=#ff5511ff>HIDE</color> All Paths Gizmos</b>", EButtonEnableMode.Editor)]
    private void HideAllPathsGizmos()
    {
        paths.KHForEachElement((path) => path.ShowPathGizmos(false));
    }

#if UNITY_EDITOR
    private void RebuildLabels()
    {
        if (!this || !EditorIns || !EditorIns._pathLabelsParent)
            return;

        EditorIns._pathLabelsParent.KHDestroyAllChildrenImmediate();

        paths.KHForEachElement((p, i) =>
        {
            p.pathLabel = Instantiate(DB.Db.PathLabelPrefab,
                                      p.MiddleSide[1],
                                      transform.rotation,
                                      EditorIns._pathLabelsParent);

            p.pathLabel.name = p.pathName;
        });
    }
#endif
    #endregion
    #region PUBLIC METHODS █████████████████████████████████████████████████████████████████████████████████████



    #endregion
}
