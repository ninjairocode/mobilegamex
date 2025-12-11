using System.Collections;
using System.Collections.Generic;
using ArtPiece;
using UnityEngine;
using Player;
using Utils;

namespace LevelManager
{
    public class LevelManager : MonoBehaviour
    {
        public Transform container;
        public List<GameObject> levels;
        
        [Header("PIECES")]
        public List<LevelPieceBase> levelPiecesStart;
        public List<LevelPieceBase> levelPieces;
        public List<LevelPieceBase> levelPiecesEnd;
        public int piecesStartNumber = 3;
        public int piecesNumber = 5;
        public int piecesEndNumber = 1;
        public float timeBetweenPieces = 0.3f;
        public ArtManager.ArtType artType;
        private List<LevelPieceBase> _spawnedPieces = new List<LevelPieceBase>();

        [SerializeField] private int _index;
        
        private GameObject _currentLevel;

        private void Start()
        {
            CreateLevel();
        }

        private void ResetLevelIndex()
        {
            _index = 0;
        }

        #region Level Creation

        private void CreateLevel()
        {
            StartCoroutine(CreateLevelPieceCoroutine());
        }

        private void CreateLevelPiece(List<LevelPieceBase> list)
        {
            if (list == null || list.Count == 0)
            {
                Debug.LogWarning("lista nula ou vazia. Nenhuma peça criada.");
                return;
            }

            int idx = Random.Range(0, list.Count);
            LevelPieceBase piece = list[idx];
            if (piece == null)
            {
                Debug.LogWarning($"peça selecionada em index {idx} é null.");
                return;
            }

            LevelPieceBase spawnedPiece = Instantiate(piece, container);

            // Posicionamento
            if (_spawnedPieces.Count > 0)
            {
                var lastPiece = _spawnedPieces[_spawnedPieces.Count - 1];
                if (lastPiece?.endPiece != null)
                {
                    spawnedPiece.transform.position = lastPiece.endPiece.position;
                }
                else
                {
                    spawnedPiece.transform.localPosition = Vector3.zero;
                }
            }
            else
            {
                spawnedPiece.transform.localPosition = Vector3.zero;
            }

            // Aplicar arte
            var setup = ArtManager.Instance.GetSetupByType(artType);
            
            Color selectedColor = GetColorByArtType();

            if (setup != null && setup.materials != null && setup.materials.Count > 0)
            {
                foreach (var mat in setup.materials)
                {
                    if (mat != null)
                    {
                        mat.color = selectedColor;
                    }
                }
            }

            if (setup == null || setup.gameObjects == null || setup.gameObjects.Count == 0)
            {
                Debug.LogWarning($"ArtSetup não encontrado para artType {artType} ou lista de objetos está vazia.");
            }
            else
            {
                foreach (var p in spawnedPiece.GetComponentsInChildren<ArtPiece.ArtPiece>())
                {
                    if (p != null)
                    {
                        // Escolhe um objeto aleatório da lista
                        var randomGO = setup.gameObjects[Random.Range(0, setup.gameObjects.Count)];
                        if (randomGO != null)
                            p.ChangePiece(randomGO);
                    }
                }
            }

            _spawnedPieces.Add(spawnedPiece);
        }

        private void CleanSpawnedPieces()
        {
            for (int i = _spawnedPieces.Count - 1; i >= 0; i--)
            {
                Destroy(_spawnedPieces[i].gameObject);
            }
            _spawnedPieces.Clear();
        }

        IEnumerator CreateLevelPieceCoroutine()
        {
            CleanSpawnedPieces();

            for (int i = 0; i < piecesStartNumber; i++)
            {
                CreateLevelPiece(levelPiecesStart);
                yield return new WaitForSeconds(timeBetweenPieces);
            }

            for (int i = 0; i < piecesNumber; i++)
            {
                CreateLevelPiece(levelPieces);
                yield return new WaitForSeconds(timeBetweenPieces);
            }

            for (int i = 0; i < piecesEndNumber; i++)
            {
                CreateLevelPiece(levelPiecesEnd);
                yield return new WaitForSeconds(timeBetweenPieces);
            }

            yield return null;
            AssignPlayerEndLine();
        }

        private void AssignPlayerEndLine()
        {
            EndLineMarker marker = container.GetComponentInChildren<EndLineMarker>(true);
            if (marker == null)
            {
                Debug.LogWarning("LevelManager: EndLineMarker não encontrado nas peças instanciadas.");
                return;
            }

            var player = PlayerController.Instance ?? FindObjectOfType<PlayerController>();
            if (player == null)
            {
                Debug.LogWarning("LevelManager: PlayerController não encontrado para atribuir endLine.");
                return;
            }

            player.endLine = marker.transform;
            Debug.Log($"LevelManager: endLine atribuído para {marker.transform.name} em {marker.transform.position}");
        }
        
        private Color GetColorByArtType()
        {
            switch (artType)
            {
                case ArtManager.ArtType.BEACH:
                    return Color.yellow;

                case ArtManager.ArtType.SNOW:
                    return Color.blue;

                case ArtManager.ArtType.FOREST:
                    return Color.green;

                default:
                    return Color.white;
            }
        }

        #endregion
        
        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.R))
            {
                CreateLevel();
            }
        }
    }
}


