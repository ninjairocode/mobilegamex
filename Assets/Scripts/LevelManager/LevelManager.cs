using System;
using System.Collections;
using System.Collections.Generic;
using ArtPiece;
using DG.Tweening;
using UnityEngine;
using Player;
using Utils;

namespace LevelManager
{
    public class LevelManager : MonoBehaviour
    {
        [Header("Container / Levels")]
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

        [Header("Coin spawn")]
        
        public GameObject coinPrefab;
        public string coinSpawnMarkerName = "Coins";
        public SpawnMode spawnMode = SpawnMode.Markers;
        public int minCoinsPerPiece = 1;
        public int maxCoinsPerPiece = 3;
        public int maxSpawnAttempts = 30;
        public LayerMask groundLayerMask;
        public float minDistanceBetweenCoins = 0.6f;
        public enum SpawnMode { Markers, RandomVolume }
        private readonly List<LevelPieceBase> _spawnedPieces = new List<LevelPieceBase>();

        [Header("ANIMATION")]
        public float scaleDuration = .2f;
        public float scaleTimeBetweenPieces = .12f;
        public Ease ease = Ease.OutBack;

        private Coroutine _createCoroutine;
        private Coroutine _scaleCoroutine;

        private MaterialPropertyBlock _mpb;

        private void Awake()
        {
            _mpb = new MaterialPropertyBlock();

            if (container == null)
                Debug.LogWarning("LevelManager: container não atribuído");
            else if (container.lossyScale != Vector3.one)
                Debug.LogWarning($"LevelManager: container tem escala diferente de 1 {container.lossyScale}.");
        }

        private void Start()
        {
            CreateLevel();
        }

        public void CreateLevel()
        {
            if (Item.CoinsAnimationManager.Instance != null)
                Item.CoinsAnimationManager.Instance.ResetForNewLevel();

            if (Item.ItemManager.Instance != null)
                Item.ItemManager.Instance.ResetForNewLevel();

            if (_createCoroutine != null)
                StopCoroutine(_createCoroutine);

            _createCoroutine = StartCoroutine(CreateLevelPieceCoroutine());
        }

        private void CleanSpawnedPieces()
        {
            
            for (int i = _spawnedPieces.Count - 1; i >= 0; i--)
            {
                var p = _spawnedPieces[i];
                if (p != null)
                {
                    p.transform.DOKill();
                    foreach (var t in p.GetComponentsInChildren<Transform>(true))
                        t.DOKill();

                    Destroy(p.gameObject);
                }
            }
            _spawnedPieces.Clear();

            
            if (container != null)
            {
                for (int i = container.childCount - 1; i >= 0; i--)
                {
                    var child = container.GetChild(i);
                    if (child != null)
                    {
                        Debug.Log($"LevelManager: Destroying leftover child {child.name}");
                        Destroy(child.gameObject);
                    }
                }
            }

            if (_scaleCoroutine != null)
            {
                StopCoroutine(_scaleCoroutine);
                _scaleCoroutine = null;
            }
        }

        private void CreateLevelPiece(List<LevelPieceBase> list)
        {
            if (list == null || list.Count == 0)
            {
                Debug.LogWarning("LevelManager: lista nula ou vazia. Nenhuma peça criada.");
                return;
            }

            int idx = UnityEngine.Random.Range(0, list.Count);
            LevelPieceBase piecePrefab = list[idx];
            if (piecePrefab == null)
            {
                Debug.LogWarning($"LevelManager: peça selecionada em index {idx} é null.");
                return;
            }

            
            GameObject go = Instantiate(piecePrefab.gameObject);
            if (go == null)
            {
                Debug.LogWarning("LevelManager: Instantiate retornou null.");
                return;
            }

            if (container != null)
                go.transform.SetParent(container, true);

            SetActiveRecursively(go, true);

            LevelPieceBase spawnedPiece = go.GetComponent<LevelPieceBase>();
            if (spawnedPiece == null)
            {
                Debug.LogWarning("LevelManager: prefab instanciado não contém LevelPieceBase.");
                Destroy(go);
                return;
            }

            
            if (container != null && container.lossyScale != Vector3.one)
            {
                Vector3 desiredWorldScale = spawnedPiece.transform.lossyScale;
                Vector3 invParentScale = new Vector3(
                    container.lossyScale.x != 0 ? 1f / container.lossyScale.x : 1f,
                    container.lossyScale.y != 0 ? 1f / container.lossyScale.y : 1f,
                    container.lossyScale.z != 0 ? 1f / container.lossyScale.z : 1f
                );
                spawnedPiece.transform.localScale = Vector3.Scale(desiredWorldScale, invParentScale);
            }

            
            if (_spawnedPieces.Count > 0)
            {
                var lastPiece = _spawnedPieces[_spawnedPieces.Count - 1];
                if (lastPiece != null && lastPiece.endConnector != null && spawnedPiece.startConnector != null)
                {
                    Vector3 startToRoot = spawnedPiece.startConnector.position - spawnedPiece.transform.position;
                    Vector3 desiredRootWorld = lastPiece.endConnector.position - startToRoot;
                    spawnedPiece.transform.position = desiredRootWorld;

                    Quaternion rotDiff = lastPiece.endConnector.rotation * Quaternion.Inverse(spawnedPiece.startConnector.rotation);
                    spawnedPiece.transform.rotation = rotDiff * spawnedPiece.transform.rotation;
                }
                else
                {
                    spawnedPiece.transform.localPosition = Vector3.zero;
                    spawnedPiece.transform.localRotation = Quaternion.identity;
                }
            }
            else
            {
                spawnedPiece.transform.localPosition = Vector3.zero;
                spawnedPiece.transform.localRotation = Quaternion.identity;
            }

            SetActiveRecursively(spawnedPiece.gameObject, true);

            
            ResetPiece(spawnedPiece);

            
            var artMgr = ArtManager.Instance;
            if (artMgr == null)
            {
                Debug.LogWarning("LevelManager: ArtManager.Instance é null. Pulando aplicação de ArtPieces.");
            }
            else
            {
                var setup = artMgr.GetSetupByType(artType);
                if (setup == null || setup.gameObjects == null || setup.gameObjects.Count == 0)
                {
                    Debug.LogWarning($"LevelManager: ArtSetup não encontrado para artType {artType} ou lista vazia.");
                }
                else
                {
                    foreach (var p in spawnedPiece.GetComponentsInChildren<ArtPiece.ArtPiece>(true))
                    {
                        if (p == null) continue;
                        var randomGO = setup.gameObjects[UnityEngine.Random.Range(0, setup.gameObjects.Count)];
                        if (randomGO != null)
                            p.ChangePiece(randomGO);
                    }
                }
            }

            Color selectedColor = GetColorByArtType();
            var renderers = spawnedPiece.GetComponentsInChildren<Renderer>(true);
            foreach (var r in renderers)
            {
                if (r == null) continue;
                if (r.GetComponentInParent<Item.ItemCollectibleCoin>() != null) continue;
                if (!r.enabled) r.enabled = true;

                _mpb.Clear();
                var mat = r.sharedMaterial;
                if (mat != null)
                {
                    if (mat.HasProperty("_Color"))
                        _mpb.SetColor("_Color", selectedColor);
                    else if (mat.HasProperty("_BaseColor"))
                        _mpb.SetColor("_BaseColor", selectedColor);
                }
                r.SetPropertyBlock(_mpb);
            }

            _spawnedPieces.Add(spawnedPiece);
            if (_scaleCoroutine == null)
                _scaleCoroutine = StartCoroutine(ScalePiecesByTime());
        }

        private void ResetPiece(LevelPieceBase spawnedPiece)
        {
            if (spawnedPiece == null) return;

            
            SetActiveRecursively(spawnedPiece.gameObject, true);
            if (spawnedPiece.transform.localScale == Vector3.zero)
                spawnedPiece.transform.localScale = Vector3.one;

            
            var renderers = spawnedPiece.GetComponentsInChildren<Renderer>(true);
            foreach (var r in renderers)
            {
                if (r == null) continue;
                r.enabled = true;
                r.SetPropertyBlock(null);
            }

           
            var colliders = spawnedPiece.GetComponentsInChildren<Collider>(true);
            foreach (var c in colliders)
            {
                if (c == null) continue;
                c.enabled = true;
            }

            
            var existingCoins = spawnedPiece.GetComponentsInChildren<Item.ItemCollectibleCoin>(true);
            foreach (var old in existingCoins)
            {
                if (old == null) continue;
                Destroy(old.gameObject);
            }

           
            SpawnCoinsForPiece(spawnedPiece);

            Debug.Log($"ResetPiece: peça {spawnedPiece.name} resetada. markers:{spawnedPiece.GetComponentsInChildren<Transform>(true).Length}");
        }

        private void SpawnCoinsForPiece(LevelPieceBase piece)
{
    if (piece == null || coinPrefab == null) return;

    int coinsToSpawn = UnityEngine.Random.Range(minCoinsPerPiece, maxCoinsPerPiece + 1);

    
    if (spawnMode == SpawnMode.Markers)
    {
        var markers = new List<Transform>();
        foreach (var t in piece.GetComponentsInChildren<Transform>(true))
            if (string.Equals(t.name, coinSpawnMarkerName, StringComparison.OrdinalIgnoreCase))
                markers.Add(t);

        if (markers.Count > 0)
        {
            
            for (int i = 0; i < markers.Count; i++)
            {
                int j = UnityEngine.Random.Range(i, markers.Count);
                var tmp = markers[i]; markers[i] = markers[j]; markers[j] = tmp;
            }

            int spawnCount = Mathf.Min(coinsToSpawn, markers.Count);
            for (int i = 0; i < spawnCount; i++)
            {
                var m = markers[i];
                var coinGo = Instantiate(coinPrefab, m.position, m.rotation, piece.transform);
                var coinComp = coinGo.GetComponent<Item.ItemCollectibleCoin>();
                coinComp?.ResetState();
                Item.CoinsAnimationManager.Instance?.RegisterCoin(coinComp);
            }
            return;
        }
        
    }

    
    Collider pieceCollider = piece.GetComponentInChildren<Collider>();
    if (pieceCollider == null)
    {
        Debug.LogWarning($"SpawnCoinsForPiece: peça {piece.name} não tem Collider; não foi possível spawnar aleatoriamente.");
        return;
    }

    var spawnedPositions = new List<Vector3>();
    int attempts = 0;
    Bounds b = pieceCollider.bounds;

    while (spawnedPositions.Count < coinsToSpawn && attempts < maxSpawnAttempts)
    {
        attempts++;

        
        Vector3 sample = new Vector3(
            UnityEngine.Random.Range(b.min.x, b.max.x),
            b.max.y + 2f,
            UnityEngine.Random.Range(b.min.z, b.max.z)
        );

        
        Debug.DrawRay(sample, Vector3.down * (b.size.y + 4f), Color.red, 2f);

       
        if (Physics.Raycast(sample, Vector3.down, out RaycastHit hit, b.size.y + 4f, groundLayerMask))
        {
            
            if (!IsColliderPartOfTransform(hit.collider, piece.transform))
            {
               
                continue;
            }

            Vector3 pos = hit.point;

            
            bool tooClose = false;
            foreach (var p in spawnedPositions)
                if (Vector3.Distance(p, pos) < minDistanceBetweenCoins) { tooClose = true; break; }
            if (tooClose) continue;

            spawnedPositions.Add(pos);

            var coinGo = Instantiate(coinPrefab, pos, Quaternion.identity, piece.transform);
            var coinComp = coinGo.GetComponent<Item.ItemCollectibleCoin>();
            if (coinComp != null)
            {
                coinComp.ResetState();
                Item.CoinsAnimationManager.Instance?.RegisterCoin(coinComp);
            }
            continue;
        }

        Vector3 closest = pieceCollider.ClosestPoint(sample);
        
        if (Vector3.Distance(closest, sample) < 0.01f)
        {
            
            Vector3 above = closest + Vector3.up * 1f;
            if (Physics.Raycast(above, Vector3.down, out RaycastHit hit2, 2f, groundLayerMask))
            {
                if (!IsColliderPartOfTransform(hit2.collider, piece.transform)) continue;
                Vector3 pos = hit2.point;

                bool tooClose = false;
                foreach (var p in spawnedPositions)
                    if (Vector3.Distance(p, pos) < minDistanceBetweenCoins) { tooClose = true; break; }
                if (tooClose) continue;

                spawnedPositions.Add(pos);
                var coinGo = Instantiate(coinPrefab, pos, Quaternion.identity, piece.transform);
                var coinComp = coinGo.GetComponent<Item.ItemCollectibleCoin>();
                if (coinComp != null)
                {
                    coinComp.ResetState();
                    Item.CoinsAnimationManager.Instance?.RegisterCoin(coinComp);
                }
            }
            continue;
        }
    }

    if (spawnedPositions.Count == 0)
        Debug.Log($"SpawnCoinsForPiece: não foi possível spawnar moedas para {piece.name} (tentativas:{attempts}).");
}


private bool IsColliderPartOfTransform(Collider col, Transform root)
{
    if (col == null || root == null) return false;
    Transform t = col.transform;
    while (t != null)
    {
        if (t == root) return true;
        t = t.parent;
    }
    return false;
}

        private bool IsPointInsideTransformBounds(Vector3 point, Transform root)
        {
            var col = root.GetComponentInChildren<Collider>();
            if (col != null) return col.bounds.Contains(point);

            
            float approxRadius = 5f;
            return Vector3.Distance(root.position, point) <= approxRadius;
        }

        IEnumerator ScalePiecesByTime()
        {
            foreach (var p in _spawnedPieces)
            {
                if (p == null) continue;
                p.transform.DOKill();
                p.transform.localScale = Vector3.zero;
            }

            yield return new WaitForEndOfFrame();

            for (int i = 0; i < _spawnedPieces.Count; i++)
            {
                var piece = _spawnedPieces[i];
                if (piece == null) continue;

                piece.transform.DOKill();
                piece.transform.localScale = Vector3.zero;

                piece.transform.DOScale(Vector3.one, scaleDuration).SetEase(ease).SetLink(piece.gameObject);

                yield return new WaitForSeconds(scaleTimeBetweenPieces);
            }

            _scaleCoroutine = null;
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

            _createCoroutine = null;
        }

        private void AssignPlayerEndLine()
        {
            if (container == null)
            {
                Debug.LogWarning("LevelManager: container é null ao atribuir endLine.");
                return;
            }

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
                case ArtManager.ArtType.BEACH: return Color.yellow;
                case ArtManager.ArtType.SNOW: return Color.cyan;
                case ArtManager.ArtType.FOREST: return Color.green;
                default: return Color.white;
            }
        }

        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.R))
            {
                CreateLevel();
            }
        }

        private void SetActiveRecursively(GameObject go, bool active)
        {
            if (go == null) return;
            go.SetActive(active);
            foreach (Transform child in go.transform)
                SetActiveRecursively(child.gameObject, active);
        }
    }
}