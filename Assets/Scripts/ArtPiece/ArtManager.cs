using System.Collections.Generic;
using UnityEngine;
using EBAC.Core.Singleton;

namespace ArtPiece
{
    public class ArtManager : Singleton<ArtManager>
    {
        public enum ArtType
        {
            BEACH,
            SNOW,
            FOREST
        }

        [Header("Lista de setups de arte")]
        public List<ArtSetup> artSetups = new List<ArtSetup>();

        /// <summary>
        /// Retorna o setup correspondente ao tipo de arte solicitado.
        /// </summary>
        public ArtSetup GetSetupByType(ArtType artType)
        {
            if (artSetups == null || artSetups.Count == 0)
            {
                Debug.LogWarning("ArtManager: Nenhum setup configurado.");
                return null;
            }

            var setup = artSetups.Find(s => s.artType == artType);
            if (setup == null)
            {
                Debug.LogWarning($"ArtManager: Nenhum ArtSetup encontrado para o tipo {artType}.");
            }

            return setup;
        }
    }

    [System.Serializable]
    public class ArtSetup
    {
        [Header("Tipo de arte associado")]
        public ArtManager.ArtType artType;

        [Header("Lista de objetos de arte")]
        public List<GameObject> gameObjects = new List<GameObject>();
        
        [Header("Lista de materiais para trocar cor")]
        public List<Material> materials = new List<Material>();

    }
}

