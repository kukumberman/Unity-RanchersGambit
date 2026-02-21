using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using UnityEngine;

public sealed class StaticCardsCollectionBuilder : MonoBehaviour
{
    [SerializeField]
    private TextAsset _jsonFile;

#if UNITY_EDITOR
    [ContextMenu(nameof(CreateFromFile))]
    private void CreateFromFile()
    {
        var array = JsonConvert.DeserializeObject<JArray>(_jsonFile.text);

        var root = new GameObject("StaticCardsCollection");
        var _ = root.AddComponent<StaticCardsCollection>();

        for (int i = 0; i < array.Count; i++)
        {
            var entry = array[i];
            var id = entry["id"].ToString();
            var name = entry["name"].ToString();
            var luckyWeight = entry["lucky_weight"].ToString();

            var cardInstance = new GameObject(id);

            cardInstance.transform.SetParent(root.transform);

            var staticCard = cardInstance.AddComponent<StaticCardMono>();

            staticCard.Id = id;
            staticCard.Sprite = null;
            staticCard.Name = name;

            if (int.TryParse(luckyWeight, out var luckyWeightInt32))
            {
                var component = cardInstance.AddComponent<CardLuckyRandomWeightMono>();
                component.Amount = luckyWeightInt32;
            }
        }
    }
#endif
}
