using UnityEngine;

public class BuildManager : MonoBehaviour
{
    public static BuildManager Instance;

    public bool buildMode = false;

    public GameObject housePrefab;
    public GameObject farmPrefab;
    public GameObject towerPrefab;

    public BuildUI buildUI;

    private Hex currentHex;
    //城墙模式
    public GameObject wallPrefab;

    private Hex wallStartHex;
    private bool wallMode = false;
    void Awake()
    {
        Instance = this;
    }

    void Update()
    {
        if (!buildMode) return;

        if (Input.GetMouseButtonDown(0))
        {
            SelectHex();
        }
    }
    public void EnterWallMode()
    {
        wallMode = true;
        wallStartHex = null;
    }
    void SelectHex()
    {
        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit))
        {
            Hex hex = hit.collider.GetComponentInParent<Hex>();

            if (hex == null) return;
            if (wallMode)
            {
                HandleWallBuild(hex);
                return;
            }

            if (!hex.CanBuild())
                return;

            //取消旧高亮
            if (currentHex != null)
                currentHex.ResetColor();

            currentHex = hex;

            hex.Highlight();

            buildUI.Show(hex.transform.position);
        }
    }

    public void Build(int type)
    {
        if (currentHex == null) return;

        GameObject prefab = null;

        if (type == 0) prefab = housePrefab;
        if (type == 1) prefab = farmPrefab;
        if (type == 2) prefab = towerPrefab;

        GameObject obj = Instantiate(
            prefab,
            currentHex.transform.position + Vector3.up * 0.5f,
            Quaternion.identity
        );

        currentHex.SetBuilding();
        currentHex.ResetColor();

        buildUI.Hide();
        currentHex = null;
    }
    //城墙建造算法
    void HandleWallBuild(Hex hex)
    {
        // 第一次点击
        if (wallStartHex == null)
        {
            wallStartHex = hex;
            hex.Highlight();
            return;
        }

        // 第二次点击
        if (!wallStartHex.IsNeighbor(hex))
        {
            Debug.Log("不是邻居，不能建墙");
            return;
        }

        BuildWall(wallStartHex, hex);

        wallStartHex.ResetColor();
        wallStartHex = null;
    }
    void BuildWall(Hex a, Hex b)
    {
        Vector3 posA = a.transform.position;
        Vector3 posB = b.transform.position;

        Vector3 center = (posA + posB) / 2;

        Vector3 dir = posB - posA;

        Quaternion rot = Quaternion.LookRotation(dir);

        GameObject wall = Instantiate(
            wallPrefab,
            center + Vector3.up * 0.5f,
            rot
        );

        wall.GetComponent<Wall>().Init(a, b);
    }
}