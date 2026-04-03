using Misc.Data;
using UnityEngine;

namespace View.UI.Game
{
    public class GameBackground : MonoBehaviour
    {
        [SerializeField] private GameObject _bgFarm;
        [SerializeField] private GameObject _bgForest;
        [SerializeField] private GameObject _bgField;

        private void Start()
        {
            _bgFarm.SetActive(false);
            _bgForest.SetActive(false);
            _bgField.SetActive(false);

            GetBackground(MapData.SelectedMap).SetActive(true);
        }

        private GameObject GetBackground(MapType mapType)
        {
            return mapType switch
            {
                MapType.Farm => _bgFarm,
                MapType.Forest => _bgForest,
                MapType.Field => _bgField,
                _ => _bgFarm
            };
        }
    }
}