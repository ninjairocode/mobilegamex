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
            //SpawnLevel();
            CreateLevel();
        }

        private void SpawnLevel()
        {

            if (_currentLevel != null)
            {
                Destroy(_currentLevel);
                _index++;

                if (_index >= levels.Count)
                {
                    ResetLevelIndex();
                }
            }
            
            _currentLevel = Instantiate(levels[_index], container);
            _currentLevel.transform.localPosition = Vector3.zero;

            
            EndLineMarker marker = _currentLevel.GetComponentInChildren<EndLineMarker>(true);
            if (marker == null)
            {
                Debug.LogError("LevelManager: EndLineMarker não encontrado dentro do prefab instanciado.");
                return;
            }

            
            var player = PlayerController.Instance ?? FindObjectOfType<PlayerController>();
            if (player == null)
            {
                Debug.LogError("LevelManager: PlayerController não encontrado/instanciado.");
                return;
            }

            
            player.endLine = marker.transform;
        }

        private void ResetLevelIndex()
        {
            _index = 0;
        }

        #region MyRegion

        private void CreateLevel()
        {
           StartCoroutine(CreateLevelPieceCoroutine());
        }

        private void CreateLevelPiece(List<LevelPieceBase> list)
        {
          
            if (list == null || list.Count == 0)
            {
                Debug.LogWarning("CreateLevelPiece: lista nula ou vazia. Nenhuma peça criada.");
                return;
            }

            
            int idx = Random.Range(0, list.Count);
            LevelPieceBase piece = list[idx];
            if (piece == null)
            {
                Debug.LogWarning($"CreateLevelPiece: peça selecionada em index {idx} é null.");
                return;
            }

           
            LevelPieceBase spawnedPiece = Instantiate(piece, container);

            
            if (_spawnedPieces.Count > 0)
            {
                var lastPiece = _spawnedPieces[_spawnedPieces.Count - 1];
                if (lastPiece == null)
                {
                    Debug.LogWarning("CreateLevelPiece: lastPiece é null. Posicionando no origin do container.");
                    spawnedPiece.transform.localPosition = Vector3.zero;
                }
                else if (lastPiece.endPiece == null)
                {
                    Debug.LogWarning("CreateLevelPiece: lastPiece.endPiece é null. Posicionando no origin do container.");
                    spawnedPiece.transform.localPosition = Vector3.zero;
                }
                else
                {
                    spawnedPiece.transform.position = lastPiece.endPiece.position;
                }
            }
            else
            {
               
                spawnedPiece.transform.localPosition = Vector3.zero;
            }

           
            var setup = ArtManager.Instance.GetSetupByType(artType);
            if (setup == null || setup.gameObject == null)
            {
                Debug.LogWarning($"CreateLevelPiece: ArtSetup não encontrado para artType {artType} ou setup.gameObject é null.");
            }
            else
            {
                foreach (var p in spawnedPiece.GetComponentsInChildren<ArtPiece.ArtPiece>())
                {
                    if (p != null)
                        p.ChangePiece(setup.gameObject);
                }
            }

            _spawnedPieces.Add(spawnedPiece);
        }

        private void CleanSpawnedPieces()
        {
            for (int i = _spawnedPieces.Count -1; i >= 0; i--)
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
