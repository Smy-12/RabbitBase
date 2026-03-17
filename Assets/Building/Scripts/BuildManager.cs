using UnityEngine;

public class BuildManager : MonoBehaviour
{
    public static BuildManager Instance;

    public bool buildMode = false;

    public GameObject housePrefab;
    public GameObject farmPrefab;
    public GameObject towerPrefab;

    private Hex currentHex;
    public GameObject wallPrefab;

    private Hex wallStartHex;
    private bool wallMode = false;
    //当前建筑类型
    public eBuildType currentBuildType;
    void Awake()
    {
        Instance = this;
    }
    void OnEnable()
    {
        buildMode = true;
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
                
            if (currentHex != null)
                currentHex.ResetColor();

            currentHex = hex;
            hex.Highlight();
            Build();
        }
    }

    public void Build()
    {
        if (currentHex == null) return;

        GameObject prefab = null;

        if(currentBuildType == eBuildType.WoodC)
        {
            prefab = wallPrefab;
            HandleWallBuild(currentHex);
            return;
        }

        switch (currentBuildType)
        {
            case eBuildType.FoodC:
                prefab = housePrefab;
                break;
            case eBuildType.LaborC:
                prefab = farmPrefab;
                break;
            case eBuildType.StoneC:
                prefab = towerPrefab;
                break;
            default:
                break;
        }

        GameObject obj = Instantiate(
            prefab,
            currentHex.transform.position + Vector3.up * 0.5f,
            Quaternion.identity
        );

        currentHex.SetBuilding();
        currentHex.ResetColor();
        currentHex = null;
    }
    //��ǽ�����㷨
    void HandleWallBuild(Hex hex)
    {
        // ��һ�ε��
        if (wallStartHex == null)
        {
            wallStartHex = hex;
            hex.Highlight();
            return;
        }

        // �ڶ��ε��
        if (!wallStartHex.IsNeighbor(hex))
        {
            Debug.Log("�����ھӣ����ܽ�ǽ");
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