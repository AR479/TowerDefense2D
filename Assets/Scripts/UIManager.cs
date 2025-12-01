using UnityEngine;
using System.Collections.Generic;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance;
    public GameObject TowerPanel;
    public Transform cardContainer;
    public TowerData[] towersList;
    public GameObject towerCard;
    public List<GameObject> activeCards;
    private Platform _platform;

    private void Awake()
    {
        if (!Instance)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        activeCards = new List<GameObject>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void ShowTowerPanel(Platform platform)
    {
        TowerPanel.SetActive(true);
        _platform = platform;
        createCards();
    }

    public void HideTowerPanel()
    {
        TowerPanel.SetActive(false);
    }

    public void createCards()
    {
        foreach(GameObject cards in activeCards)
        {
            Destroy(cards);
        }

        foreach(var tower in towersList)
        {
            GameObject towerCardObj = Instantiate(towerCard, cardContainer);

            towerCardObj.GetComponent<TowerCard>().Initialize(tower);
            activeCards.Add(towerCardObj);

        }       
    }

    public void HandleTowerSelected(TowerData data)
    {
        _platform.TowerPlacement(data);
        HideTowerPanel();
    }
}
