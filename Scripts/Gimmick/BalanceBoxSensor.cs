using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Assertions.Must;

public class BalanceBoxSensor : MonoBehaviour
{
    public BalanceLift balanceLift;

    public bool isLeftPlate = true;

    //同じコライダーが重複して登録されないようにする
    private HashSet<Collider2D> objectsOnPlate = new HashSet<Collider2D>();

    private void OnTriggerEnter2D(Collider2D other)
    {
        //天秤に重さがかかるのは箱とプレイヤーだけ
        bool isBox = other.CompareTag("Box");
        PlayerController player = other.GetComponent<PlayerController>();
        if(!isBox && player == null)
        {
            return;
        }
        objectsOnPlate.Add(other);
        UpdatePlate();
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if(objectsOnPlate.Remove(other))
        {
            UpdatePlate();
        }
    }
    void Start()
    {
        
    }

    void Update()
    {
        //床の上で消えた箱など、退出時の処理が呼ばれなかった分も取り除く
        int removeCount = objectsOnPlate.RemoveWhere(IsInvalidObject);
        if(removeCount > 0)
        {
            UpdatePlate();
        }
    }

    bool IsInvalidObject(Collider2D target)
    {
        if (target == null) return true;
        if (!target.enabled) return true;
        if(!target.gameObject.activeInHierarchy) return true;
        return false;
    }

    void UpdatePlate()
    {
        if (balanceLift == null) return;
        //最後の1つが離れるまでは、床に重さがかかったままにする
        bool hasWeight = objectsOnPlate.Count > 0;
        balanceLift.SetBoxOnPlate(isLeftPlate, hasWeight);
    }

    private void OnDisable()
    {
        //センサーを無効にしたら天秤にも空の状態を伝える
        objectsOnPlate.Clear();
        UpdatePlate();
    }
}
