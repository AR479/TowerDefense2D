using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class TowerCard : MonoBehaviour
{
    public Image towerImage;
    public TextMeshProUGUI costTxt;
    private TowerData data;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void Initialize(TowerData _data)
    {
        data = _data;
        towerImage.sprite = _data.sprite;
        costTxt.text = "" + _data.cost;
    }

    public void PlaceTower()
    {
        UIManager.Instance.HandleTowerSelected(data);
    }
}
