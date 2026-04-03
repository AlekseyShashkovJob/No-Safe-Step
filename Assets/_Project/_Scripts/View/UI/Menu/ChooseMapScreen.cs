using Misc.Data;
using UnityEngine;
using View.Button;

namespace View.UI.Menu
{
    public class ChooseMapScreen : UIScreen
    {
        [SerializeField] private Misc.SceneManagment.SceneLoader _sceneLoader;

        [Space, Header("Buttons")]
        [SerializeField] private CustomButton _farm;
        [SerializeField] private CustomButton _forest;
        [SerializeField] private CustomButton _field;
        [SerializeField] private CustomButton _back;

        private void OnEnable()
        {
            _farm.AddListener(OpenFarm);
            _forest.AddListener(OpenForest);
            _field.AddListener(OpenField);
            _back.AddListener(BackToMenu);
        }

        private void OnDisable()
        {
            _farm.RemoveListener(OpenFarm);
            _forest.RemoveListener(OpenForest);
            _field.RemoveListener(OpenField);
            _back.RemoveListener(BackToMenu);
        }

        private void OpenFarm() => LoadMap(MapType.Farm);
        private void OpenForest() => LoadMap(MapType.Forest);
        private void OpenField() => LoadMap(MapType.Field);

        private void LoadMap(MapType mapType)
        {
            MapData.SelectedMap = mapType;
            _sceneLoader.ChangeScene(SceneConstants.GAME_SCENE);
            CloseScreen();
        }

        private void BackToMenu() => CloseScreen();
    }
}