using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Networking;
using System.Collections;
using UnityEngine.EventSystems;

[RequireComponent (typeof(VerticalLayoutGroup))] //Automaticaly add a Vertical Layout Group component
public class MarketOfferList : MonoBehaviour
{
    [SerializeField] private string fetchURL; //Contains the URL to fetch offers
    [SerializeField] private GameObject prefab; //The Prefab that will be instanciated

    [SerializeField] private GameObject disabledMarketText;

    private VerticalLayoutGroup verticalLayoutGroup; //Reference to the Vertical Layout Group component
    
    void Start()
    {
        verticalLayoutGroup = GetComponent<VerticalLayoutGroup>();

        if(FindFirstObjectByType<PlayerManager>().Local)
        {
            disabledMarketText.SetActive(true);
            return;
        }

        StartCoroutine(FetchOffers(fetchURL));
    }


    IEnumerator FetchOffers(string _url)
    {
        using (UnityWebRequest request = UnityWebRequest.Get(_url))
        {
            yield return request.SendWebRequest();

            string result = FixJson(request.downloadHandler.text);
            MarketOffer[] offers = JsonHelper.FromJson<MarketOffer>(result);

            bool even = true;

            foreach (MarketOffer offer in offers)
            {
                GameObject go = CreatePrefab(offer, even);
                go.transform.SetParent(transform, false);
                even = !even;
            }
        }
    }

    string FixJson(string json)
    {
        return "{\"Items\":" + json + "}";
    }

    GameObject CreatePrefab(MarketOffer offer, bool even)
    {
        GameObject go = Instantiate(prefab.gameObject);

        PopulateOffer populateOffer = go.GetComponent<PopulateOffer>();
        populateOffer.color = even ? new Color(0.78039f, 0.7137255f, 0.5254902f, 1f) : new Color(0.5471698f, 0.4841558f, 0.3122997f, 1f);
        populateOffer.offer = offer;

        return go;
    }
}
