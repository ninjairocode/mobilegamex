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

        public List<ArtSetup> artSetups;

        public ArtSetup GetSetupByType(ArtType artType)
        {
            if (artSetups == null || artSetups.Count == 0) return null;
            return artSetups.Find(s => s.artType == artType);
        }
    }

    [System.Serializable]
    public class ArtSetup
    {
        public ArtManager.ArtType artType;
        public GameObject gameObject;
    }
}

