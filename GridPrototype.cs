using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class GridPrototype : MonoBehaviour
{
    //solo survival, niente creativa, pk la creativa fa schifo
    //modalità arcade dove raccogli i blocchi e rimangono quando li usi e li puoi riusare all'infinito
    //modalità normale dove raccogli i materiali e devi craftare i blocchi e rimangono quando li usi e li puoi riusare all'infinito
    //modalità realistica dove dove raccogli i materiali, dove devi fabbricarli, e spariscono una volta usati ma si possono recuperare se si arriva alla fine
    //e non si muore, tuttavia non ci sarà la barra della vità, solo suoni
    //per tutte le modalità ceh comunque uno shop con le casse
    //barra dei livelli per poter usare solo alcuni tipi di blocchi, tipo blocco di ferro serve livello 10, blocco di legno livello uno

    [SerializeField]
    private bool buildModeOn = false;
    [SerializeField]
    private bool destroyModeOn = false;
    [SerializeField]
    private bool canBuild = false;
    [SerializeField]
    private bool getOriginalRota = false;
    public bool gamestart = false;

    [SerializeField]
    private Triggascr Triggascr;
    [SerializeField]
    private Triggascr2 Triggascr2;

    [SerializeField]
    private Vector3 V3;
    private Vector3 zeroAxis = new Vector3(0,0,0);

    [SerializeField]
    private List <GameObject> currentObjects = new List <GameObject>();

    [SerializeField]
    private GameObject[] newRayCastes = new GameObject[8];
    [SerializeField]
    private RaycastHit[] hitdistances = new RaycastHit[8];
    [SerializeField]
    private bool[] boolDistances = new bool[8];
    [SerializeField]
    private float[] floatDistances = new float[8];

    [SerializeField]
    private float GridSize;
    [SerializeField]
    private float blockettis = 1000;

    [SerializeField]
    private int rKeyRot = 15;
    [SerializeField]
    private int tKeyRot = 15;
    [SerializeField]
    private int objNum = 0;
    [SerializeField]
    private int lowIndx;
    [SerializeField]
    private int lowIndxChk = -1;
    [SerializeField]
    private int layerMask;

    [SerializeField]
    private KeyCode newObjectHotkeyB = KeyCode.B;
    [SerializeField]
    private KeyCode newObjectHotkeyN = KeyCode.N;
    [SerializeField]
    private KeyCode newObjectHotkeyR = KeyCode.R;
    [SerializeField]
    private KeyCode newObjectHotkeyT = KeyCode.T;
    [SerializeField]
    private KeyCode newObjectHotkeyQ = KeyCode.Q;
    [SerializeField]
    private KeyCode newObjectHotkeyE = KeyCode.E;

    public GameObject currentPlaceableObject;
    [SerializeField]
    private GameObject placeableObjectPrefab;
    [SerializeField]
    private GameObject RayCasters;
    [SerializeField]
    private GameObject vectorsss;
    [SerializeField]
    private GameObject getDirection;
    [SerializeField]
    private GameObject zeroPivot;

    [SerializeField]
    private BoxCollider boxyCollider;

    [SerializeField]
    private TMP_InputField SensibilityField;
    [SerializeField]
    private TMP_InputField xRotInput;
    [SerializeField]
    private TMP_InputField yRotInput;
    [SerializeField]
    private TMP_InputField xSclInput;
    [SerializeField]
    private TMP_InputField ySclInput;
    [SerializeField]
    private TMP_InputField zSclInput;

    private RaycastHit hitInfo;

    private void Start()
    {
        numbMathe();
    }

    private void Update()
    {
        HandleNewObjectHotkey();
        if (currentPlaceableObject != null && buildModeOn)
        {
            MoveCurrentObjectToMouse();
            RotateFromMouseWheel();
            ReleaseIfClicked();
        }
    }

    private void FixedUpdate()
    {
        if(gamestart)
        {
            for (int i = 0; i < currentObjects.Count; i++)
            {
                currentObjects[i].GetComponent<Rigidbody>().isKinematic = false;
            }
        }
        //using FixedUpdate not working for do 60 objects for 60 frames and don't make pc crash, not slow loading method :C
    }

    private void LateUpdate()
    {
        V3.x = Mathf.Round(hitdistances[lowIndx].point.x / GridSize) * GridSize;
        V3.y = Mathf.Round(hitdistances[lowIndx].point.y / GridSize) * GridSize;
        V3.z = Mathf.Round(hitdistances[lowIndx].point.z / GridSize) * GridSize;

        if(buildModeOn)
        {
            zeroPivot.transform.position = V3;
        }
    }

    public void numbMathe() //executed from UI changes
    {   
        GridSize = float.Parse(SensibilityField.text);
    }

    private void RestoreDefault()
    {
        buildModeOn = false;
        canBuild = false;
        Destroy(zeroPivot);
        Destroy(RayCasters);
    }

    private void HandleNewObjectHotkey()
    {
        if (Input.GetKeyDown(newObjectHotkeyB))
        {
            if (currentPlaceableObject != null)
            {
                RestoreDefault();
            }
            else
            {
                destroyModeOn = false;
                
                Findscr();
                buildModeOn = true;
            }
        }

        if (Input.GetKeyDown(newObjectHotkeyN))
        {
            if (currentPlaceableObject != null)
            {
                RestoreDefault();
            }

            if(!destroyModeOn)
            {
                destroyModeOn = true;
            }
            else
            {
                destroyModeOn = false;
            }
        }
    }

    private void Findscr()
    {
        currentPlaceableObject = Instantiate(placeableObjectPrefab);
        Triggascr = currentPlaceableObject.GetComponentInChildren<Triggascr>();
        Triggascr2 = currentPlaceableObject.GetComponentInChildren<Triggascr2>();
        zeroPivot = new GameObject("PIVOT");
        RayCasters = new GameObject("Raycasters");
        boxyCollider = currentPlaceableObject.GetComponent<BoxCollider>();
        for(int i = 0; i < newRayCastes.Length; i++)
        {   
            newRayCastes[i] = new GameObject("Raycast" + i);
            newRayCastes[i].transform.parent = RayCasters.gameObject.transform;
        }
        updtBound();
        currentPlaceableObject.transform.parent = zeroPivot.transform;
    }

    private int GetIndexOfShortest(float[] distances, int startIndexIncl, int endIndexExcl)
    {
        int lowestIndex = startIndexIncl;
        float lowestValue = distances[startIndexIncl];
        for (int i = startIndexIncl + 1; i < endIndexExcl; i++)
        {
            if (distances[i] < lowestValue)
            {
                lowestValue = distances[i];
                lowestIndex = i;
            }
        }
        return lowestIndex;
    }

    private void MoveCurrentObjectToMouse()
    {
        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);

        if (Physics.Raycast(ray, out hitInfo))
        {
            //Debug.DrawRay(ray.origin, ray.direction * 10, Color.yellow);

            if(getOriginalRota)
            {
                currentPlaceableObject.transform.rotation = Quaternion.FromToRotation(Vector3.up, hitInfo.normal);
            }

            layerMask = 1 << hitInfo.collider.gameObject.layer;

            getDirection.transform.position = hitInfo.point + hitInfo.normal;
            getDirection.transform.LookAt(hitInfo.point);

            RayCasters.transform.position = getDirection.transform.position;
            RayCasters.transform.rotation = currentPlaceableObject.transform.rotation;

            for(int i = 0; i < newRayCastes.Length; i++)
            {
                if (Physics.Raycast(newRayCastes[i].transform.position, getDirection.transform.forward, out hitdistances[i], Mathf.Infinity, layerMask))
                {
                    //Debug.DrawRay(newRayCastes[i].transform.position, getDirection.transform.forward * hitdistances[i].distance, Color.yellow);
                    boolDistances[i] = true;
                }
                else
                {
                    //Debug.DrawRay(newRayCastes[i].transform.position, getDirection.transform.forward * 1000, Color.white);
                    boolDistances[i] = false;
                }
                
                if(boolDistances[i])
                {
                    floatDistances[i] = hitdistances[i].distance;
                }else
                {
                    floatDistances[i] = 100;
                }
                
                lowIndx = GetIndexOfShortest(floatDistances, 0, 8);
                //zeroPivot.transform.position = hitdistances[lowIndx].point;

                if(lowIndxChk != lowIndx)
                {
                    updtPivot();
                    //Debug.Log("num is changed from " + lowIndxChk + "to" + lowIndx);
                    lowIndxChk = lowIndx;
                }   
            }
            canBuild = true;
        }
        else
        {
            canBuild = false;
        }
    }

    private void RotateFromMouseWheel()
    {
        if(Input.GetKeyDown(newObjectHotkeyQ))
        {
            currentPlaceableObject.transform.Rotate(Vector3.up, rKeyRot);
        }
        if(Input.GetKeyDown(newObjectHotkeyE))
        {
            currentPlaceableObject.transform.Rotate(Vector3.up, -rKeyRot);
        }
        if(Input.GetKeyDown(newObjectHotkeyT))
        {
            currentPlaceableObject.transform.Rotate(Vector3.right, tKeyRot);
        }
        if(Input.GetKeyDown(newObjectHotkeyR))
        {
            currentPlaceableObject.transform.Rotate(Vector3.right, -tKeyRot);
        }
        vectorsss.transform.localEulerAngles = currentPlaceableObject.transform.localEulerAngles;

        //currentPlaceableObject.transform.localScale.x = 
    }

    private void ReleaseIfClicked()
    {
        if (Input.GetMouseButtonDown(1) && canBuild && Triggascr.canBuildTr)
        {
            //Il centro geometrico del riquadro di delimitazione allineato all'asse contenente l'oggetto è a
            //gameObject.renderer.bounds.center
            Triggascr2.AddHinge();
            currentPlaceableObject.tag = "BuildExist";
            Destroy(currentPlaceableObject.transform.Find("Tr").gameObject);
            currentPlaceableObject.layer = LayerMask.NameToLayer("Boat");
            blockettis = blockettis - 1;
            objNum = objNum + 1;
            currentPlaceableObject.name = "Obj" + objNum;
            currentObjects.Add (currentPlaceableObject);
            currentPlaceableObject.GetComponent<Rigidbody>().useGravity = true;
            buildModeOn = false;
            currentPlaceableObject.transform.parent = null;
            Destroy(zeroPivot);
            Destroy(RayCasters);
            currentPlaceableObject = null;
        }
    }
    public void updtBound()
    {
        newRayCastes[0].transform.position = boxyCollider.bounds.min;
        newRayCastes[1].transform.position = boxyCollider.bounds.max;
        newRayCastes[2].transform.position = new Vector3(newRayCastes[0].transform.position.x, newRayCastes[0].transform.position.y, newRayCastes[1].transform.position.z);
        newRayCastes[3].transform.position = new Vector3(newRayCastes[0].transform.position.x, newRayCastes[1].transform.position.y, newRayCastes[0].transform.position.z);
        newRayCastes[4].transform.position = new Vector3(newRayCastes[1].transform.position.x, newRayCastes[0].transform.position.y, newRayCastes[0].transform.position.z);
        newRayCastes[5].transform.position = new Vector3(newRayCastes[0].transform.position.x, newRayCastes[1].transform.position.y, newRayCastes[1].transform.position.z);
        newRayCastes[6].transform.position = new Vector3(newRayCastes[1].transform.position.x, newRayCastes[0].transform.position.y, newRayCastes[1].transform.position.z);
        newRayCastes[7].transform.position = new Vector3(newRayCastes[1].transform.position.x, newRayCastes[1].transform.position.y, newRayCastes[0].transform.position.z);
        updtPivot();
    }
    private void updtPivot()
    {
        currentPlaceableObject.transform.localPosition = zeroAxis;
        currentPlaceableObject.transform.localPosition = new Vector3(-newRayCastes[lowIndx].transform.localPosition.x, -newRayCastes[lowIndx].transform.localPosition.y, -newRayCastes[lowIndx].transform.localPosition.z);
    }
}